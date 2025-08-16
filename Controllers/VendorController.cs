using FYP__MehfilBook_.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace FYP__MehfilBook_.Controllers
{
    [VendorAuthFilter]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class VendorController : Controller
    {
        FYP_Context _db;

        public VendorController(FYP_Context db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var user = GetUserFromSession("vendor");

 
            var invoices = _db.invoices
                .Include(i => i.SaleOrders)
                    .ThenInclude(so => so.Quotations)
                .ThenInclude(q => q.Banquet)
                .Where(i => i.SaleOrders != null
                            && i.SaleOrders.Quotations != null
                            && i.SaleOrders.Quotations.FoodPackages != null
                            && i.SaleOrders.Quotations.FoodPackages.UserID == user.Id)
                .ToList();

            decimal totalBanquetOnlyAmount = 0;


            foreach (var inv in invoices.Where(i => i.PaidStatus == "paid"))
            {
                var quotation = inv.SaleOrders.Quotations;

                decimal rate = quotation.Vendor_Rates ?? 0m;  
                decimal tax = quotation.Vendor_Tax ?? 0m;     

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
        public IActionResult Package()
        {
            var user = GetUserFromSession("vendor");
            var data = _db.packages.Where(x => x.UserID == user.Id).ToList();
            TempData["package"] = data;
            return View();
        }

        [HttpPost]
        public IActionResult Package(Package p, List<string> foodNames, List<int> foodQtys)
        {
            var user = GetUserFromSession("vendor");
            if (user == null)
            {
                SetCookie("error-msg", "User not found in vendor dashboard");
                return RedirectToAction("Package");
            }

            // Check if package with same name already exists for the user
            var existingPackage = _db.packages
                .FirstOrDefault(x => x.Name == p.Name && x.UserID == user.Id);

            if (existingPackage != null)
            {
                SetCookie("error-msg", "Package name already inserted");
                return RedirectToAction("Package");
            }

            // Assign User ID and Save Package First
            p.UserID = user.Id;
            _db.packages.Add(p);
            _db.SaveChanges(); // Now p.Id is generated

            // Prepare food items list
            List<Foods> foodsToAdd = new List<Foods>();

            for (int i = 0; i < foodNames.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(foodNames[i]) && foodQtys[i] > 0)
                {
                    var food = new Foods
                    {
                        food_name = foodNames[i],
                        qty = foodQtys[i],
                        packageId = p.Id // foreign key
                    };
                    foodsToAdd.Add(food);
                }
            }

            if (foodsToAdd.Count > 0)
            {
                _db.foods.AddRange(foodsToAdd);
                _db.SaveChanges();
            }

            SetCookie("success-msg", "Food Package Inserted Successfully");
            return RedirectToAction("Package");
        }

        public IActionResult VendorStatus(int id)
        {
            var data = _db.packages.Where(x => x.Id == id).FirstOrDefault();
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
            return RedirectToAction("Package");
        }

        public IActionResult update_package_page(int id)
        {
            if (id == null)
            {
                SetCookie("error-msg", "Null banquet id");
                return RedirectToAction("Package");
            }
            var data = _db.packages.Find(id);
            return View(data);
        }

        public IActionResult UpdatePackage(Package p)
        {
            if (p == null)
            {
                SetCookie("error-msg", "Null record for update");
                return RedirectToAction("Package");
            }
            var data = _db.packages.Find(p.Id);
            data.Name=p.Name;
            data.price=p.price;
            data.person=p.person;
            data.Tax = p.Tax;
            _db.SaveChanges();
            SetCookie("success-msg", "Update package id = " + p.Id);
            return RedirectToAction("Package");
        }

        public IActionResult PackageFood(int id)
        {
            var package = _db.packages.Where(x=>x.Id==id).FirstOrDefault();
            var data = _db.foods.Where(x => x.packageId == id).ToList();

            TempData["PackageData"] = package;
            return View(data);
        }

        public IActionResult DeleteFood(int id)
        {
            var food = _db.foods.Find(id);
            if (food != null)
            {
                int packageId = food.packageId;
                _db.foods.Remove(food);
                _db.SaveChanges();
                return RedirectToAction("PackageFood", new { id = packageId });
            }
            return NotFound();
        }

        public IActionResult Add_More_Food(int id, List<string> foodNames, List<int> foodQtys)
        {
            List<Foods> foodsToAdd = new List<Foods>();

            for (int i = 0; i < foodNames.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(foodNames[i]) && foodQtys[i] > 0)
                {
                    var food = new Foods
                    {
                        food_name = foodNames[i],
                        qty = foodQtys[i],
                        packageId = id // foreign key
                    };
                    foodsToAdd.Add(food);
                }
            }

            if (foodsToAdd.Count > 0)
            {
                _db.foods.AddRange(foodsToAdd);
                _db.SaveChanges();
            }

            SetCookie("success-msg", "Food Package add successfully");
            return RedirectToAction("PackageFood", new { id = id });
        }

        public IActionResult Invoice()
        {
            var user = GetUserFromSession("vendor");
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
     .Where(inv => inv.SaleOrders.Quotations.FoodPackages.UserID != null && inv.SaleOrders.Quotations.FoodPackages.UserID == user.Id).ToList();

            return View(data);
        }

        public IActionResult InvoiceFood(int id)
        {
            var data = _db.foods.Where(x=>x.packageId == id).ToList();
            
            if (data == null)
            {
                return NotFound();
            }
            Console.WriteLine(data);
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
