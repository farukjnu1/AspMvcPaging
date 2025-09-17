using AspMvcPaging.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AspMvcPaging.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index(int? page, string searchname, string sortColumn, string sort = "desc", int pageSize = 0, bool isSort = false)
        {
            var itemVm = new ItemVM();
            var model = itemVm.GetWithPage(page, pageSize, sort, isSort, sortColumn, searchname);
            return View(model);
        }
        
    }
}