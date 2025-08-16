using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;

namespace FYP__MehfilBook_.Controllers
{
    [AdminAuthFilter]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class AdminController : Controller
    {
        FYP_Context _db;

        public AdminController(FYP_Context db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Coupans()
        {
            var data = _db.discountCoupons.ToList();
            TempData["data"] = data;
            return View();
        }

        [HttpPost]
        public IActionResult Coupans(DiscountCoupons c)
        {
            var data = _db.discountCoupons.Where(x => x.Code == c.Code).FirstOrDefault();
            if(data != null)
            {
                SetCookie("error-msg", "coupon code already inserted");
            }
            else 
            {
                if (c.ExpiryDate < DateTime.Now)
                {
                    SetCookie("error-msg", "Insert a Future date");
                }
                else
                {
                    _db.discountCoupons.Add(c);
                    _db.SaveChanges();
                    SetCookie("success-msg", "coupon code inserted");
                }
            }
            return RedirectToAction("Coupans","Admin");
        }

        public IActionResult Banquet()
        {
            var data = _db.Users.Where(x => x.RoleId == 2).ToList();
            TempData["data"]=data; 
            return View();
        }
        [HttpPost]
        public IActionResult Banquet(Users u,string password)
        {
            if (u != null) {
                var data = _db.Users.Where(x => x.Email == u.Email).FirstOrDefault();
                var Cnic = _db.Users.Where(x => x.CNIC == u.CNIC).ToList();
                if (data != null)
                {
                    SetCookie("error-msg", "email already exist");
                }
                else
                {
                    if (Cnic.Count < 1)
                    {
                        if (u.Password == password)
                        {
                            _db.Users.Add(u);
                            u.RoleId = 2;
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
                        SetCookie("error-msg", "Only 1 user allowed in this Cnic");
                    }
                }
            }
            else
            {
                SetCookie("error-msg", "Null record");
            }
            return RedirectToAction("Banquet","Admin");
        }
        public IActionResult BanquetStatus(int id)
        {
            var data = _db.Users.Where(x => x.Id==id).FirstOrDefault();
            if (data != null) {
                if (data.IsActive == "Active")
                {
                    data.IsActive = "Deactive";
                    _db.SaveChanges();
                }
                else
                {
                    data.IsActive = "Active";
                    _db.SaveChanges();
                }
            }
            return RedirectToAction("Banquet", "Admin");
        }
        public IActionResult Vendors()
        {
            var data = _db.Users.Where(x => x.RoleId == 3).ToList();
            TempData["data"] = data;
            return View();
        }
        [HttpPost]
        public IActionResult Vendors(Users u, string password)
        {
            if (u != null)
            {
                var data = _db.Users.Where(x => x.Email == u.Email).FirstOrDefault();
                var Cnic = _db.Users.Where(x => x.CNIC == u.CNIC).ToList();
                if (data != null)
                {
                    SetCookie("error-msg", "email already exist");
                }
                else
                {
                    if (Cnic.Count < 1)
                    {
                        if (u.Password == password)
                        {
                            _db.Users.Add(u);
                            u.RoleId = 3;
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
                        SetCookie("error-msg", "Only 1 user allowed in this Cnic");
                    }
                }
            }
            else
            {
                SetCookie("error-msg", "Null record");
            }
            return RedirectToAction("Vendors", "Admin");
        }

        public IActionResult VendorStatus(int id)
        {
            var data = _db.Users.Where(x => x.Id == id).FirstOrDefault();
            if (data != null)
            {
                if (data.IsActive == "Active")
                {
                    data.IsActive = "Deactive";
                    _db.SaveChanges();
                }
                else
                {
                    data.IsActive = "Active";
                    _db.SaveChanges();
                }
            }
            return RedirectToAction("Vendors", "Admin");
        }

        public IActionResult Logout() 
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Auth", "Home");
        }
        private void SetCookie(string cookieName, string cookieValue)
        {
            CookieOptions option = new CookieOptions
            {
                Expires = DateTime.Now.AddSeconds(3) // Expires in 3 seconds
            };
            HttpContext.Response.Cookies.Append(cookieName, cookieValue, option);
        }
    }
}
