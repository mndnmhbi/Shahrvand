using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shahrvand.Models;
using System.Web.Security;
using Shahrvand.Models.ViewModels;
using System.IO;

namespace Shahrvand.Controllers
{
    
    public class UserController : Controller
    {

        ShahrvandDBEntities db = new ShahrvandDBEntities();
        
        public ActionResult Index()
        {
            ViewBag.WelcomeUser = TempData["WelcomeUser"];
            return View();
        }
        
        public ActionResult Details(int id)
        {
            return View();
        }
        
        public ActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        
        public ActionResult Edit(int id)
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Register(User registerUser)
        {

            if (ModelState.IsValid)
            {
                if (db.Users.Any(a => a.UserName == registerUser.UserName) == true)
                {
                    ModelState.AddModelError("", "این نام کاربری قبلا ثبت شده است");
                    return View();
                }
                else
                {
                    registerUser.RoleID = 2;
                    registerUser.RegisterDate = DateTime.Now;
                    db.Users.Add(registerUser);
                    db.SaveChanges();
                    return RedirectToAction("Login");
                }
                
            }
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult Login(string UserName, string Password)
        {
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("", "لطفاً نام کاربری و رمز عبور را وارد کنید");
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.UserName == UserName && u.Password == Password);

            if (user != null)
            {
                FormsAuthentication.SetAuthCookie(user.UserName, false);

                TempData["WelcomeUser"] = user.UserName;

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است");
            return View();
        }
        
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
        
        [Authorize(Roles = "Admin")]
        public ActionResult UserManagement()
        {
            var users = db.Users.OrderBy(u => u.UserName).ToList();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public ActionResult ToggleRole(int id)
        {
            var user = db.Users.Find(id);

            if (user == null)
                return HttpNotFound();

            // سوییچ رول
            user.RoleID = (user.RoleID == 1) ? 2 : 1;

            db.SaveChanges();

            return RedirectToAction("UserManagement");
        }
        
        [Authorize(Roles = "Admin")]
        public ActionResult UserDelete(int id)
        {
            var user = db.Users.Find(id);

            if (user == null)
                return HttpNotFound();

            return View(user);
        }
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserDelete(int id , FormCollection collection)
        {
            var user = db.Users.Find(id);

            if (user == null)
                return HttpNotFound();

            db.Users.Remove(user);
            db.SaveChanges();

            return RedirectToAction("UserManagement");
        }

        [Authorize]
        public ActionResult Profile()
        {
            string username = User.Identity.Name;

            var user = db.Users
                .FirstOrDefault(x => x.UserName == username);

            if (user == null)
                return HttpNotFound();

            var model = new UserProfileViewModel()
            {
                UserID = user.UserID,  Fullname = user.Fullname, UserName = user.UserName, Email = user.Email, Phone = user.Phone, Profileimg = user.Profileimg, RegisterDate = user.RegisterDate,
                RoleName = user.Role != null ? user.Role.RoleName : "بدون نقش",
                OrderCount = db.Orders.Count(x => x.UserID == user.UserID),
                FavoriteCount = db.Favorites.Count(x => x.UserID == user.UserID)
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        public ActionResult Profile( UserProfileViewModel model, HttpPostedFileBase ProfileFile)
        {
            string username = User.Identity.Name;

            var user = db.Users .FirstOrDefault(x => x.UserName == username);

            if (user == null)
                return HttpNotFound();

            user.Fullname = model.Fullname;

            if (ProfileFile != null &&
                ProfileFile.ContentLength > 0)
            {
                string fileName =  Guid.NewGuid().ToString() + Path.GetExtension(ProfileFile.FileName);

                string path = Server.MapPath("~/Content/ProfileImages/" + fileName);

                ProfileFile.SaveAs(path);

                user.Profileimg = "/Content/ProfileImages/" + fileName;
            }

            db.SaveChanges();

            return RedirectToAction("Profile");
        }
    }
}
