using SSS.Common;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Controllers
{
    public class ManageShiftProofController : Controller
    {
        int Guards_ID = 0;

        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        private AttendanceMasterDetailRepository _GuardsRepo = new AttendanceMasterDetailRepository();
        AttendanceMasterDetailRepository _attendanceCconnection = new AttendanceMasterDetailRepository();
        MyRepository _connection = new MyRepository();
        // GET: ShiftProof
        public ActionResult Index()
        {
            int organizationId = CookieHandler.OrganizationId;
            int branchId = CookieHandler.BranchId;
            int userProfileTypeId = CookieHandler.LoginUserTypeID;
            long Guards_ID = CookieHandler.Guards_ID;

            var list = _connection.GetShiftProofList();

            if (userProfileTypeId == (int)EnumUserTypes.SuperAdmin)
            {
                list = list.Where(x => x.BranchID == branchId && x.OrganizationID == organizationId).ToList();
            }
            else
            {
                list = list.Where(a => a.GuardID == Guards_ID).ToList();
            }

            return View(list);


        }

        public ActionResult create(int id = 0)
        {
            ShiftProof model = new ShiftProof();
            long Guards_ID = CookieHandler.Guards_ID;
           
            BindDropDown();
            if (id == 0)
            {
                var list = _connection.GetShiftProofList().Where(a => a.ShiftProofID == id).FirstOrDefault();
                return View(list);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult create(ShiftProof shiftProof, HttpPostedFileBase Image)
        {
            
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            shiftProof.BranchID = BranchID;
            shiftProof.OrganizationID = OrganizationID;
            long LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int Guards_ID = Convert.ToInt32(CookieHandler.Guards_ID);
            



            int clientLocationShiftTypeID = 0;
            int clientID = 0;
            if (Guards_ID > 0)
            {
                if (shiftProof.DisplayId != null)
                {
                    string[] l2 = shiftProof.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    shiftProof.ClientID = clientID;
                    shiftProof.GuardID = Guards_ID;
                    shiftProof.ShiftID = clientLocationShiftTypeID;
                }
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                var clientIdforsplit = guardShiftLocationLookup.FirstOrDefault();
                if (clientIdforsplit != null)
                {
                    string[] l2 = clientIdforsplit.DisplayId.Split('-');
                    clientID = Convert.ToInt32(l2[0].ToString());
                    clientLocationShiftTypeID = Convert.ToInt32(l2[1].ToString());
                    shiftProof.ClientID = clientID;
                    shiftProof.GuardID = Guards_ID;
                    shiftProof.ShiftID = clientLocationShiftTypeID;
                }
            }

            if (Image != null)
            {
                shiftProof.PictureURL = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                shiftProof.PictureURL = Convert.ToString(TempData["imageTemp"]);
            }
            if (shiftProof.ShiftProofID > 0)
            {
                _connection.UpdateShiftProof(shiftProof);

            }
            else
            {
                shiftProof.GuardID = Guards_ID;
                shiftProof.ClientID = clientID;
                shiftProof.ShiftID = clientLocationShiftTypeID;

                _connection.InsertShiftProof(shiftProof);
            }
            return RedirectToAction("Index");

        }

        private void BindDropDown()
        {

            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;

            var list = _connection.GetGuardScheduleDetailGuardLeave(Guards_ID);

            List<SelectListItem> ClientList = new SelectList(list.ToList(), "ClientId", "Client").ToList();
            ViewBag.ClientList = ClientList;

            if (Guards_ID > 0)
            {
                var guardShiftLocationLookup = _connection.GetGuardShiftLocationLookup(Guards_ID, BranchID);
                ViewBag.GuardShiftLocationLookupList = new SelectList(guardShiftLocationLookup, "DisplayId", "DispalyTitle");
            }
            else
            {
                var guardShiftLocationLookup = _connection.GetSP_ScheduleDropdown(BranchID, OrganizationID);
                ViewBag.GuardShiftLocationLookupList = new SelectList(guardShiftLocationLookup, "DisplayId", "DispalyTitle");
            }
        }
        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
            }
            return result;
        }

    }
}