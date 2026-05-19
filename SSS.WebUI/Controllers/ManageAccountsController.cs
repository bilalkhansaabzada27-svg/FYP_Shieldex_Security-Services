using SSS.Common;
using SSS.Common.DTO;
using SSS.WebUI.Security;
using SSS.EF;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageAccountsController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        // GET: ManageAccounts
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
            var accounts = _uow.ChartOfAccountListRepository.GetFromProc("ChartOfAccountList " + OrganizationID + "," + BranchID);
            return View(accounts);
        }
        
        public ActionResult Crud()
        {

            ChartOfAccountDTO dto = new ChartOfAccountDTO();
            dto.AccountLevel = 1;
            BindDropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(ChartOfAccountDTO dto)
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
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            try
            {
                ChartofAccount model = new ChartofAccount();
                model.Account_Class = dto.Account_Class;
                model.Account_Code = dto.Account_Code;
                model.Account_Name = dto.Account_Name;
                model.Account_Level = dto.AccountLevel;
                model.Parent_Account_ID = dto.Parent_Account_ID;
                model.PL_Note_ID = dto.PL_Note_ID;
                model.BS_Note_ID = dto.BS_Note_ID;
                model.AccountGroupID = dto.AccountGroupID;
                model.AccountID = dto.AccountID;
                model.BranchID = BranchID;
                model.OrganizationID = OrganizationID;
                model.IS_Active = true;
                model.EntryDate = BusinessManager.DateTimeNow();
                model.EntryUserID = LoginUserID;
                model.ModifyDate = BusinessManager.DateTimeNow();
                model.ModifyUserID = LoginUserID;
                _uow.ChartofAccountRepository.Insert(model);
                _uow.Save();
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        public void BindDropDown()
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
            var head = _uow.ChartofAccountHeadAccountRepository.GetFromProc("ChartofAccountHeadAccount " + OrganizationID + "," + BranchID);
            List<SelectListItem> item = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.AccountHead = item;

            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var AccountLevelitem = new SelectList(_lookUpRepository.GetClassLevel(), "Title", "Title").ToList();
            ViewBag.AccountLevelss = AccountLevelitem;

            var GetAccountLevelItem = new SelectList(_lookUpRepository.GetAccountLevel(), "Id", "Title").ToList();
            ViewBag.GetAccountLevelItems = GetAccountLevelItem;

            var AccountGroupItem = _uow.AccountGroupRepository.Get();
            List<SelectListItem> GetAccountGroupItem = new SelectList(AccountGroupItem, "AccountGroup_id", "Name").ToList();
            ViewBag.GetAccountGroupItem = GetAccountGroupItem;

            var listnoes = _uow.NoteRepository.Get();
            List<SelectListItem> notbpl = new SelectList(listnoes.Where(a => a.Note_Role == "PL"), "NoteID", "Note_title").ToList();
            ViewBag.bagnotbpl = notbpl;

            List<SelectListItem> notbs = new SelectList(listnoes.Where(a => a.Note_Role == "BS"), "NoteID", "Note_title").ToList();
            ViewBag.bagnotbs = notbs;
        }

        public JsonResult GetAccountById(int id = 0)
        {
            ChartOfAccountDTO dto = new ChartOfAccountDTO();
            ChartofAccount model = new ChartofAccount();
            model = _uow.ChartofAccountRepository.GetByID(id);

            if (model != null)
            {
                dto.Account_Class = model.Account_Class;
                dto.Account_Code = model.Account_Code;
                dto.AccountLevel = (int)model.Account_Level;
                dto.AccountGroupID = model.AccountGroupID;
                string code = storeDb.ChartofAccountGenerateCode(dto.Account_Code).FirstOrDefault();
                dto.Account_Code = dto.Account_Code + "" + code;

            }
            else
            {
                string code = storeDb.ChartofAccountGenerateCode("").FirstOrDefault();
                dto.Account_Code = code.ToString();
            }
            return Json(dto, JsonRequestBehavior.AllowGet);
        }
    }
}
