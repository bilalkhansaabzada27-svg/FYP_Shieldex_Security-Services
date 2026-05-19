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
    public class ManageVendorController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageVendor
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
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
            var vendor = _uow.VendorListRepository.GetFromProc("VendorList " + OrganizationID + "," + BranchID);
            return View(vendor);
        }
        public ActionResult Crud(int id = 0)
        {
            VendorDTO dto = new VendorDTO();
            if (id > 0)
            {
                var model = _uow.VendorRepository.GetByID(id);
                dto.Address = model.Address;
                dto.Branch_ID = model.Branch_ID;
                dto.City = model.City;
                dto.CNIC = model.CNIC;
                dto.ContactPerson = model.ContactPerson;
                dto.CreatedDate = model.CreatedDate;
                dto.CNIC = model.CNIC;
                dto.Email = model.Email;
                dto.ContactPerson = model.ContactPerson;
                dto.Organization_ID = model.Organization_ID;
                dto.Phone = model.Phone;
                dto.Mobile = model.Mobile;
                dto.VendorCode = model.VendorCode;
                dto.VendorName = model.VendorName;
                dto.Vendor_ID = model.Vendor_ID;
                dto.CreatedBy = model.CreatedBy;
                dto.IsActive = model.IsActive;
                dto.AccountID = model.AccountID;
            }
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(VendorDTO dto)
        {
            string result = string.Empty;
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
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
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            Vendor model = new Vendor();
            model.Address = dto.Address;
            model.Branch_ID = dto.Branch_ID;
            model.City = dto.City;
            model.CNIC = dto.CNIC;
            model.ContactPerson = dto.ContactPerson;
            model.CreatedDate = dto.CreatedDate;
            model.CNIC = dto.CNIC;
            model.Email = dto.Email;
            model.ContactPerson = dto.ContactPerson;
            model.Organization_ID = dto.Organization_ID;
            model.Phone = dto.Phone;
            model.Mobile = dto.Mobile;
            model.VendorCode = dto.VendorCode;
            model.VendorName = dto.VendorName;
            model.Vendor_ID = dto.Vendor_ID;
            model.CreatedBy = dto.CreatedBy;
            model.IsActive = dto.IsActive;
            model.AccountID = dto.AccountID;
            try
            {
                if (model.Vendor_ID > 0)
                {
                    _uow.VendorRepository.Update(model);
                    _uow.Save();
                }
                else
                {
                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    var prefix = "VN-" + branch.ProfileCode;
                    model.VendorCode = storeDb.VendorGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    //Account Creation
                    var headAccount = _uow.ChartofAccountRepository.GetByID(dto.HeadAccountID);
                    if (headAccount != null)
                    {
                        ChartofAccount chartAcc = new ChartofAccount();
                        string getLatestAccountCode = storeDb.ChartofAccountGenerateCode(headAccount.Account_Code).FirstOrDefault();
                        chartAcc.Account_Code = headAccount.Account_Code + "" + getLatestAccountCode;
                        chartAcc.Parent_Account_ID = headAccount.AccountID;
                        chartAcc.Account_Level = 4;
                        chartAcc.Account_Level1 = headAccount.Account_Level1;
                        chartAcc.Account_Level2 = headAccount.Account_Level2;
                        chartAcc.Account_Level3 = headAccount.Account_Level3;
                        chartAcc.Account_Level4 = headAccount.Account_Level4;
                        chartAcc.AccountGroupID = headAccount.AccountGroupID;
                        chartAcc.BranchID = BranchID;
                        chartAcc.OrganizationID = OrganizationID;
                        chartAcc.Account_Name = "("+model.VendorCode + ") " + model.VendorName;
                        chartAcc.Account_Class = headAccount.Account_Class;
                        chartAcc.EntryUserID = LoginUserID;
                        chartAcc.EntryDate = BusinessManager.DateTimeNow();
                        chartAcc.IS_Active = true;
                        _uow.ChartofAccountRepository.Insert(chartAcc);
                        _uow.Save();
                        model.AccountID = chartAcc.AccountID;
                    }
                    //End

                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsActive = true;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    _uow.VendorRepository.Insert(model);
                    _uow.Save();

                }

            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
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
            var head = _uow.ChartofAccountRepository.Get().Where(a => a.Account_Level == 2 & a.AccountGroupID == (int)HeadAccountsEnum.Vendor
                & a.BranchID == BranchID & a.OrganizationID == OrganizationID).ToList();
            List<SelectListItem> HeadAccountsList = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.HeadAccounts = HeadAccountsList;
        }
    }
}