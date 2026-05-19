using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class BrowseServicesController : Controller
    {
        // GET: BrowseServices
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetServicesCategoryList().ToList();
            return View(list);
        }

        public ActionResult Detail(String id)
        {
            long catID = id.ToId(id);
            var dtl = _connection.GetServicesCategoryByID(Convert.ToInt32(catID));
            return View(dtl);
        }

        public ActionResult ServicesCategories(int id)
        {
            var list = _connection.GetServicesCategoryList().Where(a=>a.ParentId ==id).ToList();
            return View(list);
        }

   
    public ActionResult ServicesCategoriesTags()
    {


            Random Rand = new Random();

            var list = _connection.GetServicesCategoryList().Where(a=>a.ParentId != null).Take(5).ToList();                
            var shuffledList = list.OrderBy(item => Rand.Next()).ToList();
            
        return View(shuffledList);
    }
    public ActionResult Search( string Title = "")
        {
            var serviceCategoryList = _connection.GetServicesCategoryList();

            if (serviceCategoryList == null)
            {
                // Handle the case when GetServicesCategoryList() returns null
                return View(new List<ServicesCategory>());
            }

            var list = serviceCategoryList
                .Where(a => a.Title.Contains(Title, StringComparison.OrdinalIgnoreCase) || a.Description.Contains(Title, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return View(list);
        }
    }
}