using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;

namespace FYP__MehfilBook_.Controllers
{
    [ClientAuthFilter]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ClientController : Controller
    {
        FYP_Context _db;

        public ClientController(FYP_Context db)
        {
            _db = db;
        }

    public IActionResult Index()
    {
            HttpContext.Session.Remove("vendor");
            // Last 4 users (vendors)
            var data = _db.Users
                      .Where(x => x.RoleId == 3)
                      .OrderByDescending(x => x.Id) // ya koi aur orderable field
                      .Take(4)
                      .ToList();
        TempData["vendors"] = data;

        // Last 4 active banquets with images & user
        var banquet = _db.banquets
                         .Include(b => b.BanquetImages)
                         .Include(b => b.Users)
                         .Where(b => b.isActive == "Active")
                         .OrderByDescending(b => b.b_id) // ya koi aur field
                         .Take(4)
                         .ToList();
        TempData["banquet"] = banquet;

        return View();
    }

        public IActionResult About()
        {
            HttpContext.Session.Remove("vendor");
            return View();
        }
        public IActionResult Contact()
        {
            HttpContext.Session.Remove("vendor");
            return View();
        }
        public IActionResult Banquet()
        {
            HttpContext.Session.Remove("vendor");
            var banquet = _db.banquets
                         .Include(b => b.BanquetImages)
                         .Include(b => b.Users)
                         .Where(b => b.isActive == "Active")
                         .OrderByDescending(b => b.b_id)
                         .ToList();
            TempData["banquet"] = banquet;
            return View();
        }

        public IActionResult Booking_Banquet(int id)
        {
            var banquet = _db.banquets
                          .Include(x => x.BanquetImages).Include(y=>y.Users)
                          .FirstOrDefault(x => x.b_id == id);

            if (banquet == null)
                return NotFound();

            var vendorSession = HttpContext.Session.GetString("vendor");
            Package package = null;
            if (!string.IsNullOrEmpty(vendorSession))
            {
                package = JsonConvert.DeserializeObject<Package>(vendorSession);
            }

            var vendors = _db.packages.Include(y => y.Foods).Include(x => x.User).Where(z=>z.IsActive =="Active").ToList();
            var bookings = _db.quotations
                  .Where(x => x.BanquetID == id && x.EventDate > DateTime.Now && x.Status != "cancelled")
                  .ToList();
            // Pass data using ViewBag
            ViewBag.Banquet = banquet;
            ViewBag.Vendors = vendors;
            ViewBag.SelectedPackage = package;
            ViewBag.Bookings = bookings ?? new List<Quotations>();
            return View();
        }


        public IActionResult Package(int id, int booking_id)
        {
            var data = _db.packages.Find(id);

            if (data == null)
                return NotFound();

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("vendor")))
            {
                var vendor = JsonConvert.SerializeObject(data);
                HttpContext.Session.SetString("vendor", vendor);
                SetCookie("success-msg", "Package added Successfully");
            }
            else
            {
                SetCookie("error-msg", "Package already added. Please clear the first package.");
            }

