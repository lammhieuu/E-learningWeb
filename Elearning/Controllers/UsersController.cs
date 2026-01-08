using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Elearning.Controllers
{
    public class UsersController : Controller
    {
        // GET: Users
        public ActionResult Index()
        {
            return View();
        }
		public ActionResult Khoahoc()
		{
			return View();
		}
		public ActionResult Profiles()
		{
			return View();
		}
			
		public ActionResult Chitietbaihoc()
		{
			return View();
		}
		public ActionResult XemBaiHoc()
		{
			return View();
		}
		public ActionResult Dethi()
		{
			return View();
		}
		public ActionResult Batdauthi()
		{
			return View();
		}
	}
}