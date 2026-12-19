using System.Globalization;
using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.DataStructures;
using HastaneRandevuSimulasyonu.Models;
using HastaneRandevuSimulasyonu.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HastaneRandevuSimulasyonu.Controllers
{
    public class RoleDashboardViewModel
    {
        public string Role { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int? CurrentPatientId { get; set; }
        public int? CurrentDoctorId { get; set; }

        public List<Department> Departments { get; set; } = new();
        public List<Doctor> Doctors { get; set; } = new();
        public List<Patient> Patients { get; set; } = new();
        public List<Appointment> VisibleAppointments { get; set; } = new();
        public List<Appointment> AvlOrderedAppointments { get; set; } = new();
        public List<Appointment> MergeSortedAppointments { get; set; } = new();
        public List<Appointment> HeapSortedAppointments { get; set; } = new();
        public List<WaitlistEntry> VisibleWaitlist { get; set; } = new();
        public List<WaitlistEntry> FifoQueueOrder { get; set; } = new();
        public List<HospitalLocation> Locations { get; set; } = new();
        public List<HospitalConnection> Connections { get; set; } = new();
        public List<OperationLog> LifoStackLogs { get; set; } = new();

        public ShortestPathResult? ShortestPathResult { get; set; }
        public string? StartLocationCode { get; set; }
        public string? EndLocationCode { get; set; }

        public DateTime? SearchDateTime { get; set; }
        public int? BinarySearchIndex { get; set; }
        public Appointment? BinarySearchFoundAppointment { get; set; }

        public List<Appointment> UpcomingAppointments { get; set; } = new();
        public Appointment? NextAppointment { get; set; }
        public int UpcomingCount { get; set; }
        public int TodayCount { get; set; }
        public int CancelledCount { get; set; }
        public int PendingWaitlistCount { get; set; }
        public int? WaitlistPosition { get; set; }
        public List<DateTime> EarliestFreeSlots { get; set; } = new();
        public int? SlotDoctorId { get; set; }
        public List<DepartmentLoad> DepartmentLoads { get; set; } = new();
        public int TotalAppointments { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalPatients { get; set; }
        public List<SelfTestResult> SelfTestResults { get; set; } = new();
        public List<RouteSegment> RouteSegments { get; set; } = new();

        public string? StatusMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class RouteSegment
    {
        public string From { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public double Meters { get; set; }
    }

    public class DepartmentLoad
    {
        public string Name { get; set; } = string.Empty;
        public string LocationCode { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public record DoctorSuggestion(int Id, string Name, string Dept, string Room);

    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly HospitalSimulationService _simulationService;

        public DashboardController(AppDbContext context, HospitalSimulationService simulationService)
        {
            _context = context;
            _simulationService = simulationService;
        }

        private bool IsAuthenticated(out string role, out string fullName)
        {
            role = HttpContext.Session.GetString("Role") ?? string.Empty;
            fullName = HttpContext.Session.GetString("FullName") ?? string.Empty;
            return HttpContext.Session.GetInt32("UserId").HasValue && !string.IsNullOrEmpty(role);
        }

        private static bool IsValidAppointmentSlot(DateTime dateTime, out string validationError)
        {
            validationError = string.Empty;

            if (dateTime.Date < DateTime.Today)
            {
                validationError = "Bugünden önceki günlere randevu alamazsınız.";
                return false;
            }

            if (dateTime.DayOfWeek == DayOfWeek.Saturday || dateTime.DayOfWeek == DayOfWeek.Sunday)
            {
                validationError = "Yalnızca hafta içi günlere (Pazartesi–Cuma) randevu alabilirsiniz.";
                return false;
            }

            if (dateTime.Second != 0 || dateTime.Minute % 15 != 0)
            {
                validationError = "Randevular yalnızca 15 dakikalık aralıklarla (00, 15, 30, 45) alınabilir.";
                return false;
            }

            TimeSpan tod = dateTime.TimeOfDay;
            bool inMorning = tod >= new TimeSpan(8, 30, 0) && tod <= new TimeSpan(11, 45, 0);
            bool inAfternoon = tod >= new TimeSpan(13, 0, 0) && tod <= new TimeSpan(16, 45, 0);

            if (!inMorning && !inAfternoon)
            {
                validationError = "Randevu saatleri yalnızca 08:30–11:45 ve 13:00–16:45 aralıklarında olabilir.";
                return false;
            }

            return true;
        }

        public IActionResult Index(
            string? startCode = null,
            string? endCode = null,
            DateTime? searchDateTime = null,
            string? message = null,
            string? error = null,
            int? slotDoctorId = null)
        {
            if (!IsAuthenticated(out string role, out string fullName))
                return RedirectToAction("Login", "Account");

            SeedCampusMapIfEmpty();
            var vm = BuildViewModel(role, fullName, startCode, endCode, searchDateTime, message, error, slotDoctorId);
            return View(vm);
        }

        [HttpPost]
        public IActionResult BookAppointment(
            int? patientId,
            int doctorId,
            int departmentId,
            DateTime? appointmentDate,
            string? appointmentTime)
        {
            if (!IsAuthenticated(out string role, out string _))
                return RedirectToAction("Login", "Account");

            if (role != nameof(UserRole.Patient) && role != nameof(UserRole.SuperUser))
            {
                return RedirectToAction(nameof(Index), new { error = "Randevu alma yetkisi yalnızca Hasta ve SuperUser rollerine aittir." });
            }

            int targetPatientId = role == nameof(UserRole.Patient)
                ? (HttpContext.Session.GetInt32("PatientId") ?? 0)
                : (patientId ?? 0);

            if (targetPatientId <= 0 || doctorId <= 0 || departmentId <= 0)
            {
                return RedirectToAction(nameof(Index), new { error = "Hasta, branş ve doktor seçimi gereklidir." });
            }

            if (!appointmentDate.HasValue || string.IsNullOrWhiteSpace(appointmentTime))
            {
                return RedirectToAction(nameof(Index), new { error = "Randevu tarihi ve saati seçilmelidir." });
            }

            if (!TimeSpan.TryParseExact(appointmentTime.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan parsedTime))
            {
                return RedirectToAction(nameof(Index), new { error = "Geçersiz saat formatı seçildi." });
            }

            DateTime appointmentDateTime = appointmentDate.Value.Date + parsedTime;

            if (!IsValidAppointmentSlot(appointmentDateTime, out string slotError))
            {
                return RedirectToAction(nameof(Index), new { error = slotError });
            }

            // Doktor bu branşta mı? (Hasta yanlış branş-doktor eşleşmesiyle randevu alamasın)
            bool doctorInDept = _context.Doctors.Any(doc => doc.Id == doctorId && doc.DepartmentId == departmentId);
            if (!doctorInDept)
            {
                return RedirectToAction(nameof(Index), new { error = "Seçilen doktor bu branşta çalışmıyor. Lütfen branşa uygun bir doktor seçin." });
            }

            // Hasta randevu kuralları (aktif branş kısıtı ve aynı gün-saat kısıtı)
            string? ruleError = ValidatePatientRules(targetPatientId, departmentId, appointmentDateTime);
            if (ruleError != null)
            {
                return RedirectToAction(nameof(Index), new { error = ruleError });
            }

            // Seçilen doktorun aynı saatte başka randevusu var mı kontrolü
            bool doctorSlotBusy = _context.Appointments.Any(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDateTime == appointmentDateTime &&
                a.Status != AppointmentStatus.Cancelled);

            if (doctorSlotBusy)
            {
                return RedirectToAction(nameof(Index), new
                {
                    error = "Seçilen doktorun bu tarih ve saatte başka bir randevusu bulunuyor."
                });
            }

            _context.Appointments.Add(new Appointment
            {
                PatientId = targetPatientId,
                DoctorId = doctorId,
                DepartmentId = departmentId,
                AppointmentDateTime = appointmentDateTime,
                Status = AppointmentStatus.Scheduled
            });
            _context.SaveChanges();

            _simulationService.RecordOperation("BookAppointment", $"Randevu alındı: PatientId={targetPatientId}, DoctorId={doctorId}, {appointmentDateTime:g}");
            return RedirectToAction(nameof(Index), new { message = "Randevunuz başarıyla oluşturuldu." });
        }

        [HttpPost]
        public IActionResult CancelAppointment(int appointmentId)
        {
            if (!IsAuthenticated(out string role, out string _))
                return RedirectToAction("Login", "Account");

            var appt = _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.Department)
                .FirstOrDefault(a => a.Id == appointmentId);

            if (appt != null)
            {
                if (role == nameof(UserRole.Patient) && appt.PatientId != HttpContext.Session.GetInt32("PatientId"))
                    return RedirectToAction(nameof(Index), new { error = "Başka bir hastanın randevusunu iptal edemezsiniz." });

                if (role == nameof(UserRole.Doctor) && appt.DoctorId != HttpContext.Session.GetInt32("DoctorId"))
                    return RedirectToAction(nameof(Index), new { error = "Başka bir doktorun randevusunu iptal edemezsiniz." });

                appt.Status = AppointmentStatus.Cancelled;
                _context.SaveChanges();
                _simulationService.RecordOperation("CancelAppointment", $"Randevu iptal edildi: Id={appointmentId}");

                var nextWaitlist = _context.WaitlistEntries
                    .Include(w => w.Patient).ThenInclude(p => p!.User)
                    .Where(w => !w.IsOfferSent && w.DoctorId == appt.DoctorId && w.SlotStartTime == appt.AppointmentDateTime)
                    .OrderBy(w => w.CreatedAt)
                    .ThenBy(w => w.Id)
                    .FirstOrDefault();

                if (nextWaitlist != null)
                {
                    return RedirectToAction(nameof(Index), new
                    {
                        message = $"Randevu iptal edildi. Bu saat için FIFO bekleme kuyruğunda ilk sırada: {nextWaitlist.Patient?.User?.FullName ?? $"Hasta #{nextWaitlist.PatientId}"}."
                    });
                }
            }

            return RedirectToAction(nameof(Index), new { message = "Randevu iptal edildi." });
        }

        [HttpPost]
        public IActionResult AddToWaitlist(int? patientId, int doctorId, int departmentId, DateTime slotStartTime)
        {
            if (!IsAuthenticated(out string role, out string _))
                return RedirectToAction("Login", "Account");

            if (role != nameof(UserRole.Patient) && role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bekleme listesine ekleme yetkisi yalnızca Hasta ve SuperUser rollerine aittir." });

            int targetPatientId = role == nameof(UserRole.Patient)
                ? (HttpContext.Session.GetInt32("PatientId") ?? 0)
                : (patientId ?? 0);

            if (targetPatientId > 0 && doctorId > 0 && departmentId > 0)
            {
                _context.WaitlistEntries.Add(new WaitlistEntry
                {
                    PatientId = targetPatientId,
                    DoctorId = doctorId,
                    DepartmentId = departmentId,
                    SlotStartTime = slotStartTime,
                    CreatedAt = DateTime.Now,
                    IsOfferSent = false
                });
                _context.SaveChanges();
                _simulationService.RecordOperation("AddToWaitlist", $"FIFO kuyruğuna eklendi: PatientId={targetPatientId}");
            }

            return RedirectToAction(nameof(Index), new { message = "Bekleme kuyruğuna eklendi." });
        }

        [HttpPost]
        public IActionResult DequeueWaitlist(int doctorId, DateTime slotStartTime)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Kuyruktan sıradaki hastayı çıkarma işlemi yalnızca SuperUser içindir." });

            var queue = _simulationService.GetWaitlistQueueForDoctor(doctorId, slotStartTime);
            var nextEntry = queue.Dequeue();

            if (nextEntry == null)
                return RedirectToAction(nameof(Index), new { message = "Seçilen doktor ve saat için bekleme kuyruğu boş." });

            var dbEntry = _context.WaitlistEntries
                .Include(w => w.Patient).ThenInclude(p => p!.User)
                .FirstOrDefault(w => w.Id == nextEntry.Id);

            if (dbEntry != null)
            {
                bool slotAvailable = !_context.Appointments.Any(a =>
                    a.DoctorId == dbEntry.DoctorId &&
                    a.AppointmentDateTime == dbEntry.SlotStartTime &&
                    a.Status != AppointmentStatus.Cancelled);

                // Saat dolu ise hasta kuyrukta kalır: FIFO sırası bozulmaz, kayıt silinmez.
                if (!slotAvailable)
                {
                    return RedirectToAction(nameof(Index), new { error = "Bu saat hâlâ dolu. Sıradaki hasta kuyrukta bekliyor; saat boşalınca tekrar deneyin." });
                }

                string patientLabel = dbEntry.Patient?.User?.FullName ?? $"Hasta #{dbEntry.PatientId}";
                string? ruleError = ValidatePatientRules(dbEntry.PatientId, dbEntry.DepartmentId, dbEntry.SlotStartTime);

                // Kayıt kuyruktan çıkarılır; randevu yalnızca kurallar uygunsa oluşturulur.
                dbEntry.IsOfferSent = true;

                if (ruleError != null)
                {
                    _context.SaveChanges();
                    _simulationService.RecordOperation("DequeueWaitlist", $"Kuyruktan çıkarıldı, randevu kuralı nedeniyle oluşturulmadı: WaitlistId={dbEntry.Id}");
                    return RedirectToAction(nameof(Index), new { error = $"{patientLabel} kuyruktan çıkarıldı ancak randevu kuralı nedeniyle randevu oluşturulamadı: {ruleError}" });
                }

                _context.Appointments.Add(new Appointment
                {
                    PatientId = dbEntry.PatientId,
                    DoctorId = dbEntry.DoctorId,
                    DepartmentId = dbEntry.DepartmentId,
                    AppointmentDateTime = dbEntry.SlotStartTime,
                    Status = AppointmentStatus.Scheduled
                });
                _context.SaveChanges();
                _simulationService.RecordOperation("DequeueWaitlist", $"FIFO kuyruğundan çıkarıldı ve randevu oluşturuldu: WaitlistId={dbEntry.Id}, PatientId={dbEntry.PatientId}");
                return RedirectToAction(nameof(Index), new { message = $"FIFO sırasındaki {patientLabel} kuyruktan çıkarıldı ve randevusu oluşturuldu." });
            }

            return RedirectToAction(nameof(Index), new { message = "Kuyruk kaydı işlendi." });
        }

        [HttpPost]
        public IActionResult AddDepartment(string name, string locationCode)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(locationCode))
            {
                _context.Departments.Add(new Department
                {
                    Name = name.Trim(),
                    LocationCode = locationCode.Trim().ToUpperInvariant()
                });
                _context.SaveChanges();
                _simulationService.RecordOperation("AddDepartment", $"Branş eklendi: {name}");
            }

            return RedirectToAction(nameof(Index), new { message = "Branş eklendi." });
        }

        [HttpPost]
        public IActionResult EditDepartment(int departmentId, string name, string locationCode)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            var dept = _context.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (dept == null)
                return RedirectToAction(nameof(Index), new { error = "Branş bulunamadı." });

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(locationCode))
                return RedirectToAction(nameof(Index), new { error = "Branş adı ve konum kodu boş bırakılamaz." });

            dept.Name = name.Trim();
            dept.LocationCode = locationCode.Trim().ToUpperInvariant();
            _context.SaveChanges();

            _simulationService.RecordOperation("EditDepartment", $"Branş güncellendi: {dept.Name} ({dept.LocationCode})");
            return RedirectToAction(nameof(Index), new { message = "Branş bilgileri güncellendi." });
        }

        [HttpPost]
        public IActionResult DeleteDepartment(int departmentId)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            var dept = _context.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (dept == null)
                return RedirectToAction(nameof(Index), new { error = "Branş bulunamadı." });

            bool hasDoctors = _context.Doctors.Any(d => d.DepartmentId == departmentId);
            bool hasAppointments = _context.Appointments.Any(a => a.DepartmentId == departmentId);
            bool hasWaitlist = _context.WaitlistEntries.Any(w => w.DepartmentId == departmentId);

            if (hasDoctors || hasAppointments || hasWaitlist)
            {
                return RedirectToAction(nameof(Index), new
                {
                    error = "Bu branşa bağlı doktor, randevu veya bekleme kaydı bulunduğu için silinemedi."
                });
            }

            string deptName = dept.Name;
            _context.Departments.Remove(dept);
            _context.SaveChanges();

            _simulationService.RecordOperation("DeleteDepartment", $"Branş silindi: {deptName}");
            return RedirectToAction(nameof(Index), new { message = "Branş silindi." });
        }

        [HttpPost]
        public IActionResult AddLocation(string code, string name)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            if (!string.IsNullOrWhiteSpace(code) && !string.IsNullOrWhiteSpace(name))
            {
                _context.HospitalLocations.Add(new HospitalLocation
                {
                    Code = code.Trim().ToUpperInvariant(),
                    Name = name.Trim()
                });
                _context.SaveChanges();
                _simulationService.RecordOperation("AddLocation", $"Konum eklendi: {code}");
            }

            return RedirectToAction(nameof(Index), new { message = "Hastane konumu eklendi." });
        }

        [HttpPost]
        public IActionResult DeleteLocation(int locationId)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            var loc = _context.HospitalLocations.FirstOrDefault(l => l.Id == locationId);
            if (loc == null)
                return RedirectToAction(nameof(Index), new { error = "Konum bulunamadı." });

            bool hasConnections = _context.HospitalConnections.Any(c => c.FromLocationId == locationId || c.ToLocationId == locationId);
            if (hasConnections)
            {
                return RedirectToAction(nameof(Index), new { error = "Bu konuma ait bağlantı bulunduğu için önce bağlantıları silin." });
            }

            string locCode = loc.Code;
            _context.HospitalLocations.Remove(loc);
            _context.SaveChanges();
            _simulationService.RecordOperation("DeleteLocation", $"Konum silindi: {locCode}");
            return RedirectToAction(nameof(Index), new { message = "Hastane konumu silindi." });
        }

        [HttpPost]
        public IActionResult AddConnection(int fromLocationId, int toLocationId, double distanceMeters)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            if (fromLocationId > 0 && toLocationId > 0 && fromLocationId != toLocationId && distanceMeters >= 0)
            {
                _context.HospitalConnections.Add(new HospitalConnection
                {
                    FromLocationId = fromLocationId,
                    ToLocationId = toLocationId,
                    DistanceMeters = distanceMeters
                });
                _context.SaveChanges();
                _simulationService.RecordOperation("AddConnection", $"Bağlantı eklendi: {distanceMeters}m");
            }

            return RedirectToAction(nameof(Index), new { message = "Konum bağlantısı eklendi." });
        }

        [HttpPost]
        public IActionResult DeleteConnection(int connectionId)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            var conn = _context.HospitalConnections.FirstOrDefault(c => c.Id == connectionId);
            if (conn != null)
            {
                _context.HospitalConnections.Remove(conn);
                _context.SaveChanges();
                _simulationService.RecordOperation("DeleteConnection", $"Bağlantı silindi: Id={connectionId}");
            }

            return RedirectToAction(nameof(Index), new { message = "Konum bağlantısı silindi." });
        }

        [HttpPost]
        public IActionResult FindShortestPath(string startCode, string endCode)
        {
            if (!IsAuthenticated(out string _, out string _))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(startCode) || string.IsNullOrWhiteSpace(endCode))
                return RedirectToRouteTab(new { error = "Lütfen bulunduğunuz yeri ve gitmek istediğiniz yeri seçin." });

            string from = startCode.Trim();
            string to = endCode.Trim();

            var knownCodes = _context.HospitalLocations.Select(l => l.Code).ToList();
            var missing = new[] { from, to }
                .Where(code => !knownCodes.Any(k => string.Equals(k, code, StringComparison.OrdinalIgnoreCase)))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (missing.Count > 0)
                return RedirectToRouteTab(new { startCode, endCode, error = $"Tanımlı olmayan konum: {string.Join(", ", missing)}" });

            _simulationService.RecordOperation("DijkstraSearch", $"En kısa yol arandı: {from} -> {to}");

            var result = _simulationService.BuildHospitalGraph().FindShortestPath(from, to);
            if (!result.IsReachable)
                return RedirectToRouteTab(new { startCode, endCode, error = "Bu iki konum arasında bağlantılı bir yol yok. Yönetim sekmesinden bağlantı ekleyin." });

            return RedirectToRouteTab(new { startCode, endCode, message = $"Rota bulundu: toplam {result.TotalDistance:0} metre." });
        }

        // Rota işleminden sonra kullanıcı "Hastane ulaşımı" sekmesinde kalsın.
        private IActionResult RedirectToRouteTab(object routeValues)
        {
            string url = Url.Action(nameof(Index), "Dashboard", routeValues) ?? "/Dashboard";
            return Redirect(url + "#tab-yol");
        }

        [HttpPost]
        public IActionResult SearchAppointmentByDate(DateTime searchDateTime)
        {
            if (!IsAuthenticated(out string _, out string _))
                return RedirectToAction("Login", "Account");

            var normalized = new DateTime(searchDateTime.Year, searchDateTime.Month, searchDateTime.Day, searchDateTime.Hour, searchDateTime.Minute, 0);
            _simulationService.RecordOperation("BinarySearch", $"Tarih arandı: {normalized:g}");
            return RedirectToAction(nameof(Index), new { searchDateTime = normalized, message = "Binary Search tamamlandı." });
        }

        [HttpPost]
        public IActionResult UndoOperation()
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Bu işlem yalnızca SuperUser içindir." });

            var popped = _simulationService.UndoLastOperation();
            string msg = popped != null
                ? $"LIFO Stack'ten son işlem çıkarıldı: {popped.ActionType}"
                : "Stack boş.";
            return RedirectToAction(nameof(Index), new { message = msg });
        }

        // Hasta krokisi için bir örnek düzeni veritabanına bir kez yazar (konum tablosu boşsa).
        private void SeedCampusMapIfEmpty()
        {
            if (_context.HospitalLocations.Any())
                return;

            foreach (var node in CampusMapCatalog.Nodes)
            {
                _context.HospitalLocations.Add(new HospitalLocation { Code = node.Code, Name = node.Name });
            }
            _context.SaveChanges();

            var idByCode = _context.HospitalLocations
                .ToDictionary(l => l.Code, l => l.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var edge in CampusMapCatalog.Edges)
            {
                _context.HospitalConnections.Add(new HospitalConnection
                {
                    FromLocationId = idByCode[edge.From],
                    ToLocationId = idByCode[edge.To],
                    DistanceMeters = edge.Meters
                });
            }
            _context.SaveChanges();
        }

        // En kısa yoldaki ardışık konum çiftlerinin metre değerlerini bağlantı listesinden bulur.
        private static List<RouteSegment> BuildRouteSegments(ShortestPathResult? path, List<HospitalConnection> connections)
        {
            var segments = new List<RouteSegment>();
            if (path == null || !path.IsReachable)
                return segments;

            for (int i = 0; i + 1 < path.PathCodes.Count; i++)
            {
                string from = path.PathCodes[i];
                string to = path.PathCodes[i + 1];

                var connection = connections.FirstOrDefault(c =>
                    c.FromLocation != null && c.ToLocation != null &&
                    ((string.Equals(c.FromLocation.Code, from, StringComparison.OrdinalIgnoreCase) &&
                      string.Equals(c.ToLocation.Code, to, StringComparison.OrdinalIgnoreCase)) ||
                     (string.Equals(c.FromLocation.Code, to, StringComparison.OrdinalIgnoreCase) &&
                      string.Equals(c.ToLocation.Code, from, StringComparison.OrdinalIgnoreCase))));

                segments.Add(new RouteSegment
                {
                    From = from,
                    To = to,
                    Meters = connection?.DistanceMeters ?? 0
                });
            }
            return segments;
        }

        // Hasta randevu kuralları:
        // 1) Tarihi geçmemiş aktif bir randevusu olan hasta, aynı branştan yeni randevu alamaz.
        // 2) Aynı gün ve saatte başka branştan da randevu alınamaz. Farklı gün veya saatte farklı branş serbesttir.
        private string? ValidatePatientRules(int patientId, int departmentId, DateTime appointmentDateTime)
        {
            DateTime now = DateTime.Now;

            bool activeSameDept = _context.Appointments.Any(a =>
                a.PatientId == patientId &&
                a.DepartmentId == departmentId &&
                a.Status == AppointmentStatus.Scheduled &&
                a.AppointmentDateTime >= now);

            if (activeSameDept)
                return "Bu branşta tarihi geçmemiş aktif bir randevunuz var. Mevcut randevunuz geçmeden aynı branştan yeni randevu alamazsınız.";

            bool sameSlotOtherDept = _context.Appointments.Any(a =>
                a.PatientId == patientId &&
                a.AppointmentDateTime == appointmentDateTime &&
                a.Status != AppointmentStatus.Cancelled);

            if (sameSlotOtherDept)
                return "Aynı gün ve saatte başka bir randevunuz bulunuyor. Aynı anda birden fazla randevu alınamaz.";

            return null;
        }

        // Yeni süper kullanıcı: yalnızca mevcut bir süper kullanıcı ekleyebilir.
        [HttpPost]
        public IActionResult CreateAdmin(string fullName, string username, string password, string confirmPassword)
        {
            if (!IsAuthenticated(out string role, out string _) || role != nameof(UserRole.SuperUser))
                return RedirectToAction(nameof(Index), new { error = "Yönetici ekleme yalnızca süper kullanıcılar içindir." });

            var errors = new List<string>();
            string name = (fullName ?? string.Empty).Trim();
            string user = (username ?? string.Empty).Trim();

            if (name.Length == 0) errors.Add("Ad soyad boş bırakılamaz.");
            if (user.Length == 0) errors.Add("Kullanıcı adı boş bırakılamaz.");
            if (string.IsNullOrEmpty(password)) errors.Add("Şifre boş bırakılamaz.");
            if (string.IsNullOrEmpty(confirmPassword)) errors.Add("Şifre tekrarı boş bırakılamaz.");
            if (user.Length > 0 && _context.Users.Any(u => u.Username.ToLower() == user.ToLower()))
                errors.Add("Bu kullanıcı adı başkasına ait, kullanılamaz.");

            PasswordPolicy.Check(password ?? string.Empty, confirmPassword ?? string.Empty, errors);

            if (errors.Count > 0)
                return RedirectToAction(nameof(Index), new { error = string.Join(" ", errors) });

            var admin = new User { FullName = name, Username = user, Role = UserRole.SuperUser };
            admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, password!);
            _context.Users.Add(admin);
            _context.SaveChanges();

            _simulationService.RecordOperation("CreateAdmin", $"Yeni süper kullanıcı eklendi: {name}");
            return RedirectToAction(nameof(Index), new { message = $"{name} süper kullanıcı olarak eklendi." });
        }

        [HttpGet]
        public IActionResult DoctorSuggestions(string? q)
        {
            if (!IsAuthenticated(out string _, out string _) || string.IsNullOrWhiteSpace(q))
                return Json(Array.Empty<DoctorSuggestion>());

            var trie = new PrefixTrie<DoctorSuggestion>();
            var doctors = _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Department)
                .ToList();

            foreach (var d in doctors)
            {
                var suggestion = new DoctorSuggestion(
                    d.Id,
                    d.User?.FullName ?? $"Doktor #{d.Id}",
                    d.Department?.Name ?? "-",
                    d.RoomCode);

                trie.Insert(suggestion.Name, suggestion);
                trie.Insert(suggestion.Dept, suggestion);
            }

            var results = trie.Search(q, 8).DistinctBy(x => x.Id).ToList();
            return Json(results);
        }

        // Hash tablosu (HashSet) ile O(1) çakışma kontrolü: önümüzdeki 21 gün içinde
        // doktorun boş olan ilk 'count' adet mesai saatini kronolojik olarak bulur.
        private List<DateTime> FindEarliestFreeSlots(int doctorId, int count)
        {
            DateTime today = DateTime.Today;
            var busy = new HashSet<DateTime>(_context.Appointments
                .Where(a => a.DoctorId == doctorId
                         && a.Status != AppointmentStatus.Cancelled
                         && a.AppointmentDateTime >= today)
                .Select(a => a.AppointmentDateTime)
                .ToList());

            var result = new List<DateTime>();
            for (int dayOffset = 0; dayOffset < 21 && result.Count < count; dayOffset++)
            {
                DateTime day = today.AddDays(dayOffset);
                if (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                foreach (DateTime slot in GenerateDailySlots(day))
                {
                    if (slot <= DateTime.Now || busy.Contains(slot))
                        continue;

                    result.Add(slot);
                    if (result.Count >= count)
                        break;
                }
            }
            return result;
        }

        private static IEnumerable<DateTime> GenerateDailySlots(DateTime day)
        {
            var ranges = new[]
            {
                (Start: new TimeSpan(8, 30, 0), End: new TimeSpan(11, 45, 0)),
                (Start: new TimeSpan(13, 0, 0), End: new TimeSpan(16, 45, 0))
            };

            foreach (var range in ranges)
            {
                for (TimeSpan t = range.Start; t <= range.End; t = t.Add(TimeSpan.FromMinutes(15)))
                    yield return day.Date + t;
            }
        }

        // FIFO sırası: hastanın aynı doktor ve saat için bekleme kuyruğundaki konumu.
        private int? ComputeWaitlistPosition(int patientId)
        {
            var mine = _context.WaitlistEntries
                .Where(w => w.PatientId == patientId && !w.IsOfferSent)
                .OrderBy(w => w.CreatedAt)
                .ThenBy(w => w.Id)
                .FirstOrDefault();

            if (mine == null)
                return null;

            int ahead = _context.WaitlistEntries.Count(w =>
                !w.IsOfferSent &&
                w.DoctorId == mine.DoctorId &&
                w.SlotStartTime == mine.SlotStartTime &&
                (w.CreatedAt < mine.CreatedAt || (w.CreatedAt == mine.CreatedAt && w.Id < mine.Id)));

            return ahead + 1;
        }

        // Maksimum yığın (PriorityQueue): en yoğun branşlar en üstte çıkar.
        private List<DepartmentLoad> ComputeDepartmentLoads(List<Department> departments, int take)
        {
            var counts = _context.Appointments
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .GroupBy(a => a.DepartmentId)
                .Select(g => new { DepartmentId = g.Key, Total = g.Count() })
                .ToDictionary(x => x.DepartmentId, x => x.Total);

            var heap = new PriorityQueue<DepartmentLoad, int>();
            foreach (var d in departments)
            {
                int count = counts.TryGetValue(d.Id, out int c) ? c : 0;
                heap.Enqueue(new DepartmentLoad
                {
                    Name = d.Name,
                    LocationCode = d.LocationCode,
                    Count = count
                }, -count);
            }

            var result = new List<DepartmentLoad>();
            while (heap.Count > 0 && result.Count < take)
                result.Add(heap.Dequeue());

            return result;
        }

        private RoleDashboardViewModel BuildViewModel(
            string role,
            string fullName,
            string? startCode,
            string? endCode,
            DateTime? searchDateTime,
            string? message,
            string? error,
            int? slotDoctorId)
        {
            int? patientId = HttpContext.Session.GetInt32("PatientId");
            int? doctorId = HttpContext.Session.GetInt32("DoctorId");
            DateTime now = DateTime.Now;

            var baseAppointmentsQuery = _context.Appointments
                .Include(a => a.Patient).ThenInclude(p => p!.User)
                .Include(a => a.Doctor).ThenInclude(d => d!.User)
                .Include(a => a.Department)
                .AsQueryable();

            var baseWaitlistQuery = _context.WaitlistEntries
                .Include(w => w.Patient).ThenInclude(p => p!.User)
                .Include(w => w.Doctor).ThenInclude(d => d!.User)
                .Include(w => w.Department)
                .Where(w => !w.IsOfferSent)
                .AsQueryable();

            if (role == nameof(UserRole.Patient))
            {
                int pid = patientId ?? -1;
                baseAppointmentsQuery = baseAppointmentsQuery.Where(a => a.PatientId == pid);
                baseWaitlistQuery = baseWaitlistQuery.Where(w => w.PatientId == pid);
            }
            else if (role == nameof(UserRole.Doctor))
            {
                int did = doctorId ?? -1;
                baseAppointmentsQuery = baseAppointmentsQuery.Where(a => a.DoctorId == did);
                baseWaitlistQuery = baseWaitlistQuery.Where(w => w.DoctorId == did);
            }

            var visibleAppointments = baseAppointmentsQuery.ToList();
            var visibleWaitlist = baseWaitlistQuery
                .OrderBy(w => w.CreatedAt)
                .ThenBy(w => w.Id)
                .ToList();

            // AVL anahtarı (zaman, Id) bileşik olduğu için aynı saatteki farklı randevular birbirini silmez.
            var avlTree = new AvlTree<(DateTime, int), Appointment>();
            foreach (var appt in visibleAppointments)
                avlTree.Insert((appt.AppointmentDateTime, appt.Id), appt);

            var avlOrdered = avlTree.InOrderTraversal();
            var upcoming = avlOrdered
                .Where(a => a.Status == AppointmentStatus.Scheduled && a.AppointmentDateTime >= now)
                .ToList();

            var mergeSorted = SortingAndSearchAlgorithms.MergeSortByDate(visibleAppointments);
            var heapSorted = SortingAndSearchAlgorithms.HeapSortById(visibleAppointments);

            var fifoQueue = new WaitlistQueue();
            foreach (var w in visibleWaitlist)
                fifoQueue.Enqueue(w);

            ShortestPathResult? pathResult = null;
            if (!string.IsNullOrWhiteSpace(startCode) && !string.IsNullOrWhiteSpace(endCode))
            {
                var graph = _simulationService.BuildHospitalGraph();
                pathResult = graph.FindShortestPath(startCode.Trim(), endCode.Trim());
            }

            int? foundIdx = null;
            Appointment? foundAppt = null;
            if (searchDateTime.HasValue)
            {
                int idx = SortingAndSearchAlgorithms.BinarySearchByDate(mergeSorted, searchDateTime.Value);
                foundIdx = idx;
                if (idx >= 0)
                    foundAppt = mergeSorted[idx];
            }

            var connectionList = _context.HospitalConnections
                .Include(c => c.FromLocation)
                .Include(c => c.ToLocation)
                .ToList();

            bool isSuper = role == nameof(UserRole.SuperUser);
            var departments = _context.Departments.ToList();

            List<DateTime> earliestSlots = new();
            if (slotDoctorId.HasValue && slotDoctorId.Value > 0)
                earliestSlots = FindEarliestFreeSlots(slotDoctorId.Value, 6);

            return new RoleDashboardViewModel
            {
                Role = role,
                FullName = fullName,
                CurrentPatientId = patientId,
                CurrentDoctorId = doctorId,
                Departments = departments,
                Doctors = _context.Doctors.Include(d => d.User).Include(d => d.Department).ToList(),
                Patients = isSuper
                    ? _context.Patients.Include(p => p.User).ToList()
                    : new List<Patient>(),
                VisibleAppointments = visibleAppointments,
                AvlOrderedAppointments = avlOrdered,
                MergeSortedAppointments = mergeSorted,
                HeapSortedAppointments = heapSorted,
                VisibleWaitlist = visibleWaitlist,
                FifoQueueOrder = fifoQueue.ToList(),
                Locations = _context.HospitalLocations.ToList(),
                Connections = connectionList,
                LifoStackLogs = isSuper
                    ? _simulationService.GetOperationSnapshot()
                    : new List<OperationLog>(),
                ShortestPathResult = pathResult,
                RouteSegments = BuildRouteSegments(pathResult, connectionList),
                StartLocationCode = startCode,
                EndLocationCode = endCode,
                SearchDateTime = searchDateTime,
                BinarySearchIndex = foundIdx,
                BinarySearchFoundAppointment = foundAppt,
                StatusMessage = message,
                ErrorMessage = error,

                UpcomingAppointments = upcoming,
                NextAppointment = upcoming.FirstOrDefault(),
                UpcomingCount = upcoming.Count,
                TodayCount = avlOrdered.Count(a => a.Status != AppointmentStatus.Cancelled && a.AppointmentDateTime.Date == DateTime.Today),
                CancelledCount = visibleAppointments.Count(a => a.Status == AppointmentStatus.Cancelled),
                PendingWaitlistCount = visibleWaitlist.Count,
                WaitlistPosition = role == nameof(UserRole.Patient) ? ComputeWaitlistPosition(patientId ?? -1) : null,
                EarliestFreeSlots = earliestSlots,
                SlotDoctorId = slotDoctorId,
                DepartmentLoads = isSuper ? ComputeDepartmentLoads(departments, 5) : new List<DepartmentLoad>(),
                TotalAppointments = isSuper ? _context.Appointments.Count(a => a.Status != AppointmentStatus.Cancelled) : 0,
                TotalDoctors = isSuper ? _context.Doctors.Count() : 0,
                TotalPatients = isSuper ? _context.Patients.Count() : 0,
                SelfTestResults = SelfTests.RunAll()
            };
        }
    }
}
