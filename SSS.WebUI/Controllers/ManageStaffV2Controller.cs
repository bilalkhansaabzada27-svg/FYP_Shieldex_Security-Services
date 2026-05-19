using SSS.Common;
using SSS.Common.DTO;
using SSS.EF;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
namespace SSS.WebUI.Controllers
{
    [SessionExpire]
    public class ManageStaffV2Controller : Controller
    {
        // GET: ManageStaffV2
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly SSS_DBEntities storeDb = new SSS_DBEntities();
        MyRepository __connection = new MyRepository();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Bind()
        {
            //int OrganizationID = 0;
            //int BranchID = 0;
            //int GuardTypeId = 0;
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
            int GuardTypeId = CookieHandler.GuardsTypeID;
            //var guards = _uow.GuardsListRepository.GetFromProc("GuardsList " + OrganizationID + "," + BranchID);
            //Session.Remove("GuardEducationList");
            //Session.Remove("GuardAttachmentList");
            GuardTypeId = (int)EnumguardType.Staff;
            var staff = __connection.GetStaffList(OrganizationID,BranchID,GuardTypeId);
            return View(staff);
        }
        public long CreateUerprofile(GuardDTO gd)
        {
            //   UserDTO dto = new UserDTO();


            long userProfileId = 0;

            string result = string.Empty;
            
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            UsersProfile model = new UsersProfile();
            model.Address = gd.CurrentAddress;
            model.City = gd.Tehsil;
            model.CreatedBy = LoginUserID;
            model.CreatedDate = DateTime.Now;
            model.Email = gd.Email;
            model.FatherName = gd.FatherName;
            model.IsDeleted = false;
            model.MobileNumber = gd.Phone;
            model.Note = "";
            model.Password = gd.Password;
            model.ProfileCode = "-";
            model.UserName = gd.Email;
            model.UsersProfileStatus_ID = 1;
            model.UsersProfileType_ID = 5;
            model.UsersProfile_ID = 0;
            model.Organization_ID = OrganizationID;
            model.Branch_ID = BranchID;
            model.DateOfBirth = DateTime.Now.AddDays(800);
            model.Gender = "-";
            model.Phone = gd.Phone;
            try
            {


                model.ProfilePhoto = AppConstants.DefaultImage;

                model.CreatedBy = LoginUserID;
                model.CreatedDate = BusinessManager.DateTimeNow();
                model.IsDeleted = false;
                model.UsersProfileStatus_ID = (int)EnumUserStatus.Active;
                model.UsersProfileType_ID = (int)EnumUserTypes.Employee;
                var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                var prefix = "EM-" + branch.ProfileCode;
                model.ProfileCode = storeDb.UserProfileGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                model.Organization_ID = OrganizationID;
                model.Branch_ID = BranchID;
                model.UsersProfile_ID = 9;
                _uow.UsersProfileRepository.Insert(model);
                _uow.Save();
                userProfileId = model.UsersProfile_ID;


            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return userProfileId;
        }
        public ActionResult Crud(int id = 0)
        {
            GuardDTO dto = new GuardDTO();
            dto.SecurityLicenseExpiry = DateTime.Today.AddYears(1);
            dto.DateOfBirth = DateTime.Today.AddYears(-20);
            int clientIdforDefaultPay = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ClientID"]);

            var salaryTypes = new List<SelectListItem>
            {
            new SelectListItem { Value = "Hourly", Text = "Hourly" },
            new SelectListItem { Value = "Fixed Pay", Text = "Fixed Pay" }
            };
            // Set the default value based on ClientID
            if (clientIdforDefaultPay == Convert.ToInt32(SSS.Common.EnumClientId.SGS))
            {
                dto.SalaryType = "Fixed Pay";
            }
            else if (clientIdforDefaultPay == Convert.ToInt32(SSS.Common.EnumClientId.Swift))
            {
                dto.SalaryType = "Hourly";
            }

            // Populate the SalaryTypes property
            dto.SalaryTypes = new SelectList(salaryTypes, "Value", "Text", dto.SalaryType);
            dto.JoiningDate = BusinessManager.DateTimeNow().ToString(BusinessManager.GenralDateForamt());
            dto.SecurityLicenseExpiry = DateTime.Today.AddDays(180);
            dto.DateOfBirth = DateTime.Now.AddYears(-20);
            dto.ExpiryDate = DateTime.Now.AddYears(1);

            if (id > 0)
            {
                //  var model = _uow.GuardRepository.GetByID(id);
                MyRepository r = new MyRepository();
                var model = r.GetGuardDetailbyIds(id);
                dto.SocialSecurityNumber = model.SocialSecurityNumber;
                dto.Account_ID = model.Account_ID;
                dto.Branch_ID = model.Branch_ID;
                dto.CreatedDate = model.CreatedDate;
                dto.District = model.District;
                dto.EubiRate = model.EubiRate;
                dto.FatherName = model.FatherName;
                dto.Gender = model.Gender;
                dto.GuardCode = model.GuardCode;
                dto.GuardName = model.GuardName;
                dto.GuardsStatus_ID = model.GuardsStatus_ID;
                dto.GuardsType_ID = model.GuardsType_ID;
                dto.Guards_ID = model.Guards_ID;
                dto.IdCardNumber = model.IdCardNumber;
                dto.IsDeleted = model.IsDeleted;
                dto.JoiningDate = model.JoiningDate.ToString();
                dto.LambardarVerification = model.LambardarVerification;
                dto.NameOfWitness = model.NameOfWitness;
                dto.Organization_ID = model.Organization_ID;
                dto.Pay = model.Pay;
                dto.PessiRate = model.PessiRate;
                dto.Phone = model.Phone;
                dto.Photo = model.Photo;
                TempData["imageTemp"] = model.Photo;
                TempData["Form_I9"] = model.Form_I9;
                TempData["Form_W4"] = model.Form_W4;
                TempData["SecurityGuardLicense"] = model.SecurityGuardLicense;
                TempData["GovernmentID"] = model.GovernmentID;
                TempData["SocialSecurityCard"] = model.SocialSecurityCard;
                dto.SalaryType = model.SalaryType;


                dto.PoliceStation = model.PoliceStation;
                dto.PoliceStationVerification = model.PoliceStationVerification;
                dto.PostOffice = model.PostOffice;
                dto.SupervisorName = model.SupervisorName;
                dto.SupervisorReport = model.SupervisorReport;
                dto.Tehsil = model.Tehsil;
                dto.WitnessCNIC = model.WitnessCNIC;
                dto.WitnessContactNo = model.WitnessContactNo;
                if (model.DateOfBirth != null)
                {
                    dto.DateOfBirth = model.DateOfBirth;
                }
                dto.CreatedBy = model.CreatedBy;
                dto.CurrentAddress = model.CurrentAddress;
                dto.PermanentAddress = model.PermanentAddress;
                dto.Religion = model.Religion;
                dto.IsExit = model.IsExit;
                dto.ExitDate = model.ExitDate;

                dto.SecurityLicenseExpiry = model.SecurityLicenseExpiry;
                dto.SocialSecurityNumber = model.SocialSecurityNumber;
                dto.Form_I9 = model.Form_I9;
                dto.Form_W4 = model.Form_W4;
                dto.FirstName = model.FirstName;
                dto.LastName = model.LastName;
                dto.IsSupervisor = model.IsSupervisor;
                dto.Department = model.Department;
                dto.Designation = model.Designation;

                var designations = __connection.GetDepartmentDesignationlist()
               .Where(d => d.DepartmentId == model.Department)
               .ToList();
                ViewBag.DesignationList = new SelectList(designations, "Id", "Description", model.Designation);

                //education
                List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                var listEdu = _uow.GuardsEducationRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                foreach (var item in listEdu)
                {
                    GuardEducationDTO doc = new GuardEducationDTO();
                    doc.ID = eduDTO.Count() + 1;
                    doc.Degree = item.Degree;
                    doc.CompletionYear = item.CompletionYear;
                    doc.Institute = item.Institute;
                    eduDTO.Add(doc);
                    Session["GuardEducationList"] = eduDTO;
                }
                //attachment
                List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();

                //   var listAtt = _uow.GuardsAttachmentsRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                MyRepository r2 = new MyRepository();

                var listAtt = r2.GetGuardsAttachments(model.Guards_ID);
                foreach (var item in listAtt)
                {
                    SSS.Repo.Model.GuardsAttachment doc = new SSS.Repo.Model.GuardsAttachment();

                    doc.ID = attDTO.Count() + 1;
                    doc.Attached = item.Attached;
                    doc.Comments = item.Comments;
                    doc.Title = item.Title;
                    doc.ExpiryDate = item.ExpiryDate;

                    attDTO.Add(doc);
                    Session["GuardAttachmentList"] = attDTO;
                }

            }
            BindDropDown();


            return View(dto);
        }
        [HttpPost]
        public string Crud(GuardDTO dto)
        {

            dto.GuardName = dto.FirstName + " " + dto.LastName;
            string result = string.Empty;
            dto.GuardsType_ID = (int)EnumguardType.Staff;
            dto.CreatedDate = DateTime.Today;
            dto.ExpiryDate = DateTime.Today;
            dto.SecurityLicenseExpiry = DateTime.Today;
            dto.IdCardNumber = "";
            dto.FatherName = "";
           
            int OrganizationID = CookieHandler.OrganizationId;
            int BranchID = CookieHandler.BranchId;
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            SP_GuardDetailbyId model = new SP_GuardDetailbyId();

            GuardsEducation education = new GuardsEducation();
            SSS.Repo.Model.GuardsAttachment attachement = new SSS.Repo.Model.GuardsAttachment();
            model.SocialSecurityNumber = dto.SocialSecurityNumber;

            dto.SalaryTypes = new List<SelectListItem>
        {
            new SelectListItem { Value = "Hourly", Text = "Hourly" },
            new SelectListItem { Value = "Fixed Pay", Text = "Fixed Pay" }
        };


            model.Account_ID = dto.Account_ID;
            model.Branch_ID = dto.Branch_ID;
            model.CreatedDate = dto.CreatedDate;
            model.District = dto.District;
            model.EubiRate = dto.EubiRate;
            model.FatherName = dto.FatherName;
            model.Gender = dto.Gender;
            model.GuardCode = dto.GuardCode;
            model.GuardName = dto.GuardName;
            model.GuardsStatus_ID = dto.GuardsStatus_ID;
            model.GuardsType_ID = dto.GuardsType_ID;
            model.Guards_ID = dto.Guards_ID;
            model.IdCardNumber = dto.IdCardNumber;
            model.IsDeleted = dto.IsDeleted;
            model.JoiningDate = dto.JoiningDate;
            model.LambardarVerification = dto.LambardarVerification;
            model.NameOfWitness = dto.NameOfWitness;
            model.Organization_ID = dto.Organization_ID;
            model.Pay = dto.Pay;
            model.PessiRate = dto.PessiRate;
            model.Phone = dto.Phone;
            model.Photo = dto.Photo;
            model.PoliceStation = dto.PoliceStation;
            model.PoliceStationVerification = dto.PoliceStationVerification;
            model.PostOffice = dto.PostOffice;
            model.SupervisorName = dto.SupervisorName;
            model.SupervisorReport = dto.SupervisorReport;
            model.Tehsil = dto.Tehsil;
            model.WitnessCNIC = dto.WitnessCNIC;
            model.WitnessContactNo = dto.WitnessContactNo;
            model.FirstName = dto.FirstName;
            model.LastName = dto.LastName;
            model.IsSupervisor = dto.IsSupervisor;
            if (!string.IsNullOrEmpty(dto.DateOfBirth.ToShortTimeString()))
            {
                model.DateOfBirth = dto.DateOfBirth;
            }
            model.CreatedBy = dto.CreatedBy;
            model.CurrentAddress = dto.CurrentAddress;
            model.PermanentAddress = dto.PermanentAddress;
            //model.Religion = dto.Religion;
            model.SecurityLicenseExpiry = DateTime.Today;
            model.SalaryType = dto.SalaryType;
            model.GuardsType_ID = dto.GuardsType_ID;
            model.Designation = dto.Designation;
            model.Department = dto.Department;
            try
            {

                if (model.Guards_ID > 0)
                {

                    if (dto.Form_I9Posted != null)
                    {
                        model.Form_I9 = UploadImage(AppConstants.GuardPhoto, dto.Form_I9Posted);
                    }
                    else
                    {
                        model.Form_I9 = Convert.ToString(TempData["Form_I9"]);

                    }

                    if (dto.Form_W4Posted != null)
                    {
                        model.Form_W4 = UploadImage(AppConstants.GuardPhoto, dto.Form_W4Posted);
                    }
                    else
                    {
                        model.Form_W4 = Convert.ToString(TempData["Form_W4"]);

                    }

                    if (dto.SocialSecurityCard != null)
                    {
                        model.SocialSecurityCard = UploadImage(AppConstants.GuardPhoto, dto.SocialSecurityCard);
                    }
                    else
                    {
                        model.SocialSecurityCard = Convert.ToString(TempData["SocialSecurityCard"]);

                    }

                    if (dto.GovernmentID != null)
                    {
                        model.GovernmentID = UploadImage(AppConstants.GuardPhoto, dto.GovernmentID);
                    }
                    else
                    {
                        model.GovernmentID = Convert.ToString(TempData["GovernmentID"]);

                    }

                    if (dto.SecurityGuardLicense != null)
                    {
                        model.SecurityGuardLicense = UploadImage(AppConstants.GuardPhoto, dto.SecurityGuardLicense);
                    }
                    else
                    {
                        model.SecurityGuardLicense = Convert.ToString(TempData["SecurityGuardLicense"]);

                    }

                    if (dto.PhotoPosted != null)
                    {
                        model.Photo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);
                    }
                    else
                    {
                        model.Photo = Convert.ToString(TempData["imageTemp"]);
                    }
                    var listEdu = _uow.GuardsEducationRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                    foreach (var item in listEdu)
                    {
                        _uow.GuardsEducationRepository.Delete(item);
                        _uow.Save();
                    }
                    var listAtt = _uow.GuardsAttachmentsRepository.Get(a => a.Guards_ID == model.Guards_ID).ToList();
                    foreach (var iem in listAtt)
                    {
                        _uow.GuardsAttachmentsRepository.Delete(iem);
                        _uow.Save();
                    }

                    List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();
                    if (Session["GuardAttachmentList"] != null)
                    {
                        attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
                    }
                    foreach (var at in attDTO)
                    {
                        attachement.Attached = at.Attached;
                        attachement.Comments = at.Comments;
                        attachement.Title = at.Title;
                        attachement.Guards_ID = model.Guards_ID;
                        attachement.ExpiryDate = at.ExpiryDate;
                        MyRepository docr = new MyRepository();
                        docr.SaveGuardsAttachment(attachement);
                        //_uow.GuardsAttachmentsRepository.Insert(attachement);
                        //_uow.Save();

                    }

                    List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                    if (Session["GuardEducationList"] != null)
                    {
                        eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
                    }
                    foreach (var ed in eduDTO)
                    {
                        education.CompletionYear = ed.CompletionYear;
                        education.Degree = ed.Degree;
                        education.Institute = ed.Institute;
                        education.Guards_ID = model.Guards_ID;
                        _uow.GuardsEducationRepository.Insert(education);
                        _uow.Save();
                    }

                    MyRepository my = new MyRepository();
                    model.UsersProfile_ID = LoginUserID;
                    my.UpdateGuardDetails(model);  // update guard details
                                                   // _uow.GuardRepository.Update(model);
                    _uow.Save();

                }
                else
                {
                    var branch = _uow.UsersProfileRepository.GetByID(BranchID);
                    // var prefix = "GD-" + branch.ProfileCode;
                    var prefix = branch.ProfileCode;
                    model.GuardCode = storeDb.GuardGenerateCode(prefix, OrganizationID, BranchID).FirstOrDefault();
                    if (dto.PhotoPosted != null)
                    {
                        model.Photo = UploadImage(AppConstants.GuardPhoto, dto.PhotoPosted);
                    }
                    else
                    {
                        model.Photo = AppConstants.DefaultImage;
                    }

                    if (dto.Form_I9Posted != null)
                    {
                        model.Form_I9 = UploadImage(AppConstants.GuardPhoto, dto.Form_I9Posted);
                    }

                    if (dto.Form_W4Posted != null)
                    {
                        model.Form_W4 = UploadImage(AppConstants.GuardPhoto, dto.Form_W4Posted);
                    }


                    if (dto.SocialSecurityCard != null)
                    {
                        model.SocialSecurityCard = UploadImage(AppConstants.GuardPhoto, dto.SocialSecurityCard);
                    }
                    else
                    {
                        model.SocialSecurityCard = Convert.ToString(TempData["SocialSecurityCard"]);

                    }

                    if (dto.GovernmentID != null)
                    {
                        model.GovernmentID = UploadImage(AppConstants.GuardPhoto, dto.GovernmentID);
                    }
                    else
                    {
                        model.GovernmentID = Convert.ToString(TempData["GovernmentID"]);

                    }

                    if (dto.SecurityGuardLicense != null)
                    {
                        model.SecurityGuardLicense = UploadImage(AppConstants.GuardPhoto, dto.SecurityGuardLicense);
                    }
                    else
                    {
                        model.SecurityGuardLicense = Convert.ToString(TempData["SecurityGuardLicense"]);

                    }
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
                        chartAcc.Account_Name = "(" + model.GuardCode + ") " + model.GuardName;
                        chartAcc.Account_Class = headAccount.Account_Class;
                        chartAcc.EntryUserID = LoginUserID;
                        chartAcc.EntryDate = BusinessManager.DateTimeNow();
                        chartAcc.IS_Active = true;
                        _uow.ChartofAccountRepository.Insert(chartAcc);
                        _uow.Save();
                        model.Account_ID = chartAcc.AccountID;
                    }
                    //End

                    model.CreatedBy = LoginUserID;
                    model.CreatedDate = BusinessManager.DateTimeNow();
                    model.IsDeleted = false;
                    model.Organization_ID = OrganizationID;
                    model.Branch_ID = BranchID;
                    model.Gender = "Male";
                    //  model.JoiningDate = BusinessManager.DateTimeNow();

                    using (MyRepository r = new MyRepository())
                    {
                        SP_GuardDetailbyId gd = new SP_GuardDetailbyId();

                        gd.Account_ID = model.Account_ID;
                        gd.Branch_ID = (int)model.Branch_ID;
                        gd.CreatedDate = model.CreatedDate;
                        gd.District = model.District;
                        gd.EubiRate = dto.EubiRate;
                        gd.FatherName = model.FatherName;
                        gd.Gender = model.Gender;
                        gd.GuardCode = model.GuardCode;
                        gd.GuardName = model.GuardName;
                        gd.GuardsStatus_ID = model.GuardsStatus_ID;
                        gd.GuardsType_ID = model.GuardsType_ID;

                        gd.IdCardNumber = model.IdCardNumber;
                        gd.IsDeleted = false;
                        gd.JoiningDate = DateTime.Now.ToShortDateString();
                        gd.LambardarVerification = model.LambardarVerification;
                        gd.NameOfWitness = model.NameOfWitness;
                        gd.Organization_ID = (int)model.Organization_ID;
                        gd.Pay = model.Pay;
                        gd.PessiRate = dto.PessiRate;
                        gd.Phone = model.Phone;
                        gd.Photo = model.Photo;
                        gd.PoliceStation = model.PoliceStation;
                        gd.PoliceStationVerification = model.PoliceStationVerification;
                        gd.PostOffice = model.PostOffice;
                        gd.SupervisorName = model.SupervisorName;
                        gd.SupervisorReport = model.SupervisorReport;
                        gd.Tehsil = model.Tehsil;
                        gd.WitnessCNIC = model.WitnessCNIC;
                        gd.WitnessContactNo = model.WitnessContactNo;
                        if (!string.IsNullOrEmpty(dto.DateOfBirth.ToShortTimeString()))
                        {
                            gd.DateOfBirth = dto.DateOfBirth;
                        }
                        gd.CreatedBy = (long)model.CreatedBy;
                        gd.CurrentAddress = model.CurrentAddress;
                        gd.PermanentAddress = model.PermanentAddress;
                        gd.Religion = model.Religion;
                        gd.Photo = model.Photo;
                        gd.UsersProfile_ID = 2;
                        gd.JoiningDate = DateTime.Now.ToShortDateString();
                        // gd.DateOfBirth = DateTime.Now.ToShortDateString();

                        gd.CreatedBy = LoginUserID;
                        gd.CreatedDate = BusinessManager.DateTimeNow();
                        gd.IsDeleted = false;
                        gd.Organization_ID = OrganizationID;
                        gd.Branch_ID = BranchID;
                        gd.Gender = "Male";
                        gd.SecurityLicenseExpiry = dto.SecurityLicenseExpiry;
                        gd.SocialSecurityNumber = dto.SocialSecurityNumber;
                        gd.Form_I9 = model.Form_I9;
                        gd.Form_W4 = model.Form_W4;
                        gd.SalaryType = model.SalaryType;
                        gd.FirstName = model.FirstName;
                        gd.LastName = model.LastName;
                        gd.SocialSecurityCard = model.SocialSecurityCard;
                        gd.SecurityGuardLicense = model.SecurityGuardLicense;
                        gd.GovernmentID = model.GovernmentID;
                        gd.IsSupervisor = model.IsSupervisor;
                        long ufid = CreateUerprofile(dto);
                        gd.UsersProfile_ID = (int)ufid;
                        gd.Department = model.Department;
                        gd.Designation = model.Designation;

                        model.Guards_ID = r.InsertGuardAndReturnID(gd);
                        try
                        {
                            sendEmailToGuard(dto);
                        }
                        catch
                        {
                            //Here you can handle your errors
                        }


                    }

                    //_uow.GuardRepository.Insert(model);
                    //_uow.Save();
                    List<SSS.Repo.Model.GuardsAttachment> attDTO = new List<SSS.Repo.Model.GuardsAttachment>();
                    if (Session["GuardAttachmentList"] != null)
                    {
                        attDTO = Session["GuardAttachmentList"] as List<SSS.Repo.Model.GuardsAttachment>;
                    }
                    foreach (var at in attDTO)
                    {
                        attachement.Attached = at.Attached;
                        attachement.Comments = at.Comments;
                        attachement.Title = at.Title;
                        attachement.Guards_ID = model.Guards_ID;
                        attachement.ExpiryDate = DateTime.Today;
                        MyRepository docr = new MyRepository();
                        docr.SaveGuardsAttachment(attachement);
                        //attachement.Attached = at.Photo;
                        //attachement.Comments = at.AttachedComments;
                        //attachement.Title = at.AttachedFileTitle;
                        //attachement.Guards_ID = model.Guards_ID;
                        //_uow.GuardsAttachmentsRepository.Insert(attachement);
                        //_uow.Save();

                    }
                    List<GuardEducationDTO> eduDTO = new List<GuardEducationDTO>();
                    if (Session["GuardEducationList"] != null)
                    {
                        eduDTO = Session["GuardEducationList"] as List<GuardEducationDTO>;
                    }
                    foreach (var ed in eduDTO)
                    {
                        education.CompletionYear = ed.CompletionYear;
                        education.Degree = ed.Degree;
                        education.Institute = ed.Institute;
                        education.Guards_ID = model.Guards_ID;
                        _uow.GuardsEducationRepository.Insert(education);
                        _uow.Save();

                    }
                    _uow.Save();
                }



            }
            catch (Exception ex)
            {
                result = ex.ToString();
            }
            return result;
        }

