using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Newtonsoft.Json;
using System.Diagnostics;

namespace FYP__MehfilBook_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        FYP_Context _db;

        public HomeController(ILogger<HomeController> logger,IConfiguration configuration,FYP_Context db)
        {
            _logger = logger;
            _db = db;
        }

        

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Auth() 
        { 
            return View();
        }

        [HttpPost]
        public IActionResult Auth(Auth a,string password)
        {
            if(a.Register == null && a.Login != null)
            {
                var credentials = _db.Users.Where(x => x.Email == a.Login.email).FirstOrDefault();
                if (credentials != null) {
                    if (credentials.Password == a.Login.password)
                    {
                        if (credentials.IsActive == "Deactive")
                        {
                            SetCookie("error-msg", "Account Deactivated");
                            return RedirectToAction("Auth");
                        }
                        else
                        {
                            if (credentials.RoleId == 1)
                            {
                                var data = JsonConvert.SerializeObject(credentials);
                                HttpContext.Session.SetString("admin", data);
                                return RedirectToAction("Index", "Admin");
                            }
                            else if (credentials.RoleId == 2)
                            {
                                var data = JsonConvert.SerializeObject(credentials);
                                HttpContext.Session.SetString("b_admin", data);
                            }
                            else if (credentials.RoleId == 3)
                            {
                                var data = JsonConvert.SerializeObject(credentials);
                                HttpContext.Session.SetString("vendor", data);
                            }
                            else
                            {
                                var data = JsonConvert.SerializeObject(credentials);
                                HttpContext.Session.SetString("client", data);
                                return RedirectToAction("Index", "Client");
                            }
                        }
                    }
                    else
                    {
                        SetCookie("error-msg", "Invalid Password");
                    }
                }
                else
                {
                    SetCookie("error-msg", "Invalid Email");
                }
            }
            else if(a.Register != null && a.Login == null)
            {
                var data = _db.Users.Where(x => x.Email == a.Register.Email).FirstOrDefault();
                var Cnic = _db.Users.Where(x => x.CNIC == a.Register.CNIC).ToList();
                if (data != null) 
                {
                    SetCookie("error-msg", "Email Already in Use");
                }
                else
                {
                    if (Cnic.Count < 1)
                    {
                        if (a.Register.Password == password)
                        {
                            _db.Users.Add(a.Register);
                            a.Register.RoleId = 4;
                            _db.SaveChanges();
                            SetCookie("success-msg", "record inserted");
                        }
                        else
                        {
                            SetCookie("error-msg", "password does'nt match");
                        }
                    }
                    else
                    {
                        SetCookie("error-msg", "Only 4 user allowed in this Cnic");
                    }
                }
            }
            else
            {

            }

            return RedirectToAction("Auth");
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgetPassword(string email, string cnic, string newPassword, string confirmPassword)
        {
            var user = _db.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                SetCookie("error-msg", "Email not found");
                return RedirectToAction("ForgetPassword");
            }

            if (user.CNIC != cnic)
            {
                SetCookie("error-msg", "Invalid CNIC");
                return RedirectToAction("ForgetPassword");
            }

            if (newPassword != confirmPassword)
            {
                SetCookie("error-msg", "Passwords do not match");
                return RedirectToAction("ForgetPassword");
            }

            if (newPassword.Length < 6)
            {
                SetCookie("error-msg", "Password must be at least 6 characters.");
                return RedirectToAction("ForgetPassword");
            }

            user.Password = newPassword;
            _db.SaveChanges();

            SetCookie("success-msg", "Password changed successfully");
            return RedirectToAction("Auth");
        }

        public IActionResult Role_Seeder()
        {
            var rolesToInsert = new List<Roles>
    {
        new Roles { RoleName = "admin" },
        new Roles { RoleName = "b_admin" },
        new Roles { RoleName = "vendor" },
        new Roles { RoleName = "client" }
    };

            int insertedCount = 0;
            int existedCount = 0;

            foreach (var role in rolesToInsert)
            {
                bool exists = _db.Roles.Any(r => r.RoleId == role.RoleId || r.RoleName.ToLower() == role.RoleName.ToLower());
                if (!exists)
                {
                    _db.Roles.Add(role);
                    insertedCount++;
                }
                else
                {
                    existedCount++;
                }
            }

            if (insertedCount > 0)
            {
                _db.SaveChanges();
                SetCookie("success-msg", $"{insertedCount} new role(s) inserted. {existedCount} already existed.");

            }
            else
            {
                SetCookie("info-msg", "All roles already exist.");
            }

            return RedirectToAction("Auth");
        }
        public IActionResult Admin_seeder()
        {
            var data = _db.Roles.FirstOrDefault(x => x.RoleName != null && x.RoleName.ToLower() == "admin");

            if (data == null || data.RoleId == null)
            {
                SetCookie("error-msg", "Admin role not found or invalid RoleId. Please run Role_Seeder");
                return RedirectToAction("Auth");
            }

            var admin = _db.Users.FirstOrDefault(x => x.FirstName == "admin");
            if (admin != null)
            {
                SetCookie("error-msg", "Admin already inserted");
                return RedirectToAction("Auth");
            }

            Users user = new Users()
            {
                FirstName = "admin",
                LastName = "admin",
                Email = "admin@gmail.com",
                Password = "admin123",
                Phone = "000000000",
                CNIC = "00000-000000-0",
                RoleId = data.RoleId // use Value since it's nullable
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            SetCookie("success-msg", "Admin Data registered");

            return RedirectToAction("Auth");
        }


        private void SetCookie(string cookieName, string cookieValue)
        {
            CookieOptions option = new CookieOptions
            {
                Expires = DateTime.Now.AddSeconds(3) // Expires in 3 seconds
            };
            HttpContext.Response.Cookies.Append(cookieName, cookieValue, option);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
