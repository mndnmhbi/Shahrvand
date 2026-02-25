using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shahrvand.Models;
using System.Web.Security;

namespace Shahrvand.Controllers
{
    
    public class UserController : Controller
    {

        ShahrvandDBEntities db = new ShahrvandDBEntities();

        // GET: User
        public ActionResult Index()
        {
            ViewBag.WelcomeUser = TempData["WelcomeUser"];
            return View();
        }

        // GET: User/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: User/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: User/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: User/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: User/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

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

            var user = db.Users
                         .FirstOrDefault(u => u.UserName == UserName && u.Password == Password);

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


        //+++++++++++++++++++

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

        // GET: User/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult UserDelete(int id)
        {
            var user = db.Users.Find(id);

            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        // POST: User/Delete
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


    }
}
