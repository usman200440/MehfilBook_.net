using FYP__MehfilBook_.Migrations;
using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static System.Net.Mime.MediaTypeNames;

namespace FYP__MehfilBook_.Controllers
{
    [BAdminAuthFilter]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class B_AdminController : Controller
    {
        FYP_Context _db;
        IHostEnvironment _environment;
 
        public B_AdminController(FYP_Context db, IHostEnvironment environment)
        {
            _db = db;
            _environment = environment;
        }
        public IActionResult Index()
        {
            var user = GetUserFromSession("b_admin");


            var invoices = _db.invoices
                .Include(i => i.SaleOrders)
                    .ThenInclude(so => so.Quotations)
                .ThenInclude(q => q.Banquet)
                .Where(i => i.SaleOrders != null
                            && i.SaleOrders.Quotations != null
                            && i.SaleOrders.Quotations.Banquet != null
                            && i.SaleOrders.Quotations.Banquet.UserId == user.Id)
                .ToList();

            decimal totalBanquetOnlyAmount = 0;


            foreach (var inv in invoices.Where(i => i.PaidStatus == "paid"))
            {
                var quotation = inv.SaleOrders.Quotations;
                decimal rate = quotation.Banquet_rates;
                decimal tax = quotation.Banquet_Tax;
                decimal banquetTotal = rate + (rate * (tax / 100));
                totalBanquetOnlyAmount += banquetTotal;
            }


            var paidbookings = invoices.Count(i => i.PaidStatus == "paid");
            var unpaidbookings = invoices.Count(i => i.PaidStatus == "unpaid");
            var cancelledbookings = invoices.Count(i => i.PaidStatus == "cancelled");

            ViewBag.TotalBanquetAmount = totalBanquetOnlyAmount;
            ViewBag.paid = paidbookings;
            ViewBag.unpaid = unpaidbookings;
            ViewBag.cancelled = cancelledbookings;

            var data = _db.Users.Find(user.Id);
            return View(data);
        }

        public IActionResult CreateBanquet()
        {
            var user = GetUserFromSession("b_admin");
            var banquetlist = _db.banquets.Where(x=>x.UserId == user.Id).ToList();
            TempData["banquet"]=banquetlist;
            return View();
        }

        [HttpPost]
        public IActionResult CreateBanquet(Banquet b, IFormFile[] Images)
        {
            if (Images.Length > 0)
            {
                if (b != null)
                {
                    var user = GetUserFromSession("b_admin");
                    var data = _db.banquets.Where(x => x.Location == b.Location).FirstOrDefault();
                    var filter_banquet = _db.banquets.Count(x => x.UserId == user.Id);
                    if (data == null)
                    {
                        if (filter_banquet < 3)
                        {
                            if (user.RoleId == 2)
                            {
                                _db.banquets.Add(b);
                                b.UserId = user.Id;
                                var changes = _db.SaveChanges();
                                if (changes > 0)
                                {
                                    var CRP = _environment.ContentRootPath;
                                    var folder = "wwwroot/uploads/";
                                    var fullFolderPath = Path.Combine(CRP, folder);

                                    if (!Directory.Exists(fullFolderPath))
                                    {
                                        Directory.CreateDirectory(fullFolderPath);
                                    }

                                    foreach (var image in Images)
                                    {
                                        var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                                        var file_name = Guid.NewGuid().ToString() + "_" + timestamp + "_" + Path.GetFileName(image.FileName);
                                        var combine_path = Path.Combine(fullFolderPath, file_name);

                                        using (var stream = new FileStream(combine_path, FileMode.Create))
                                        {
                                            image.CopyTo(stream);
                                        }

                                        BanquetImages banquet = new BanquetImages()
                                        {
                                            Name = file_name,
                                            Banquet_Id = b.b_id
                                        };
                                        _db.banquetImages.Add(banquet);
                                    }

                                    _db.SaveChanges();

                                }
                                SetCookie("success-msg", "Banquets create successfully");
                            }

                            else
                            {
                                SetCookie("error-msg", "Only Banquet admin create Banquets");
                            }
                        }

                        else
                        {
                            SetCookie("error-msg", "Only 3 banquets allowed");
                        }
                    }
                    else
                    {
                        SetCookie("error-msg", "Banquet already exists at this location.");
                    }
                }
                else
                {
                    SetCookie("error-msg", "Null Record");
                }
            }
            else
            {
                SetCookie("error-msg", "Select a Image please");
            }
            return RedirectToAction("CreateBanquet","B_Admin");
        }

        public IActionResult BanquetStatus(int id)
        {
            var data = _db.banquets.Where(x => x.b_id == id).FirstOrDefault();
            if (data != null)
            {
                if (data.isActive == "Active")
                {
                    data.isActive = "Deactive";
                    _db.SaveChanges();
                }
                else
                {
                    data.isActive = "Active";
                    _db.SaveChanges();
                }
            }
            return RedirectToAction("CreateBanquet", "B_Admin");
        }

        public IActionResult update_banquet_page(int id)
        {
            if(id == null)
            {
                SetCookie("error-msg", "Null banquet id");
                return RedirectToAction("CreateBanquet", "B_Admin");
            }
            var data = _db.banquets.Find(id);
            return View(data);
        }
        public IActionResult UpdateBanquet(Banquet b)
        {
            if (b == null)
            {
                SetCookie("error-msg", "Null record for update");
                return RedirectToAction("CreateBanquet", "B_Admin");
            }
            var data = _db.banquets.Find(b.b_id);
            data.BanquetName=b.BanquetName;
            data.Capacity=b.Capacity;
            data.type=b.type;
            data.rates=b.rates;
            data.Location=b.Location;
            data.Tax=b.Tax;
            _db.SaveChanges();
            SetCookie("success-msg", "Update banquet id = " +b.b_id);
            return RedirectToAction("CreateBanquet", "B_Admin");
        }

        // GET: Banquet Images
        public IActionResult BanquetImages(int id)
        {
            var banquet = _db.banquets.Find(id);
            var data = _db.banquetImages.Where(x => x.Banquet_Id == id).ToList();

            if (banquet != null)
            {
                TempData["BanquetName"] = banquet.BanquetName;
                TempData["BanquetType"] = banquet.type;
                TempData["BanquetID"] = banquet.b_id;
            }

            return View(data);
        }

        // POST: Delete Banquet Image
        [HttpPost]
        public IActionResult DeleteBanquetImage(int id)
        {
            var image = _db.banquetImages.Find(id);

            if (image != null)
            {
                var banquet = _db.banquets.Find(image.Banquet_Id);
                if (banquet != null)
                {
                    TempData["BanquetName"] = banquet.BanquetName;
                    TempData["BanquetType"] = banquet.type;
                    TempData["BanquetID"] = banquet.b_id;
                }

                int banquetId = image.Banquet_Id;

                _db.banquetImages.Remove(image);
                _db.SaveChanges();

                return RedirectToAction("BanquetImages", "B_Admin", new { id = banquetId });
            }

            return NotFound();
        }

        public IActionResult AddMoreImages(int banquetId , IFormFile Images)
        {
            if(banquetId == null)
            {
                SetCookie("error-msg", "banquet id not found");
                return RedirectToAction("CreateBanquet", "B_Admin");
            }
            if (Images != null)
            {
                var CRP = _environment.ContentRootPath;
                var folder = "wwwroot/uploads/";
                var fullFolderPath = Path.Combine(CRP, folder);
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var file_name = Guid.NewGuid().ToString() + "_" + timestamp + "_" + Path.GetFileName(Images.FileName);
                var combine_path = Path.Combine(fullFolderPath, file_name);

                using (var stream = new FileStream(combine_path, FileMode.Create))
                {
                    Images.CopyTo(stream);
                }

                BanquetImages banquet = new BanquetImages()
                {
                    Name = file_name,
                    Banquet_Id = banquetId
                };
                _db.banquetImages.Add(banquet);
                _db.SaveChanges();
                return RedirectToAction("BanquetImages", "B_Admin", new { id = banquetId });
            }
            else
            {
                SetCookie("error-msg", "null image inserted");
                return RedirectToAction("CreateBanquet", "B_Admin");
            }
        }

        public IActionResult Food()
        {
            var data = _db.Users
                .Where(x => x.RoleId == 3)
                .Include(u => u.packages)
                    .ThenInclude(p => p.Foods)
                .ToList();

            return View(data);
        }

        public IActionResult Booking()
        {
            var user = GetUserFromSession("b_admin");

            var banquetList = _db.banquets
                .Where(x => x.UserId == user.Id)
                .Select(b => new
                {
                    b.b_id,
                    b.BanquetName,
                    b.Tax,
                    b.rates,
                    b.Capacity
                })
                .ToList();

            var packageList = _db.packages
                .Where(p => p.IsActive == "Active")
                .Include(p => p.User)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Tax,
                    p.price,
                    p.User.Email
                })
                .ToList();

