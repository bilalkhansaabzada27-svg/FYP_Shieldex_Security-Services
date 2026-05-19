using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpire]
    public class UniformVoucherController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        MyRepository _connection = new MyRepository();
        // GET: UniformVoucher
        public ActionResult Index()
        {
            BindDropDown();
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;            
            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
            {
                Guards_ID = CookieHandler.Guards_ID;
                var lst = _connection.GetStockAssignmentListWithGuardID(OrganizationID, BranchID).Where(a=>a.Guards_ID == Guards_ID).ToList();
                return View(lst);
            }

            //   var stockAssign = _uow.StockAssignmentListRepository.GetFromProc("StockAssignmentList " + OrganizationID + "," + BranchID);
            var stockAssign = _connection.GetStockAssignmentListWithGuardID(OrganizationID, BranchID).ToList();
            return View(stockAssign);
        }





        public ActionResult PrintUniformVoucher(int Guards_ID= 0)
        {
            //int OrganizationID = 0;

            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            List<StockAssignmentListWithGuardID> stockAssign = new List<StockAssignmentListWithGuardID>();
            //   stockAssign = _uow.StockAssignmentListRepository.GetFromProc("StockAssignmentListWithGuardID " + OrganizationID + "," + BranchID);
            stockAssign = _connection.GetStockAssignmentListWithGuardID(OrganizationID, BranchID).Where(a => a.Guards_ID == Guards_ID).ToList();
            if (stockAssign==null || stockAssign.Count()<=0)
            {
                // /UniformVoucher/Index
                return RedirectToAction("Index", "UniformVoucher",new { msg="No record to dispaly."});
            }
            return View(stockAssign);
        }


        private void BindDropDown()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            var guard = _uow.GuardDropDownRepository.GetFromProc("GuardDropDown " + OrganizationID + "," + BranchID);
            List<SelectListItem> guardList = new SelectList(guard, "Guards_ID", "GuardName").ToList();
            ViewBag.Guards = guardList;
        }

        [HttpGet]
        public ActionResult FilterGuards(int guardId)
        {

            //int OrganizationID = 0;

            //int BranchID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            List<StockAssignmentListWithGuardID> stockAssign = new List<StockAssignmentListWithGuardID>();
            //   stockAssign = _uow.StockAssignmentListRepository.GetFromProc("StockAssignmentListWithGuardID " + OrganizationID + "," + BranchID);
            stockAssign = _connection.GetStockAssignmentListWithGuardID(OrganizationID, BranchID).Where(a => a.Guards_ID == guardId).ToList();
             
            return View(stockAssign);
        }
    }
}
