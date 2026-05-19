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
using SSS.Repo;
using System.Diagnostics.Contracts;
using SSS.Repo.AdminDTO;
using System.IdentityModel.Metadata;
using System.Globalization;

namespace SSS.WebUI.Controllers
{
    [SessionExpireAttribute]
    public class ManageClientContractController : Controller
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        MyRepository _connection = new MyRepository();

        // GET: ManageClientContract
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
            var contract = _uow.ClientsContractListRepository.GetFromProc("ClientsContractList " + OrganizationID + "," + BranchID);
            return View(contract);
        }

        #region ggnifo

        public ActionResult BindGuardInfo()
        {
            ////ClientsContractDetail dto =new ClientsContractDetail();
            ////dto.HourlyRate = RatePerHour;
            ////dto.NumberofGuards = NumberOfPerson;
            ////dto.Gender = Gender;
            ////dto.GuardTypeId = GuardsType_ID;
            ////dto.ShiftTypeId = ShiftType_ID;
            //if (dto.HourlyRate>0)
            //{
            //  //  dto.HourlyRate=
            //   AddGuardInfo(dto);
            //} 
            List<ClientsContractDetail> eduDTO = new List<ClientsContractDetail>();
            if (Session["GInfo"] != null)
            {
                eduDTO = Session["GInfo"] as List<ClientsContractDetail>;
            }
            if (eduDTO.Any())
            {
                int cid = 0;
                foreach (var item in eduDTO)
                {
                    item.ID = cid++;
                }
            }
            eduDTO = eduDTO.OrderByDescending(w => w.ID).ToList();
            return View(eduDTO);
        }

        private void PushGuardInfotoDB(long Clients_Contract_ID)
        {
            using (MyRepository r = new MyRepository())
            {
                r.DeleteContractDEtails(Clients_Contract_ID);
               
            }

            List<ClientsContractDetail> eduDTO = new List<ClientsContractDetail>();
            if (Session["GInfo"] != null)
            {
                eduDTO = Session["GInfo"] as List<ClientsContractDetail>;
            }

            if (eduDTO.Any())
            {
                foreach (var item in eduDTO)
                {
                    using (MyRepository r=new MyRepository())
                    {
                        item.ContractId =(int) Clients_Contract_ID;
                        r.AddContractDetails(item);
                    }
                }
            }

        }
        public void AddGuardInfo(decimal RatePerHour, int NumberOfPerson, string Gender, string GuardsType_ID, string ShiftType_ID, decimal WHTAmount)
        {
            ClientsContractDetail dto = new ClientsContractDetail();
            dto.HourlyRate = RatePerHour;
            dto.NumberofGuards = NumberOfPerson;
            dto.Gender = Gender;
            dto.GuardTypeId = GuardsType_ID;
            dto.ShiftTypeId = ShiftType_ID;
            dto.WHTAmount = WHTAmount;
            List<ClientsContractDetail> eduDTO = new List<ClientsContractDetail>();

            if (Session["GInfo"] != null)
            {
                eduDTO = Session["GInfo"] as List<ClientsContractDetail>;
            }
            //  ClientsContractDetail doc = new ClientsContractDetail();
            dto.ID = eduDTO.Count() + 1;
          //  doc.Degree = title;
          //  doc.CompletionYear = year;
          //  doc.Institute = institute;
            eduDTO.Add(dto);
            Session["GInfo"] = eduDTO;
        }
        public void RemoveGuardInfo(int ID)
        {
            List<ClientsContractDetail> docList = new List<ClientsContractDetail>();

            if (Session["GInfo"] != null)
            {
                docList = Session["GInfo"] as List<ClientsContractDetail>;
            }
            docList.Remove(docList.Single(a => a.ID == ID));

            Session["GInfo"] = docList;
          //  return RedirectToAction("BindGuardInfo");
        }

        public void GetGuardInfoFromDB(long ContractId)
        {
            List<ClientsContractDetail> docList = new List<ClientsContractDetail>();

            using (MyRepository r=new MyRepository())
            {
                docList = r.GetAllContactsDetails(ContractId).ToList();
            }
            if (docList.Any())
            {
                int cid = 0;
                foreach (var item in docList)
                {
                    item.ID = cid++;    
                }
            }

            Session["GInfo"] = docList;
            //  return RedirectToAction("BindGuardInfo");
        }

        #endregion
        public ActionResult Crud(int id = 0)
        {
            // ClientContractDTO dto = new ClientContractDTO();
            Repo.Model.ClientsContractDTO dto = new Repo.Model.ClientsContractDTO();
            Session.Remove("GInfo");
            dto.WithHoldTax = 0;
            dto.ArmyFemaleGuardRateDay = 0;
            dto.ArmyFemaleGuardRateNight = 0;
            dto.ArmyMaleGuardRateDay = 0;
            dto.ArmyMaleGuardRateNight = 0;
            dto.CivilFemaleGuardRateDay = 0;
            dto.CivilFemaleGuardRateNight = 0;
            dto.CivilMaleGuardRateDay = 0;
            dto.CivilMaleGuardRateNight = 0;
            dto.SupervisorFemaleGuardRateDay = 0;
            dto.SupervisorFemaleGuardRateNight = 0;
            dto.SupervisorMaleGuardRateDay = 0;
            dto.SupervisorMaleGuardRateNight = 0;
            dto.NoOfArmyFemaleGuardDay = 0;
            dto.NoOfArmyFemaleGuardNight = 0;
            dto.NoOfArmyMaleGuardDay = 0;
            dto.NoOfArmyMaleGuardNight = 0;
            dto.NoOfCivilFemaleGuardDay = 0;
            dto.NoOfCivilFemaleGuardNight = 0;
            dto.NoOfCivilMaleGuardDay = 0;
            dto.NoOfCivilMaleGuardNight = 0;
            dto.NoOfSupervisorFemaleGuardDay = 0;
            dto.NoOfSupervisorFemaleGuardNight = 0;
            dto.NoOfSupervisorMaleGuardDay = 0;
            dto.NoOfSupervisorMaleGuardNight = 0;
            dto.NumberOfGuardsInDay = 0;
            dto.NumberOfGuardsInNight = 0;
            dto.FederalTax = 0;
            dto.StateTax = 0;
            dto.CityTax = 0;
            dto.WHTAmount = 0;
            dto.StartingDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.EndingDate = BusinessManager.DateTimeNow().AddDays(30).ToString(BusinessManager.GenralDateForamt());

            if (id > 0)
            {
                

                    GetGuardInfoFromDB(id);
                //  var model = _uow.ClientsContractRepository.GetByID(id);
                var model = _connection.GetClientsContractById(id);
                dto.ArmyFemaleGuardRateDay = model.ArmyFemaleGuardRateDay;
                dto.ArmyFemaleGuardRateNight = model.ArmyFemaleGuardRateNight;
                dto.ArmyMaleGuardRateDay = model.ArmyMaleGuardRateDay;
                dto.ArmyMaleGuardRateNight = model.ArmyMaleGuardRateNight;
                dto.CivilFemaleGuardRateDay = model.CivilFemaleGuardRateDay;
                dto.CivilFemaleGuardRateNight = model.CivilFemaleGuardRateNight;
                dto.CivilMaleGuardRateDay = model.CivilMaleGuardRateDay;
                dto.CivilMaleGuardRateNight = model.CivilMaleGuardRateNight;
                dto.SupervisorFemaleGuardRateDay = model.SupervisorFemaleGuardRateDay;
                dto.SupervisorFemaleGuardRateNight = model.SupervisorFemaleGuardRateNight;
                dto.SupervisorMaleGuardRateDay = model.SupervisorMaleGuardRateDay;
                dto.SupervisorMaleGuardRateNight = model.SupervisorMaleGuardRateNight;
                dto.NoOfArmyFemaleGuardDay = model.NoOfArmyFemaleGuardDay;
                dto.NoOfArmyFemaleGuardNight = model.NoOfArmyFemaleGuardNight;
                dto.NoOfArmyMaleGuardDay = model.NoOfArmyMaleGuardDay;
                dto.NoOfArmyMaleGuardNight = model.NoOfArmyMaleGuardNight;
                dto.NoOfCivilFemaleGuardDay = model.NoOfCivilFemaleGuardDay;
                dto.NoOfCivilFemaleGuardNight = model.NoOfCivilFemaleGuardNight;
                dto.NoOfCivilMaleGuardDay = model.NoOfCivilMaleGuardDay;
                dto.NoOfCivilMaleGuardNight = model.NoOfCivilMaleGuardNight;
                dto.NoOfSupervisorFemaleGuardDay = model.NoOfSupervisorFemaleGuardDay;
                dto.NoOfSupervisorFemaleGuardNight = model.NoOfSupervisorFemaleGuardNight;
                dto.NoOfSupervisorMaleGuardDay = model.NoOfSupervisorMaleGuardDay;
                dto.NoOfSupervisorMaleGuardNight = model.NoOfSupervisorMaleGuardNight;
                dto.BranchID = model.BranchID;
                dto.Clients_Contract_ID = model.Clients_Contract_ID;
                dto.Clients_ID = model.Clients_ID;
                dto.ContractStatus_ID = model.ContractStatus_ID;
                dto.CreatedDate = model.CreatedDate;
                 dto.EndingDate =model.EndingDate.ToString(BusinessManager.GenralDateForamt());
                dto.HoursRequired = model.HoursRequired;
                dto.NumberOfGuardsInDay = model.NumberOfGuardsInDay;
                dto.NumberOfGuardsInNight = model.NumberOfGuardsInNight;
                dto.OrganizationID = model.OrganizationID;
                dto.Remarks = model.Remarks;
                 dto.StartingDate =model.StartingDate.ToString(BusinessManager.GenralDateForamt());
                dto.UploadCopy = model.UploadCopy;
                TempData["imageTemp"] = model.UploadCopy;
                dto.UsersProfile_ID = model.UsersProfile_ID;
                dto.WithHoldTax = model.WithHoldTax;
                dto.GST = model.GST;
                dto.TaxType = model.TaxType;
                dto.FederalTax = model.FederalTax;
                dto.StateTax = model.StateTax;
                dto.CityTax = model.CityTax;
            }
            BindDropDown();
            DropDown();
            return View(dto);
        }
        [HttpPost]
        public string Crud(Repo.Model.ClientsContractDTO dto)
        {
            long Clients_Contract_ID = 0;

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
            Repo.Model.ClientsContract model = new Repo.Model.ClientsContract();
            string result = string.Empty;
            dto.CreatedDate = DateTime.Now;
            
            model.ArmyFemaleGuardRateDay = dto.ArmyFemaleGuardRateDay;
            model.ArmyFemaleGuardRateNight = dto.ArmyFemaleGuardRateNight;
            model.ArmyMaleGuardRateDay = dto.ArmyMaleGuardRateDay;
            model.ArmyMaleGuardRateNight = dto.ArmyMaleGuardRateNight;
            model.CivilFemaleGuardRateDay = dto.CivilFemaleGuardRateDay;
            model.CivilFemaleGuardRateNight = dto.CivilFemaleGuardRateNight;
            model.CivilMaleGuardRateDay = dto.CivilMaleGuardRateDay;
            model.CivilMaleGuardRateNight = dto.CivilMaleGuardRateNight;
            model.SupervisorFemaleGuardRateDay = dto.SupervisorFemaleGuardRateDay;
            model.SupervisorFemaleGuardRateNight = dto.SupervisorFemaleGuardRateNight;
            model.SupervisorMaleGuardRateDay = dto.SupervisorMaleGuardRateDay;
            model.SupervisorMaleGuardRateNight = dto.SupervisorMaleGuardRateNight;
            model.NoOfArmyFemaleGuardDay = dto.NoOfArmyFemaleGuardDay;
            model.NoOfArmyFemaleGuardNight = dto.NoOfArmyFemaleGuardNight;
            model.NoOfArmyMaleGuardDay = dto.NoOfArmyMaleGuardDay;
            model.NoOfArmyMaleGuardNight = dto.NoOfArmyMaleGuardNight;
            model.NoOfCivilFemaleGuardDay = dto.NoOfCivilFemaleGuardDay;
            model.NoOfCivilFemaleGuardNight = dto.NoOfCivilFemaleGuardNight;
            model.NoOfCivilMaleGuardDay = dto.NoOfCivilMaleGuardDay;
            model.NoOfCivilMaleGuardNight = dto.NoOfCivilMaleGuardNight;
            model.NoOfSupervisorFemaleGuardDay = dto.NoOfSupervisorFemaleGuardDay;
            model.NoOfSupervisorFemaleGuardNight = dto.NoOfSupervisorFemaleGuardNight;
            model.NoOfSupervisorMaleGuardDay = dto.NoOfSupervisorMaleGuardDay;
            model.NoOfSupervisorMaleGuardNight = dto.NoOfSupervisorMaleGuardNight;
            model.BranchID = dto.BranchID;
            model.Clients_Contract_ID = dto.Clients_Contract_ID;
            model.Clients_ID = dto.Clients_ID;
            model.ContractStatus_ID = dto.ContractStatus_ID;
            model.CreatedDate = dto.CreatedDate;
            model.EndingDate =Convert.ToDateTime(ParseNullableDate(dto.EndingDate));
            model.HoursRequired = dto.HoursRequired;
            model.NumberOfGuardsInDay = dto.NumberOfGuardsInDay;
            model.NumberOfGuardsInNight = dto.NumberOfGuardsInNight;
            model.OrganizationID = dto.OrganizationID;
            model.Remarks = dto.Remarks;
            model.StartingDate =Convert.ToDateTime(ParseNullableDate(dto.StartingDate));
            model.UsersProfile_ID = dto.UsersProfile_ID;
            model.WithHoldTax = dto.WithHoldTax;
            model.GST = dto.GST;
            // model.TaxType = dto.TaxType;
            model.TaxType = "USD";
            model.FederalTax = dto.FederalTax;
            model.StateTax = dto.StateTax;
            model.CityTax = dto.CityTax;
            //model.WHTAmount = dto.WHTAmount;
            try
            {
                if (dto.Clients_Contract_ID > 0)
                {
                    Clients_Contract_ID = dto.Clients_Contract_ID;
                    if (dto.UploadCopyPosted != null)
                    {
                        model.UploadCopy = UploadImage(AppConstants.ClientContract, dto.UploadCopyPosted);
                    }
                    else
                    {
                        model.UploadCopy = Convert.ToString(TempData["imageTemp"]);
                    }
                    // _uow.ClientsContractRepository.Update(model);
                    _connection.UpdateClientsContract(model);
                }
                else
                {
                    var existance = _connection.GetAllClientsContracts().Where(a => a.Clients_ID == dto.Clients_ID).FirstOrDefault();
                        if (existance != null)
                        {
                            return "Contract Already Exist";
                        }
                    if (dto.UploadCopyPosted != null)
                    {
                        model.UploadCopy = UploadImage(AppConstants.ClientContract, dto.UploadCopyPosted);
                    }
                    else
                    {
                        model.UploadCopy = AppConstants.DefaultImage;
                    }
                    model.UsersProfile_ID = LoginUserID;
                    model.OrganizationID = OrganizationID;
                    model.BranchID = BranchID;
                    model.CreatedDate = BusinessManager.DateTimeNow();

                    //  _uow.ClientsContractRepository.Insert(model);
                    model.Clients_Contract_ID= _connection.CreateClientsContract(model);
                    
               
                }
               // _uow.Save();
                Clients_Contract_ID = model.Clients_Contract_ID;
                PushGuardInfotoDB(Clients_Contract_ID);
            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }
        private DateTime? ParseNullableDate(string dateValue)
        {
            if (string.IsNullOrWhiteSpace(dateValue))
                return null;

            if (DateTime.TryParseExact(dateValue, "MM/dd/yyyy",
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.None,
                                       out DateTime parsedDate))
            {
                return parsedDate;
            }

            return null;
        }

        //private DateTime? ParseNullableDate(object value)
        //{
        //    if (value == null)
        //        return null;

        //    if (value is DateTime dt)
        //        return dt;

        //    if (value is string str && DateTime.TryParse(str, out var parsedDate))
        //        return parsedDate.Date; // Only date part

        //    return null; // fallback if string is invalid
        //}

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
            var clients = _uow.ClientDropDownRepository.GetFromProc("ClientDropDown " + OrganizationID + "," + BranchID).ToList();


            List<SelectListItem> clientsList = new SelectList(clients, "Clients_ID", "Title").ToList();
            ViewBag.Client = clientsList;


            List<SelectListItem> ClientContractDropDows = new SelectList(clients, "Clients_ID", "Title").ToList();
            ViewBag.Client = ClientContractDropDows;

            var contract = _uow.ContractStatusRepository.Get();
            List<SelectListItem> contractList = new SelectList(contract, "ContractStatusID", "Contract_Status_Title").ToList();
            ViewBag.Contracts = contractList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
            var tax = new SelectList(_lookUpRepository.GetTaxList(), "Title", "Title").ToList();

            if (SSS.Repo.GlobalSettings.CountryId() == Convert.ToInt32(EnumCountry.Other))
            {
                tax = tax.Where(w => w.Text == "USD").ToList();
            }

            ViewBag.TaxLists = tax;

            // bind gaurds  types

            var type = _uow.GuardsTypeRepository.Get();
            List<SelectListItem> typeList = new SelectList(type, "TypeTitle", "TypeTitle").ToList();
            ViewBag.GuardType = typeList;

            SSS.Repo.MyRepository my = new Repo.MyRepository();
            var shiftType = my.getShiftTypes(OrganizationID, BranchID);
            // var shiftType = _uow.ShiftTypeRepository.Get();

            //   var shifttype2 = _myrepo.GetShiftTypeModel();
            List<SelectListItem> shiftTypeList = new SelectList(shiftType, "ShiftNameWithTiming", "ShiftNameWithTiming").ToList();
            ViewBag.ShiftTypes = shiftTypeList;

            var gender = new SelectList(_lookUpRepository.GetGender(), "Title", "Title").ToList();
            ViewBag.Genders = gender;
            //         Client Location
           
        }

        private void DropDown()
        {
            int ClientsID = 0;
            SSS.Repo.MyRepository _connection = new SSS.Repo.MyRepository();
            var clientslocationlist = _connection.GetClientShiftLocation_Dropdown(ClientsID).ToList();
            List<SelectListItem> clientslocation = clientslocationlist.Select(cl => new SelectListItem
            {
                Value = cl.Clients_ID.ToString(),
                Text = cl.ClientShift.ToString()
            }).ToList();

            ViewBag.clientslocation = clientslocation;


        }


        public ActionResult GetClientShifts(int clientId)
        {
            SSS.Repo.MyRepository _connection = new SSS.Repo.MyRepository();
            var clientslocationlist = _connection.GetClientShiftLocation_Dropdown(clientId).ToList();
            var clientslocation = clientslocationlist.Select(cl => new SelectListItem
            {
                Value = cl.Clients_ID.ToString(),
                Text = cl.ClientShift.ToString()
            }).ToList();

            return Json(clientslocation, JsonRequestBehavior.AllowGet);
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
        public ActionResult GetClientDetail(int id=0)
        {
            var model = _uow.ClientContactDetailRepository.GetFromProc("ClientContactDetail " + id).FirstOrDefault();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}