        [HttpPost]
        public JsonResult CheckFieldEmail(string field, string value)
        {
            bool isFieldUsed = false;
            string message = string.Empty;

            if (field.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                var result = __connection.CheckEmailExists(value);
                isFieldUsed = result.Flag;
                message = result.Message;
            }

            // Add similar checks for other fields if needed

            return Json(new { isFieldUsed = isFieldUsed, message = message });
        }
        [HttpPost]
        public JsonResult CheckFieldPhone(string phone)
        {
            var result = __connection.CheckPhoneExists(phone);
            return Json(new { isFieldUsed = result.Flag, message = result.Message });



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
            var head = _uow.ChartofAccountRepository.Get().Where(a => a.Account_Level == 3 & a.AccountGroupID == (int)HeadAccountsEnum.Staff
                & a.BranchID == BranchID & a.OrganizationID == OrganizationID).ToList();
            List<SelectListItem> HeadAccountsList = new SelectList(head, "AccountID", "Account_Name").ToList();
            ViewBag.HeadAccounts = HeadAccountsList;
            var status = _uow.GuardsStatusRepository.Get();
            List<SelectListItem> statusList = new SelectList(status, "GuardsStatus_ID", "StatusTitle").ToList();
            ViewBag.GuardStatus = statusList;
            SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();

            var religion = new SelectList(_lookUpRepository.GetReligionList(SSS.Repo.GlobalSettings.CountryId()), "Title", "Title").ToList();
            ViewBag.ReligionList = religion;
            var gender = new SelectList(_lookUpRepository.GetGender(), "Title", "Title").ToList();
            ViewBag.Genders = gender;

            var guardType = __connection.GetGuardTypesForDropdown();
            ViewBag.GuardTypeForDropdown = new SelectList(guardType, "GuardsType_ID", "TypeTitle");

            var departmentList = __connection.GetDepartmentsList();
            ViewBag.DepartmentsList = new SelectList(departmentList, "Department_ID", "Name");

            var designationList = __connection.GetDepartmentDesignationlist();
            ViewBag.DesignationList = new SelectList(designationList, "Id", "Description");
            var leavepolicy = __connection.GetLeavePolicy();
            ViewBag.LeavePolicy = new SelectList(leavepolicy, "LeavePolicyId", "Name" );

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
        public ActionResult GetDesignationsByDepartment(int departmentId)
        {
            var designations = __connection.GetDepartmentDesignationlist().Where(d => d.DepartmentId == departmentId).ToList();
            var designationList = designations.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Description
            });

