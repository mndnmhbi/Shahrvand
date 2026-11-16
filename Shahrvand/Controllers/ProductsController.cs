using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shahrvand.Models;
using System.IO;
using System.Data.Entity;
using Shahrvand.Models.ViewModels;

namespace Shahrvand.Controllers
{
    public class ProductsController : Controller
    {
        ShahrvandDBEntities db = new ShahrvandDBEntities();
        
        public ActionResult Index(int id = 1)
        {
            /* ===== Most Visited Products ===== */
            var mostVisitedProducts = db.Prodocts.OrderByDescending(p => p.Visitors).Take(4).ToList();
            ViewBag.ModelMostVisited = mostVisitedProducts;
            /* ==== Pagination - All Products==== */
            int take = 8;
            int skip = (id - 1) * take;

            int count = db.Prodocts.Count();
            ViewBag.PageID = id;
            ViewBag.PageCount = (int)Math.Ceiling(count / (double)take);

            var productList = db.Prodocts.OrderByDescending(p => p.ID).Skip(skip).Take(take).ToList();

            return View(productList);
        }
        public ActionResult Details(int id)
        {
            var product = db.Prodocts.Find(id);
            if (product == null)
                return HttpNotFound();
            // Visitor
            product.Visitors = (product.Visitors ?? 0) + 1;
            db.SaveChanges();
            // Favorite check
            ViewBag.IsFavorite = "no";

            if (User.Identity.IsAuthenticated)
            {
                var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
                if (user != null)
                {
                    bool isFav = db.Favorites.Any(f =>
                        f.ProductID == id && f.UserID == user.UserID);

                    if (isFav)
                        ViewBag.IsFavorite = "yes";
                }
            }

            return View(product);
        }
        
        //submit comment
        [HttpPost]
        public ActionResult Details(int id, Comment cmt)
        {
            if (string.IsNullOrWhiteSpace(cmt.Name))
            {
                cmt.Name = "ناشناس";
            }

            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(400);
            }
            
            cmt.ProdoctID = id;

            db.Comments.Add(cmt);
            db.SaveChanges();

            return PartialView("PartialComment", cmt);
        }
        
        public ActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Create(Prodoct productitem , HttpPostedFileBase ImageFile)
        {
            try
            {
               if (ModelState.IsValid == true)
               { 
                    if (ImageFile!=null && ImageFile.ContentLength>0)
                    {
                        var filename = ImageFile.FileName;
                        var FileLocation = Path.Combine(Server.MapPath("~/Content/images"), filename);
                        ImageFile.SaveAs(FileLocation);

                        productitem.ImageURL = "/Content/images/" + filename;
                    }
                 db.Prodocts.Add(productitem);
                 db.SaveChanges();

                    return RedirectToAction("Index");
                }
                else
               {
                   return View();
                }
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Edit(int id)
        {
            Prodoct prodoct = db.Prodocts.Find(id);
            if(prodoct==null)
            {
                return HttpNotFound();
            }
            return View(prodoct);
        }
        
        [HttpPost]
        public ActionResult Edit(int id, Prodoct editedItem, HttpPostedFileBase ImageFile)
        {
            if (!ModelState.IsValid)
                return View(editedItem);

            var oldItem = db.Prodocts.Find(id);
            if (oldItem == null)
                return HttpNotFound();

            /* ===== حفظ مقادیر سیستمی ===== */
            editedItem.Visitors = oldItem.Visitors;
            editedItem.LikeCount = oldItem.LikeCount;

            /* ===== مدیریت عکس ===== */
            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                var filename = ImageFile.FileName;
                var fileLocation = Path.Combine(Server.MapPath("~/Content/images"), filename);
                ImageFile.SaveAs(fileLocation);

                editedItem.ImageURL = "/Content/images/" + filename;
            }
            else
            {
                editedItem.ImageURL = oldItem.ImageURL;
            }

            /* ===== آپدیت امن ===== */
            db.Entry(oldItem).CurrentValues.SetValues(editedItem);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var product = db.Prodocts.Include(p => p.Category) .FirstOrDefault(p => p.ID == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FormCollection collection)
        {
            var product = db.Prodocts.Find(id);

            if (product == null)
                return HttpNotFound();

            try
            {
                /* ===== حذف کامنت‌های وابسته ===== */
                var comments = db.Comments.Where(c => c.ProdoctID == id).ToList();
                db.Comments.RemoveRange(comments);

                /* ===== حذف خود محصول ===== */
                db.Prodocts.Remove(product);

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                // اگه حذف به هر دلیلی fail شد، دوباره همون مدل رو بفرست به ویو
                return View(product);
            }
        }
        
        //like botton
        [HttpPost]
        public ActionResult Like(int id)
        {
            var product = db.Prodocts.Find(id);
            if (product == null)
                return HttpNotFound();

            product.LikeCount += 1;
            db.SaveChanges();

            return Json(new { likes = product.LikeCount });
        }


        // صفحه سرچ
        [HttpGet]
        public ActionResult Search(string q)
        {
            ViewBag.Q = q;

            var products = db.Prodocts.Where(p => string.IsNullOrEmpty(q) || p.Name.Contains(q)).ToList();

            return View(products);
        }

        // POST: Ajax Search
        [HttpPost]
        public ActionResult SearchAjax(string q, string producer)
        {
            var products = db.Prodocts.Where(p =>
                (string.IsNullOrEmpty(q) || p.Name.Contains(q)) &&
                (string.IsNullOrEmpty(producer) || p.Producer.Contains(producer))).ToList();

            return PartialView("PartialResult", products);
        }
        public ActionResult AddToFavorite(int id)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");
            var product = db.Prodocts.Find(id);
            if (product == null)
                return HttpNotFound();
            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null)
                return RedirectToAction("Login", "User");
            var fav = db.Favorites.FirstOrDefault(f => f.ProductID == id && f.UserID == user.UserID);
            if (fav != null)
            {
                db.Favorites.Remove(fav);
            }
            else
            {
                db.Favorites.Add(new Favorite
                {
                    ProductID = id,
                    UserID = user.UserID
                });
            }
            db.SaveChanges();
            return RedirectToAction("Details", "Products", new { id });
        }
        
        //user favorite list
        public ActionResult FavoriteList()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null)
                return RedirectToAction("Login", "User");

            int UID = Convert.ToInt32(user.UserID);

            var favoriteProducts = db.Favorites.Where(f => f.UserID == UID).Select(f => f.Prodoct).ToList();

            return View(favoriteProducts);
        }

        public ActionResult DeleteFromFavoriteList(int id)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "User");

            var user = db.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null)
                return RedirectToAction("Login", "User");

            var fav = db.Favorites.FirstOrDefault(f => f.UserID == user.UserID && f.ProductID == id);

            if (fav != null)
            {
                db.Favorites.Remove(fav);
                db.SaveChanges();
            }

            return RedirectToAction("FavoriteList");
        }
        public ActionResult GroupManagement()
        {
            var products = db.Prodocts.Select(p => new ProductCategoryViewModel
                {
                    ProductID = p.ID, ProductName = p.Name, ImageURL = p.ImageURL, CategoryID = p.CategoryID, CategoryName = p.Category.Name
                }).ToList();

            ViewBag.Categories =db.Categories.ToList();

            return View(products);
        }

        [HttpPost]
        public JsonResult ChangeCategory(int productId,int categoryId)
        {
            var product = db.Prodocts.FirstOrDefault(x => x.ID == productId);

            if (product == null)
            {
                return Json(new{ success = false });
            }

            product.CategoryID = categoryId;

            db.SaveChanges();

            return Json(new{success = true});
        }

    }

}
