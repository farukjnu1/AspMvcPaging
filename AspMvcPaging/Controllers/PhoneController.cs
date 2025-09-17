using AspMvcPaging.Db;
using AspMvcPaging.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AspMvcPaging.Controllers
{
    public class PhoneController : Controller
    {
        // GET: Phone
        public ActionResult Index(int? page, string searchname, string sortColumn, string sort = "ASC", int pageSize = 0, bool isSort = false)
        {
            var contactVm = new ContactVM();
            var model = contactVm.GetWithPage(page, pageSize, sort, isSort, sortColumn, searchname);
            return View(model);
        }

        public ActionResult Create()
        {
            return View(new Contact());
        }

        [HttpPost]
        public ActionResult Create(Contact model)
        {
            try
            {
                var _ctx = new TestDBEntities();
                _ctx.Contacts.Add(model);
                _ctx.SaveChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        public ActionResult Edit(int id)
        {
            var _ctx = new TestDBEntities();
            var model = _ctx.Contacts.Where(w => w.Id == id).FirstOrDefault();
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(Contact model)
        {
            try
            {
                var _ctx = new TestDBEntities();
                var objContact = _ctx.Contacts.Where(w => w.Id == model.Id).FirstOrDefault();
                objContact.Name = model.Name;
                objContact.Phone = model.Phone;
                _ctx.SaveChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View(model);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var _ctx = new TestDBEntities();
                var objContact = _ctx.Contacts.Where(w => w.Id == id).FirstOrDefault();
                _ctx.Contacts.Remove(objContact);
                _ctx.SaveChanges();
                return RedirectToAction("Index");
            }
            catch
            {
                return View(id);
            }
        }

    }
}