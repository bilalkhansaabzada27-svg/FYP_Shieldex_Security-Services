using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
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
    public class ManageUserRightsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDB = new SSS_DBEntities();
        // GET: ManageUserRights
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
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
            var rights = _uow.UserRightsListRepository.GetFromProc("UserRightsList " + OrganizationID + "," + BranchID);
            return View(rights);
        }
        public ActionResult Crud(int id = 0)
        {
            UserRightsViewModel dto = new UserRightsViewModel();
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
            
            if (id>0)
            {
                dto.menu = _uow.ManyMenuEditUserIDRepository.GetFromProc("ManyMenuEditUserID " +id+","+ OrganizationID + "," + BranchID);
                dto.UserProfile_ID = id;
                BindDropDown(id);
            }
            else
            {
                dto.SubMenu = _uow.SubMenuRepository.Get();
                BindDropDown(0);
            }

            return View(dto);
        }
        [HttpPost]
        public string Crud(UserRightsViewModel dto, string[] selectedGroups)
        {
            var x = dto.chkbox.Split(',').Reverse().ToList<string>();
            selectedGroups = x.ToArray();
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
            string result = string.Empty;
            try
            {
                var exist = _uow.ManyMenuRepository.Get().Where(a => a.UserProfile_ID == dto.UserProfile_ID);
                if (exist != null)
                {
                    storeDB.ManyMenuDeleteProfileID(dto.UserProfile_ID, OrganizationID, BranchID);
                }
                foreach (var item in selectedGroups)
                {
                    if (!String.IsNullOrEmpty(item))
                    {
                        ManyMenu model = new ManyMenu();
                        model.Organization_ID = OrganizationID;
                        model.Branch_ID = BranchID;
                        model.UserProfile_ID = dto.UserProfile_ID;
                        model.SubMenu_ID = Convert.ToInt32(item);
                        _uow.ManyMenuRepository.Insert(model);
                        _uow.Save();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        private void BindDropDown(int id=0)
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
            var employee = _uow.UserProfileEmployeeDropDownMenuRepository.GetFromProc("UserProfileEmployeeDropDownMenu " + OrganizationID + "," + BranchID+","+id);
            List<SelectListItem> employeeList = new SelectList(employee, "UsersProfile_ID", "UserName").ToList();
            ViewBag.Employees = employeeList;
        }
    }
}