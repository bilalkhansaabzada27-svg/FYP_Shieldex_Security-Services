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
    public class ManageSubscribersController : Controller
    {
        // GET: ManageSubscribers
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetSubscribersList().OrderByDescending(a=>a.SubscriberId).ToList();
            return View(list);
        }

        public ActionResult Create(int id = 0)
        {
            if (id > 0)
            {
                var obj = _connection.GetSubscribersList().Where(a => a.SubscriberId == id).FirstOrDefault();
                
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Subscribers subscriber)
        {

            subscriber.CreateDate = DateTime.Now;
            if (subscriber.SubscriberId > 0)
            {
                _connection.UpdateSubscriber(subscriber);
            }
            else
            {
                _connection.InsertSubscriber(subscriber);
            }

            return RedirectToAction("Thanks", "StaticPages");
        }

    }
}