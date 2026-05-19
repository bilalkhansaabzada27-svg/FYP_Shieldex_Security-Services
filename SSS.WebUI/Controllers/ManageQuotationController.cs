using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageQuotationController : Controller
    {
        // GET: ManageQuotation
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.SP_GetQuotationsLists().OrderByDescending(a => a.QuoteId).ToList();
            return View(list);
        }

        [HttpPost]
        public ActionResult DeleteQuotes(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var quoteid in id)
                {
                    _connection.DeleteQuotations(quoteid);
                }
            }

            return RedirectToAction("Index");
        }

        //public ActionResult Create(int id = 0)
        //{
        //    BindDropdown();
        //    if (id > 0)
        //    {
        //        var obj = _connection.GetQuotationsList().Where(a => a.QuoteId == id).FirstOrDefault();
        //        return View(obj);
        //    }
        //    return View();
        //}

        //[HttpPost]
        //[ValidateInput(false)]
        //public ActionResult Create(Quotations quotation)
        //{
        //    BindDropdown();
        //    if (quotation.QuoteId > 0)
        //    {
        //        _connection.UpdateQuotation(quotation);
        //    }
        //    else
        //    {
        //        _connection.InsertQuotation(quotation);
        //    }

        //    return RedirectToAction("Index");
        //}
        //public void BindDropdown()
        //{
        //    var serCat = _connection.GetServicesCategoryList().ToList();
        //    ViewBag.ServiceParentCategory = new SelectList(serCat, "Id", "Title");
        //}
    }
}