            return Json(designationList, JsonRequestBehavior.AllowGet);
        }

        public void sendEmailToGuard(GuardDTO dto)
        {
            if (dto.NotifyViaEmail)
            {
                string CompnayName = ConfigurationManager.AppSettings["CompnayName"].ToString();
                var eo = new EmailMessageObject();
                var strmailto = dto.Email;
                eo.MailTo = strmailto.Split(",".ToCharArray());
                eo.FromEmail = "noreply@swiftexsecurity.com";
                eo.Subject = "Welcome to " + CompnayName + "! Your Account Details Enclosed";
                String msgbody = "Dear " + dto.FirstName + "," + "<br/><br/>" + "We are delighted to welcome you to our team at Shieldex Security. Your role is integral to our operations, and we are excited to have you on board." + "<br/><br/>" + "Please find your login credentials below :" + "<br/>" + "Email : " + dto.Email + "<br/>" + "Password : " + dto.Password + "<br/><br/>" + "If you have any questions or require assistance, please do not hesitate to contact us." + "<br/>" + "Once again, welcome to Swiftex. We look forward to a productive and successful journey together!" + "<br/><br/>" + "Best Regards," + "<br/>" + CompnayName + " Team";
                var strBody = msgbody;
                string formattinghtml = strBody;
                eo.Body = formattinghtml;
                BusinessManager.SendEmail(ref eo);              
            }

        }
    }
}