using System.Text.RegularExpressions;
using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.Models;
using HastaneRandevuSimulasyonu.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HastaneRandevuSimulasyonu.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly HospitalSimulationService _simulationService;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(AppDbContext context, HospitalSimulationService simulationService)
        {
            _context = context;
            _simulationService = simulationService;
        }

        [HttpGet]
        public IActionResult Login(string? message = null)
        {
            ViewBag.Message = message;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Kullanıcı adı ve şifre zorunludur.";
                return View();
            }

            string lockKey = username.Trim().ToLowerInvariant();
            if (LoginGuard.IsLocked(lockKey, out int remainingMinutes))
            {
                ViewBag.Error = $"Çok fazla hatalı deneme yapıldı. {remainingMinutes} dakika sonra tekrar deneyin.";
                return View();
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username.Trim());
            if (user == null)
            {
                LoginGuard.RegisterFailure(lockKey);
                ViewBag.Error = "Hatalı kullanıcı adı veya şifre.";
                return View();
            }

            var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                LoginGuard.RegisterFailure(lockKey);
                ViewBag.Error = "Hatalı kullanıcı adı veya şifre.";
                return View();
            }

            LoginGuard.Reset(lockKey);

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role.ToString());
            HttpContext.Session.SetString("FullName", user.FullName);

            if (user.Role == UserRole.Patient)
            {
                var patient = _context.Patients.FirstOrDefault(p => p.UserId == user.Id);
                if (patient != null)
                    HttpContext.Session.SetInt32("PatientId", patient.Id);
            }
            else if (user.Role == UserRole.Doctor)
            {
                var doctor = _context.Doctors.FirstOrDefault(d => d.UserId == user.Id);
                if (doctor != null)
                    HttpContext.Session.SetInt32("DoctorId", doctor.Id);
            }

            _simulationService.RecordOperation("Login", $"{user.FullName} ({user.Role}) giriş yaptı.");
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Register(
            string fullName,
            string username,
            string password,
            string confirmPassword,
            UserRole role,
            string? identityNumber,
            string? phoneNumber,
            int? departmentId,
            string? roomCode)
        {
            ViewBag.Departments = _context.Departments.ToList();
            var errors = new List<string>();

            string cleanName = (fullName ?? string.Empty).Trim();
            string cleanUser = (username ?? string.Empty).Trim();
            string cleanTc = (identityNumber ?? string.Empty).Trim();
            string cleanPhone = (phoneNumber ?? string.Empty).Trim();
            string cleanRoom = (roomCode ?? string.Empty).Trim();

            // Ortak zorunlu alanlar: rol ne olursa olsun boş bırakılamaz
            if (cleanName.Length == 0) errors.Add("Ad soyad boş bırakılamaz.");
            if (cleanUser.Length == 0) errors.Add("Kullanıcı adı boş bırakılamaz.");
            if (string.IsNullOrEmpty(password)) errors.Add("Şifre boş bırakılamaz.");
            if (string.IsNullOrEmpty(confirmPassword)) errors.Add("Şifre tekrarı boş bırakılamaz.");
            if (!Enum.IsDefined(typeof(UserRole), role)) errors.Add("Rol seçilmelidir.");

            if (cleanUser.Length > 0 && _context.Users.Any(u => u.Username.ToLower() == cleanUser.ToLower()))
                errors.Add("Bu kullanıcı adı başkasına ait, kullanılamaz.");

            PasswordPolicy.Check(password ?? string.Empty, confirmPassword ?? string.Empty, errors);

            if (role == UserRole.SuperUser)
                errors.Add("Süper kullanıcı hesabı kayıt ile oluşturulamaz. Yeni yönetici, mevcut bir süper kullanıcının Yönetim sekmesinden eklenir.");

            if (role == UserRole.Patient)
            {
                if (cleanTc.Length == 0)
                    errors.Add("TC kimlik numarası boş bırakılamaz.");
                else if (!Regex.IsMatch(cleanTc, @"^\d{11}$"))
                    errors.Add("TC kimlik numarası yalnızca rakamlardan oluşmalı ve 11 haneli olmalıdır.");

                if (cleanPhone.Length == 0)
                    errors.Add("Telefon numarası boş bırakılamaz.");
                else if (!Regex.IsMatch(cleanPhone, @"^\d{11}$"))
                    errors.Add("Telefon numarası yalnızca rakamlardan oluşmalı ve 11 haneli olmalıdır.");
            }
            else if (role == UserRole.Doctor)
            {
                bool noDept = !departmentId.HasValue || departmentId.Value <= 0;
                bool noRoom = cleanRoom.Length == 0;

                if (noDept && noRoom)
                    errors.Add("Branş ve oda numarası seçilmelidir.");
                else if (noDept)
                    errors.Add("Branş seçilmedi. Lütfen bir branş seçin.");
                else if (noRoom)
                    errors.Add("Oda numarası yazılmadı. Lütfen bir oda numarası girin.");

                if (!noDept && !_context.Departments.Any(d => d.Id == departmentId.Value))
                    errors.Add("Seçilen branş bulunamadı.");

                if (!noRoom)
                {
                    if (!RoomCodeHelper.IsValidFormat(cleanRoom))
                    {
                        errors.Add("Oda numarası harf ve rakamdan oluşmalıdır (örn. D1 veya D-1).");
                    }
                    else
                    {
                        string roomKey = RoomCodeHelper.Key(cleanRoom);
                        bool roomTaken = _context.Doctors.Select(d => d.RoomCode).ToList()
                            .Any(r => RoomCodeHelper.Key(r) == roomKey);

                        if (roomTaken)
                            errors.Add($"{RoomCodeHelper.Display(cleanRoom)} numaralı oda zaten başka bir doktor tarafından kullanılıyor. D1, D-1, d1 ve d-1 aynı odadır; lütfen farklı bir oda seçin.");
                    }
                }
            }

            if (errors.Count > 0)
            {
                // Girilen değerleri koru: kullanıcı sayfayı yeniden doldurmak zorunda kalmasın
                ViewBag.Errors = errors;
                ViewBag.FullName = fullName;
                ViewBag.Username = username;
                ViewBag.IdentityNumber = identityNumber;
                ViewBag.PhoneNumber = phoneNumber;
                ViewBag.RoomCode = roomCode;
                ViewBag.SelectedRole = role.ToString();
                ViewBag.SelectedDepartmentId = departmentId;
                return View();
            }

            var user = new User
            {
                FullName = cleanName,
                Username = cleanUser,
                Role = role
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            _context.SaveChanges();

            if (role == UserRole.Patient)
            {
                _context.Patients.Add(new Patient
                {
                    UserId = user.Id,
                    IdentityNumber = cleanTc,
                    PhoneNumber = cleanPhone
                });
                _context.SaveChanges();
            }
            else if (role == UserRole.Doctor)
            {
                _context.Doctors.Add(new Doctor
                {
                    UserId = user.Id,
                    DepartmentId = departmentId!.Value,
                    RoomCode = RoomCodeHelper.Display(cleanRoom)
                });
                _context.SaveChanges();
            }

            _simulationService.RecordOperation("Register", $"Yeni üye: {user.FullName} ({role})");
            return RedirectToAction(nameof(Login), new { message = "Üyelik oluşturuldu. Şimdi giriş yapabilirsin." });
        }

        public IActionResult Logout()
        {
            var fullName = HttpContext.Session.GetString("FullName") ?? "Kullanıcı";
            _simulationService.RecordOperation("Logout", $"{fullName} çıkış yaptı.");
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login), new { message = "Çıkış yapıldı." });
        }
    }
}