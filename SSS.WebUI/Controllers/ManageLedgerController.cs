using SSS.Common;
using SSS.Common.DTO;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageLedgerController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        // GET: ManageLedger
        public ActionResult Crud()
        {
            LedgerDTO dto = new LedgerDTO();
            dto.FromDate = BusinessManager.DateTimeNow().AddMonths(-1).ToString(BusinessManager.GenralDateForamt());
            dto.ToDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            BindDropDowns();
            return View(dto);
        }
        [HttpPost]
        public ActionResult Load(LedgerDTO dto)
        {
            int OrganizationID = 0;
            int BranchID = 0;
            if (Session[SessionKeyItems.OrganizationID] != null)
            {
                OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            }
            if (Session[SessionKeyItems.BranchID] != null)
            {
                BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            }
            if (dto.ChildAccount == null)
            {
                dto.ChildAccount = 0;
            }
            var list = _uow.LedgerListRepository.GetFromProc("LedgerList " +OrganizationID + "," + BranchID + ",'" + Convert.ToDateTime(dto.FromDate)+ "','" + Convert.ToDateTime(dto.ToDate) + "',"+dto.ParentAccount+","+dto.ChildAccount).ToList();
            if(dto.ChildAccount != null)
            {
                list = list.Where(a => a.AccountID == dto.ChildAccount).ToList();
            }
            return View(list);
        }
        public ActionResult GetChildAccount(int id = 0)
        {
            int OrganizationID = 0;
            int BranchID = 0;
            if (Session[SessionKeyItems.OrganizationID] != null)
            {
                OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            }
            if (Session[SessionKeyItems.BranchID] != null)
            {
                BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            }
            var child = _uow.ChartofAccountDropDownRepository.GetFromProc("ChartofAccountDropDown " +4 + ","+BranchID+","+OrganizationID+","+id).ToList();
            
            return Json(child, JsonRequestBehavior.AllowGet);
        }
        private void BindDropDowns()
        {
            int OrganizationID = 0;
            int BranchID = 0;
            if (Session[SessionKeyItems.OrganizationID] != null)
            {
                OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            }
            if (Session[SessionKeyItems.BranchID] != null)
            {
                BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            }
            var parent = _uow.ChartofAccountDropDownRepository.GetFromProc("ChartofAccountDropDown " + 3 + "," + BranchID + "," + OrganizationID + "," + 0).ToList();
            List<SelectListItem> parentAccountsList = new SelectList(parent, "AccountID", "Account_Name").ToList();
            ViewBag.ParentAccounts = parentAccountsList;
            var child = _uow.ChartofAccountDropDownRepository.GetFromProc("ChartofAccountDropDown " + 4 + "," + BranchID + "," + OrganizationID + "," + 0).ToList();
            List<SelectListItem> childAccountsList = new SelectList(child, "AccountID", "Account_Name").ToList();
            ViewBag.ChildAccounts = childAccountsList;
        }
    }
}