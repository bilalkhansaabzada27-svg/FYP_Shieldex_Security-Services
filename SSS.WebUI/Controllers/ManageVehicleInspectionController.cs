using SSS.Common;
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
    public class ManageVehicleInspectionController : Controller
    {
        MyRepository _connection = new MyRepository();
        // GET: ManageVehicleInspection
        public ActionResult InspectionSheet()
        {
            return View();
        }

        public ActionResult Index()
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
            // var list = _connection.GetVehicleInspectionReportlist().OrderByDescending(a => a.VehicleInspectionReportID).ToList();
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int Guards_ID = 0;
            if (CookieHandler.Guards_ID > 0 && CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
            {
                Guards_ID =CookieHandler.Guards_ID;
                var lst = _connection.GetvehicleInspectionList(OrganizationID, BranchID).Where(a => a.Guards_ID == Guards_ID).ToList();
                return View(lst);
            }
            var list = _connection.GetvehicleInspectionList(OrganizationID, BranchID).ToList();
            return View(list);
        }     

        public ActionResult Create(int id = 0)
        {
           
            BindDropDown();
            if (id > 0)
            {
                var obj = _connection.GetVehicleInspectionReportlist().FirstOrDefault(a => a.VehicleInspectionReportID == id);
                
                VehicleInspectionDTO DTO = new VehicleInspectionDTO();

                if (obj!=null)
                {
                    DTO.EmployeeName = obj.Guards_ID + "-" + obj.EmployeeName;
                    DTO.SupervisorName = obj.Supervisor_Id + "-" + obj.SupervisorName;
                    DTO.CreatedDate = DateTime.Now;
                    DTO.Date = DateTime.Now;
                    DTO.EmployeeName = obj.EmployeeName;
                    DTO.DriverName = obj.DriverName;
                    DTO.SupervisorName = obj.SupervisorName;
                    DTO.Tour = obj.Tour;
                    DTO.VehicleInspectionReportID = obj.VehicleInspectionReportID;
                    DTO.PlateNo = obj.PlateNo;
                    DTO.BeginningMileage = obj.BeginningMileage;
                    DTO.EndingMileage = obj.EndingMileage;
                    TempData["SupervisorSign"] = obj.SupervisorSignature;
                    TempData["DrivorSign"] = obj.DriverSignature;
                }

                var item = _connection.GetVehicleInspectionItemlist().FirstOrDefault(a => a.VehicleInspectionReportID == id);
                if (item != null)
                {
                   
                    DTO.Headlights = item.Headlights;
                    DTO.DirectionalSignals = item.DirectionalSignals;
                    DTO.TailLights = item.TailLights;
                    DTO.Tires = item.Tires;
                    DTO.Battery = item.Battery;
                    DTO.Windshield = item.Windshield;
                    DTO.Wipers = item.Wipers;
                    DTO.AirConditioner = item.AirConditioner;
                    DTO.Horn = item.Horn;
                    DTO.Overheating = item.Overheating;
                    DTO.Oil = item.Oil;
                    DTO.VehicleLeakage = item.VehicleLeakage;
                    DTO.FuelLevel = item.FuelLevel;
                    DTO.ExteriorCondition = item.ExteriorCondition;
                    DTO.InteriorCondition = item.InteriorCondition;
                    DTO.VehicleBodyCondition = item.VehicleBodyCondition;
                    DTO.LocationVehicle = item.LocationVehicle;
                    DTO.CurrentFuelLevel = item.CurrentFuelLevel;
                    DTO.Comments = item.Comments;
                }
               
                return View(DTO);
            }
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(VehicleInspectionDTO DTO, HttpPostedFileBase Supervisor_Image, HttpPostedFileBase Driver_Image)
        {
            BindDropDown();
            VehicleInspectionReport obj = new VehicleInspectionReport();

            //if (DTO.EmployeeName!=null)
            //{
            //    string[] ext = DTO.EmployeeName.Split('-');
            //    obj.Guards_ID = Convert.ToInt32(ext[0].ToString());
            //    obj.EmployeeName = ext[1].ToString();
            //}

            //if(DTO.SupervisorName!=null)
            //{
            //    string[] ext_SP = DTO.SupervisorName.Split('-');
            //    obj.Supervisor_Id = Convert.ToInt32(ext_SP[0].ToString());
            //    obj.SupervisorName = ext_SP[1].ToString();
            //}

            var guardDetail = _connection.GetGuardDetailbyIds(Convert.ToInt32(DTO.Guards_ID));
            if(guardDetail != null)
            {
                DTO.EmployeeName = guardDetail.GuardName;
            }

            var spdetail = _connection.GetGuardDetailbyIds(Convert.ToInt32(DTO.Supervisor_Id));
            if(spdetail != null)
            {
                DTO.SupervisorName = spdetail.GuardName;
            }

            obj.CreatedDate = DateTime.Now;
            obj.Date = DateTime.Now;
            
            obj.DriverName = DTO.DriverName;
            
            obj.Tour = DTO.Tour;
            obj.VehicleInspectionReportID = DTO.VehicleInspectionReportID;
            obj.PlateNo = DTO.PlateNo;
            obj.BeginningMileage = DTO.BeginningMileage;
            obj.EndingMileage = DTO.EndingMileage;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null)
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            obj.OrganizationID = OrganizationID;
            obj.BranchID = BranchID;
            obj.CreatedByUserProfileID = LoginUserID;
            obj.EmployeeName = DTO.EmployeeName;
            obj.SupervisorName = DTO.SupervisorName;
            obj.Guards_ID = DTO.Guards_ID;
            obj.Supervisor_Id = DTO.Supervisor_Id;
            if (Supervisor_Image != null)
            {
                obj.SupervisorSignature = UploadImage(AppConstants.GuardPhoto, Supervisor_Image);
            }
            else
            {
                obj.SupervisorSignature = Convert.ToString(TempData["SupervisorSign"]);
            }
            if (Driver_Image != null)
            {
                obj.DriverSignature = UploadImage(AppConstants.GuardPhoto, Driver_Image);
            }
            else
            {
                obj.DriverSignature = Convert.ToString(TempData["DrivorSign"]);
            }
            if (obj.VehicleInspectionReportID > 0)
            {
                _connection.UpdateVehicleInspectionReport(obj);
            }
            else
            {
               obj.VehicleInspectionReportID = _connection.InsertVehicleInspectionReport(obj);
            }


            VehicleInspectionItem item = new VehicleInspectionItem();
            item.Headlights = DTO.Headlights;
            item.DirectionalSignals = DTO.DirectionalSignals;
            item.TailLights = DTO.TailLights;
            item.Tires = DTO.Tires;
            item.Battery = DTO.Battery;
            item.Windshield = DTO.Windshield;
            item.Wipers = DTO.Wipers;
            item.AirConditioner = DTO.AirConditioner;
            item.Horn = DTO.Horn;
            item.Overheating = DTO.Overheating;
            item.Oil = DTO.Oil;
            item.VehicleLeakage = DTO.VehicleLeakage;
            item.FuelLevel = DTO.FuelLevel;
            item.ExteriorCondition = DTO.ExteriorCondition;
            item.InteriorCondition = DTO.InteriorCondition;
            item.VehicleBodyCondition = DTO.VehicleBodyCondition;
            item.LocationVehicle = DTO.LocationVehicle;
            item.CurrentFuelLevel = DTO.CurrentFuelLevel;
            item.Comments = DTO.Comments;
            item.VehicleInspectionReportID = obj.VehicleInspectionReportID;

            if (item.VehicleInspectionItemID > 0)
            {
                _connection.UpdateVehicleInspectionItem(item);
            }
            else
            {
                _connection.InsertVehicleInspectionItem(item);
            }
            SystemNotification notification = new SystemNotification();
            notification.AssignedToUserId = Convert.ToInt32(obj.Guards_ID);
            notification.CreatedByUserId = LoginUserID;
            notification.BranchID = BranchID;
            notification.OrganizationID = OrganizationID;
            notification.CreateDateTime = DateTime.Now;
            notification.NotificationType = "Report Submission Notification.";
            notification.Message = "You have received a Vehicle Inspection Report.";
            _connection.InsertSystemNotification(notification);
            return RedirectToAction("Index");
            //vehicleInspectionReport.CreatedDate = DateTime.Now;
            //vehicleInspectionReport.Date = DateTime.Now;
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int LoginUserID = 0;
            //if (Session[SessionKeyItems.OrganizationID] != null)
            //{
            //    OrganizationID = Convert.ToInt32(Session[SessionKeyItems.OrganizationID]);
            //}
            //if (Session[SessionKeyItems.BranchID] != null) 
            //{
            //    BranchID = Convert.ToInt32(Session[SessionKeyItems.BranchID]);
            //}
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //}
            //vehicleInspectionReport.OrganizationID = OrganizationID;
            //vehicleInspectionReport.BranchID = BranchID;
            //vehicleInspectionReport.CreatedByUserProfileID = LoginUserID;
            //if (vehicleInspectionReport.VehicleInspectionReportID > 0)
            //{
            //    _connection.UpdateVehicleInspectionReport(vehicleInspectionReport);
            //}
            //else
            //{
            //    _connection.InsertVehicleInspectionReport(vehicleInspectionReport);
            //}

            //return RedirectToAction("Index");
        }
        // VehicleInspectionItem

        public ActionResult VehicleInspectionItemList()
        {
            var list = _connection.GetVehicleInspectionItemlist().OrderByDescending(a => a.VehicleInspectionItemID).ToList();
            return View(list);
        }

        public ActionResult VehicleInspectionItemCreate(int id = 0)
        {

            VehicleInspectionItem obj = new VehicleInspectionItem();
            obj.VehicleInspectionReportID = id;
            //if (id > 0)
            //{
            //    var obj = _connection.GetVehicleInspectionItemlist().Where(a => a.VehicleInspectionItemID == id).FirstOrDefault();

            //    return View(obj);
            //}
            return View(obj);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult VehicleInspectionItemCreate(VehicleInspectionDTO dto)
        {
            VehicleInspectionItem obj = new VehicleInspectionItem();
            obj.Headlights = dto.Headlights;
            obj.DirectionalSignals = dto.DirectionalSignals;
            obj.TailLights = dto.TailLights;
            obj.Tires = dto.Tires;
            obj.Battery = dto.Battery;
            obj.Windshield = dto.Windshield;
            obj.Wipers = dto.Wipers;
            obj.AirConditioner = dto.AirConditioner;
            obj.Horn = dto.Horn;
            obj.Overheating = dto.Overheating;
            obj.Oil = dto.Oil;
            obj.VehicleLeakage = dto.VehicleLeakage;
            obj.FuelLevel = dto.FuelLevel;
            obj.ExteriorCondition = dto.ExteriorCondition;
            obj.InteriorCondition = dto.InteriorCondition;
            obj.VehicleBodyCondition = dto.VehicleBodyCondition;
            obj.LocationVehicle = dto.LocationVehicle;
            obj.CurrentFuelLevel = dto.CurrentFuelLevel;
            obj.Comments = dto.Comments;

            if (obj.VehicleInspectionItemID > 0)
            {
                _connection.UpdateVehicleInspectionItem(obj);
            }
            else
            {
                _connection.InsertVehicleInspectionItem(obj);
            }
            return RedirectToAction("VehicleInspectionItemList");

            //    if (vehicleInspectionItem.VehicleInspectionItemID > 0)
            //    {
            //        _connection.UpdateVehicleInspectionItem(vehicleInspectionItem);
            //    }
            //    else
            //    {
            //        _connection.InsertVehicleInspectionItem(vehicleInspectionItem);
            //    }

            //    return RedirectToAction("VehicleInspectionItemList");
            //}


        }
        public ActionResult PrintVehicleInspectionItemList(int id=0)
         
        {
            //SP_vehicleInspectionList obj = new SP_vehicleInspectionList();
            //obj.Headlights = Convert.ToBoolean(dto.Headlights);
            //obj.DirectionalSignals = Convert.ToBoolean(dto.DirectionalSignals);
            //obj.TailLights = Convert.ToBoolean(dto.TailLights);
            //obj.Tires = Convert.ToBoolean(dto.Tires);
            //obj.Battery = Convert.ToBoolean(dto.Battery);
            //obj.Windshield = Convert.ToBoolean(dto.Windshield);
            //obj.Wipers = Convert.ToBoolean(dto.Wipers);
            //obj.AirConditioner = Convert.ToBoolean(dto.AirConditioner);
            //obj.Horn = Convert.ToBoolean(dto.Horn);
            //obj.Overheating = Convert.ToBoolean(dto.Overheating);
            //obj.Oil = Convert.ToBoolean(dto.Oil);
            //obj.VehicleLeakage = Convert.ToBoolean(dto.VehicleLeakage);
            //obj.ExteriorCondition = Convert.ToBoolean(dto.ExteriorCondition);
            //obj.InteriorCondition = Convert.ToBoolean(dto.InteriorCondition);
            //obj.VehicleBodyCondition = Convert.ToString(dto.VehicleBodyCondition);
            //obj.CurrentFuelLevel = Convert.ToString(dto.CurrentFuelLevel);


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
            // var list = _connection.GetVehicleInspectionReportlist().OrderByDescending(a => a.VehicleInspectionReportID).ToList();
            var md = _connection.GetvehicleInspectionbyId(OrganizationID, BranchID, id).Where(a=>a.VehicleInspectionReportID == id).FirstOrDefault();
            return View(md);
        }


        public string UploadImage(string path, HttpPostedFileBase image)
        {
            string result = string.Empty;
            if (path != string.Empty && image != null)
            {
                var fileName = BusinessManager.GetRandomNumber(10) + DateTime.Now.ToString("yyyyMMddHHmmssfff") + image.FileName;
                image.SaveAs(HttpContext.Server.MapPath(path) + fileName);
                result = fileName;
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
            List<sp_getSupervisorsByOrgandBranch> list = new List<sp_getSupervisorsByOrgandBranch>();
            list = _connection.sp_getSupervisorsByOrgandBranch(OrganizationID, BranchID, (int)EnumguardType.FieldSupervisors).ToList();
            var supervisors = new SelectList(list, "Guards_ID", "GuradName").ToList();
            ViewBag.supervisors = supervisors;


            List<sp_getSupervisorsByOrgandBranch> Glist = new List<sp_getSupervisorsByOrgandBranch>();
            Glist = _connection.sp_getSupervisorsByOrgandBranch(OrganizationID, BranchID, (int)EnumguardType.SecurityGuards).ToList();
            var Guradlist = new SelectList(Glist, "Guards_ID", "GuradName").ToList();
            ViewBag.Guradlist = Guradlist;


        }


    }
}