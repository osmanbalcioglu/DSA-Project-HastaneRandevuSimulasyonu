using System.Text;
using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.Models;
using Microsoft.AspNetCore.Identity;

namespace HastaneRandevuSimulasyonu.Services
{
    // Geliştirme ortamı için: accounts.txt içindeki hesapları veritabanına ekler.
    // Aynı kullanıcı adına sahip hesaplar atlanır; mevcut kullanıcılar değiştirilmez ve silinmez.
    public static class AccountSeeder
    {
        public static void Seed(IServiceProvider services, string contentRoot)
        {
            string path = Path.Combine(contentRoot, "accounts.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("accounts.txt bulunamadı; hesap yüklemesi atlandı.");
                return;
            }

            try
            {
                var context = services.GetRequiredService<AppDbContext>();
                var hasher = new PasswordHasher<User>();

                var usernames = new HashSet<string>(
                    context.Users.Select(u => u.Username).ToList(), StringComparer.OrdinalIgnoreCase);
                var departments = context.Departments.ToList()
                    .ToDictionary(d => d.Name, d => d, StringComparer.OrdinalIgnoreCase);
                var roomKeys = new HashSet<string>(
                    context.Doctors.Select(d => d.RoomCode).ToList().Select(RoomCodeHelper.Key));

                int added = 0;
                int skipped = 0;

                User? AddUser(string username, string password, string fullName, UserRole role)
                {
                    if (usernames.Contains(username))
                    {
                        skipped++;
                        return null;
                    }

                    var user = new User { Username = username, FullName = fullName, Role = role };
                    user.PasswordHash = hasher.HashPassword(user, password);
                    context.Users.Add(user);
                    usernames.Add(username);
                    added++;
                    return user;
                }

                string section = string.Empty;
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith('#'))
                        continue;

                    if (line.StartsWith('[') && line.EndsWith(']'))
                    {
                        section = line[1..^1].Trim();
                        continue;
                    }

                    string[] parts = line.Split('|').Select(p => p.Trim()).ToArray();

                    switch (section)
                    {
                        case "SÜPER KULLANICILAR" when parts.Length >= 3:
                            AddUser(parts[0], parts[1], parts[2], UserRole.SuperUser);
                            break;

                        case "HASTALAR" when parts.Length >= 5:
                        {
                            var patientUser = AddUser(parts[0], parts[1], parts[2], UserRole.Patient);
                            if (patientUser != null)
                            {
                                context.Patients.Add(new Patient
                                {
                                    User = patientUser,
                                    IdentityNumber = parts[3],
                                    PhoneNumber = parts[4]
                                });
                            }
                            break;
                        }

                        case "DOKTORLAR" when parts.Length >= 6:
                        {
                            if (usernames.Contains(parts[0]))
                            {
                                skipped++;
                                break;
                            }

                            string roomKey = RoomCodeHelper.Key(parts[5]);
                            if (!RoomCodeHelper.IsValidFormat(parts[5]) || roomKeys.Contains(roomKey))
                            {
                                Console.WriteLine($"Doktor atlandı (oda geçersiz ya da dolu): {parts[0]} - {parts[5]}");
                                skipped++;
                                break;
                            }

                            if (!departments.TryGetValue(parts[3], out var department))
                            {
                                department = new Department { Name = parts[3], LocationCode = parts[4] };
                                context.Departments.Add(department);
                                departments[parts[3]] = department;
                            }

                            var doctorUser = AddUser(parts[0], parts[1], parts[2], UserRole.Doctor);
                            if (doctorUser != null)
                            {
                                context.Doctors.Add(new Doctor
                                {
                                    User = doctorUser,
                                    Department = department,
                                    RoomCode = RoomCodeHelper.Display(parts[5])
                                });
                                roomKeys.Add(roomKey);
                            }
                            break;
                        }

                        default:
                            // ESKİ HESAPLAR ve bilinmeyen bölümler okunmaz.
                            break;
                    }
                }

                context.SaveChanges();
                Console.WriteLine($"accounts.txt: {added} hesap eklendi, {skipped} hesap atlandı (mevcut ya da geçersiz).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hesap yüklemesi atlandı: {ex.Message}");
            }
        }
    }
}