            return Redirect($"/Client/Booking_Banquet/{booking_id}");
        }

        public IActionResult ClearPackage(int booking_id)
        {
            if (HttpContext.Session.GetString("vendor") != null)
            {
                HttpContext.Session.Remove("vendor");
                SetCookie("success-msg",  "Remove package successfully.");
            }
            else
            {
                SetCookie("error-msg", "Session already cleared.");
            }

            return Redirect($"/Client/Booking_Banquet/{booking_id}");
        }

        public IActionResult Quotation(Quotations q , [FromForm] string coupon) 
        {
            var client = GetUserFromSession("client");
            var discount_code = _db.discountCoupons.Where(x => x.Code == coupon && x.ExpiryDate > DateTime.Now && x.isValid == "valid").FirstOrDefault();
            var datefilter =  _db.quotations.Where(x=>x.EventDate==q.EventDate && x.BanquetID == q.BanquetID).FirstOrDefault();
            if (q == null)
            {
                return RedirectToAction("Index");
            }
            if (datefilter != null)
            {
                SetCookie("error-msg", "Banquet already booked on this date | please reselect your data");
                return Redirect($"/Client/Booking_Banquet/{q.BanquetID}");
            }
            if (q.EventDate <= DateTime.Now)
            {
                SetCookie("error-msg", "Insert a Future Date | please reselect your data");
                return Redirect($"/Client/Booking_Banquet/{q.BanquetID}");
            }
            if(coupon != null)
            {
                if (discount_code == null) 
                {
                    SetCookie("error-msg", "Invalid Coupon Code | please reselect your data");
                    return Redirect($"/Client/Booking_Banquet/{q.BanquetID}");
                }
            }
            var dis_value = discount_code?.DiscountValue ?? 0;
            decimal discountedBanquetRate = q.Banquet_rates - (q.Banquet_rates * dis_value / 100);
            decimal banquetTotal = discountedBanquetRate + (discountedBanquetRate * q.Banquet_Tax / 100);
            decimal vendorTotal = (decimal)(q.Vendor_Rates + (q.Vendor_Rates * q.Vendor_Tax / 100));

            Quotations quotations = new Quotations()
            {
                BanquetID = q.BanquetID,
                PackageID = q.PackageID,
                Banquet_rates = discountedBanquetRate,
                Banquet_Tax = q.Banquet_Tax,
                Vendor_Rates = q.Vendor_Rates,
                Vendor_Tax = q.Vendor_Tax,
                CouponID = q.CouponID,
                GuestsCount = q.GuestsCount,
                EventDate = q.EventDate,
                CustomerID = client.Id,
                TotalAmount = banquetTotal + vendorTotal
            };
            var banquet = _db.banquets.Where(x => x.b_id == q.BanquetID).FirstOrDefault();
            ViewBag.banquet = banquet;
            var package = _db.packages.Where(x => x.Id == q.PackageID).FirstOrDefault();
            ViewBag.package = package;
            if (discount_code != null)
            {
                ViewBag.coupon = discount_code;
            }
            else
            {
                ViewBag.coupon = null;
            }
            ViewBag.user = client;

            string quotationsJson = JsonConvert.SerializeObject(quotations);
            HttpContext.Session.SetString("QuotationSession", quotationsJson);

            return View(quotations);
        }

        public IActionResult PlaceOrder(int id)
        {
            if (id == 2)
            {
                string quotationsJson = HttpContext.Session.GetString("QuotationSession");

                if (string.IsNullOrEmpty(quotationsJson))
                {
                    return RedirectToAction("Index");
                }

                Quotations quotation = JsonConvert.DeserializeObject<Quotations>(quotationsJson);
                _db.quotations.Add(quotation);
                if (quotation.PackageID.HasValue)
                {
                    var validPackage = _db.packages.FirstOrDefault(p => p.Id == quotation.PackageID.Value);
                    if (validPackage == null)
                    {
                        quotation.PackageID = null;
                        quotation.FoodPackages = null;
                    }
                }

                _db.SaveChanges();

                SaleOrders saleOrders = new SaleOrders()
                {
                    OrderDate = DateTime.Now,
                    FinalAmount = quotation.TotalAmount,
                    QuotationID = quotation.QuotationID,
                };
                _db.saleOrders.Add(saleOrders);
                _db.SaveChanges();

                Invoices invoices = new Invoices()
                {
                    TotalAmount = quotation.TotalAmount,
                    InvoiceDate = DateTime.Now,
                    RemainingAmount = quotation.TotalAmount,
                    OrderID = saleOrders.OrderID
                };

                _db.invoices.Add(invoices);
                _db.SaveChanges();

                var coupon = _db.discountCoupons.Where(x => x.CouponID == quotation.CouponID).FirstOrDefault();
                if (coupon != null)
                {
                    coupon.isValid = "used";
                    _db.SaveChanges();
                }

                SetCookie("success-msg", "Banquet Booked Successfully");
                HttpContext.Session.Remove("QuotationSession");
            }
            else if(id == 1)
            {
                HttpContext.Session.Remove("QuotationSession");
                HttpContext.Session.Remove("vendor");
                SetCookie("info-msg", "Quotaion Cancelled");
            }
            return RedirectToAction("Index");
        }

        public IActionResult user_bookings()
        {
            var user = GetUserFromSession("client");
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
     .Where(inv => inv.SaleOrders.Quotations.Users.Id != null && inv.SaleOrders.Quotations.Users.Id == user.Id).ToList();

            return View(data);
        }
        public IActionResult DetailedBooking(int id)
        {
            var user = GetUserFromSession("client");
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
             .Include(inv => inv.SaleOrders)
         .ThenInclude(so => so.Quotations)
             .ThenInclude(q => q.FoodPackages)
     .Where(inv => inv.SaleOrders.Quotations.Users.Id != null && inv.SaleOrders.Quotations.Users.Id == user.Id && inv.SaleOrders.QuotationID==id).FirstOrDefault();

            var food = _db.foods.Where(x => x.packageId == data.SaleOrders.Quotations.PackageID).ToList();
            TempData["food"] = food;

            return View(data);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Auth", "Home");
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