            var discountCoupons = _db.discountCoupons
                .Where(c => c.isValid == "valid" && c.ExpiryDate > DateTime.Today)
                .Select(c => new
                {
                    c.CouponID,
                    DisplayText = c.Code + " - " + c.DiscountValue,
                    DiscountValue=c.DiscountValue
                })
                .ToList();

            var userList = _db.Users
                .Where(u => u.RoleId == 4)
                .Select(u => new
                {
                    u.Id,
                    FullName = u.FirstName + " " + u.LastName,
                    u.Email
                })
                .ToList();

            var combinedData = new
            {
                Banquets = banquetList,
                Packages = packageList,
                Coupons = discountCoupons,
                Users = userList,
                SelectedBanquetTax = banquetList.FirstOrDefault()?.Tax ?? 0,
                SelectedBanquetRate = banquetList.FirstOrDefault()?.rates ?? 0,
                SelectedPackageTax = packageList.FirstOrDefault()?.Tax ?? 0,
                SelectedPackageRate = packageList.FirstOrDefault()?.price ?? 0
            };

            TempData["CombinedData"] = JsonConvert.SerializeObject(combinedData);

            return View();
        }

        [HttpPost]
        public IActionResult Booking(Quotations c)
        {
            if(c.Vendor_Rates == null)
            {
                c.Vendor_Rates = 0;
                c.Vendor_Tax = 0;
            }
            var dateFilter = _db.quotations.Where(x=>x.EventDate == c.EventDate && x.BanquetID == c.BanquetID && x.Status != "cancelled").FirstOrDefault();
            var guest = _db.banquets.Where(x => x.b_id == c.BanquetID).FirstOrDefault();
            if (guest.Capacity < c.GuestsCount)
            {
                SetCookie("error-msg", "Invalid Guest count according to banquet capacity");
            }
            else
            {
                if (c.EventDate > DateTime.Now)
                {
                    if (dateFilter != null)
                    {
                        SetCookie("error-msg", "Banquet already booked on this date");
                    }
                    else
                    {
                        _db.quotations.Add(c);
                        _db.SaveChanges();
                        SaleOrders saleorder = new SaleOrders()
                        {
                            QuotationID = c.QuotationID,
                            FinalAmount = c.TotalAmount,
                            OrderDate = DateTime.Now
                        };
                        _db.saleOrders.Add(saleorder);
                        _db.SaveChanges();
                        var id = saleorder.OrderID;
                        Invoices invoices = new Invoices()
                        {
                            OrderID = id,
                            InvoiceDate = DateTime.Now,
                            PaidStatus = "unpaid",
                            TotalAmount = c.TotalAmount,
                            RemainingAmount = c.TotalAmount
                        };
                        _db.invoices.Add(invoices);
                        _db.SaveChanges();
                        var coupan = _db.discountCoupons.Find(c.CouponID);
                        if (coupan != null)
                        {
                            coupan.isValid = "used";
                        }
                        _db.SaveChanges();
                        SetCookie("success-msg", "Booking Created Successfully");

                    }
                }
                else
                {
                    SetCookie("error-msg", "Select a Future Date");
                }
            }
            return RedirectToAction("Booking");
        }


        public IActionResult Booking_List()
        {
            var user = GetUserFromSession("b_admin");
            var data = _db.banquets
                          .Where(x => x.UserId == user.Id)
                          .Include(x => x.Quotations) 
                          .ToList(); 

           
            foreach (var banquet in data)
            {
                banquet.Quotations = banquet.Quotations.Where(q => q.Status != "cancelled").ToList();
            }

            return View(data);
        }

        public IActionResult Invoice()
        {
            var user = GetUserFromSession("b_admin");
            var data = _db.invoices
     .Include(inv => inv.SaleOrders)
         .ThenInclude(so => so.Quotations)
             .ThenInclude(q => q.Users)
     .Include(inv => inv.SaleOrders)
         .ThenInclude(so => so.Quotations)
             .ThenInclude(q => q.Banquet)
     .Include(inv => inv.SaleOrders)
         .ThenInclude(so => so.Quotations)
             .ThenInclude(q => q.DiscountCoupons)
     .Where(inv => inv.SaleOrders.Quotations.Banquet.UserId != null && inv.SaleOrders.Quotations.Banquet.UserId == user.Id).ToList();

            return View(data);
        }

        [HttpPost]
        public IActionResult recieveamount(int recieve , int id)
        {
            var data = _db.invoices.Where(x => x.InvoiceID == id).FirstOrDefault();
            if (data.PaidStatus == "unpaid")
            {
                data.RemainingAmount = data.RemainingAmount - recieve;
                _db.SaveChanges();
                if(data.RemainingAmount == 0)
                {
                    data.PaidStatus = "paid";
                    _db.SaveChanges();
                }
                SetCookie("success-msg",recieve +  " rps payment recieved");
            }
            else
            {
                SetCookie("error-msg", "paid status cannot be equal to unpaid");
            }
            return RedirectToAction("Invoice");
        }

        public IActionResult SaleOrder(int id)
        {
            var user = GetUserFromSession("b_admin");
            var invoice = _db.invoices
     .Include(i => i.SaleOrders)
         .ThenInclude(s => s.Quotations)
             .ThenInclude(q => q.Users)
     .Include(i => i.SaleOrders)
         .ThenInclude(s => s.Quotations)
             .ThenInclude(q => q.Banquet)
     .Include(i => i.SaleOrders)
         .ThenInclude(s => s.Quotations)
             .ThenInclude(q => q.DiscountCoupons)
             .Where(inv => inv.SaleOrders.Quotations.Banquet.UserId != null && inv.SaleOrders.Quotations.Banquet.UserId == user.Id)
     .FirstOrDefault(i => i.InvoiceID == id);


            if (invoice == null)
            {
                return NotFound();
            }
            Console.WriteLine(invoice);
            return View(invoice);
        }


        public IActionResult cancelled_quotation(int id)
        {
            var data = _db.invoices.Find(id);
            if(data.PaidStatus == "paid")
            {
                SetCookie("error-msg", "paid status cannot be changed into cancelled");
            }
            if (data.PaidStatus == "cancelled")
            {
                SetCookie("error-msg", "record already cancelled");
            }
            data.PaidStatus = "cancelled";
            _db.SaveChanges();
            SetCookie("success-msg", "Record cancelled successfully");
            return RedirectToAction("Invoice");
        }
        
        public IActionResult Coupon()
        {
            var data = _db.discountCoupons.Where(x => x.isValid == "valid" && x.ExpiryDate > DateTime.Now).ToList();
            return View(data);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Auth", "Home");
        }

        public IActionResult User()
        {
            var data = _db.Users.Where(x => x.RoleId == 4).ToList();
            TempData["data"] = data;
            return View();
        }
        [HttpPost]
        public IActionResult User(Users u, string password)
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
                            u.RoleId = 4;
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
                SetCookie("error-msg", "Null record");
            }
            return RedirectToAction("User", "B_Admin");
        }


        private Users GetUserFromSession(string key)
        {
            var userJson = HttpContext.Session.GetString(key);
            if (string.IsNullOrEmpty(userJson))
            {
                return null;
            }
            return JsonConvert.DeserializeObject<Users>(userJson);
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
