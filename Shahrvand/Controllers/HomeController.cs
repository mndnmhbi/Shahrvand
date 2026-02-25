using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Shahrvand.Models;

namespace Shahrvand.Controllers
{
    public class HomeController : Controller
    {
        ShahrvandDBEntities db = new ShahrvandDBEntities();
        // GET: Index
        public ActionResult Index()
        {
            var products = db.Prodocts.ToList();
            return View(products);
        }
        [HttpGet]
        public ActionResult contact_us()
        {
            return View();
        }
        [HttpPost]
        public ActionResult contact_us(Contact x)
        {
            if (ModelState.IsValid==true)
                return View("Sabt", x);
            else
                return View();

        }
    }
}