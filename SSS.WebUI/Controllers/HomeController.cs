using SSS.Common.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.EF;
using SSS.Repository.Implementation;
using SSS.Repository.Interface;
using SSS.Repository;
using SSS.Common;
using SSS.WebUI.Security;
using SSS.Repo;
using System.Configuration;
using SSS.Repo.Model;
using Microsoft.Ajax.Utilities;
using System.Web.Helpers;

namespace SSS.WebUI.Controllers
{
    public class HomeController : Controller
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();


        [HttpGet]
        [ValidateAntiForgeryToken]
        public ActionResult SaveLocation(double latitude, double longitude)
        {
            // Save the latitude and longitude to the session
            Session["Latitude"] = latitude;
            Session["Longitude"] = longitude;

            return new HttpStatusCodeResult(200);
        }
        [SessionExpireAttribute]
        public ActionResult mylocation()
        {
            LoginDTO dto = new LoginDTO();


            return View();
        }
        [HttpPost]
        public ActionResult mylocation(LoginDTO dto)
        {
            Session["lat"] = dto.txtlat;

            Session["lon"] = dto.txtlon;
            return RedirectToAction("mylocation");
        }
        private void UserLoggediHIostry(LoginDTO dto)
        {
            try
            {
                //int LoggedInUserId = 0;
                //if (Session[SessionKeyItems.LoginUserID] != null)
                //{
                //    LoggedInUserId = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
                //}

                int LoggedInUserId = Convert.ToInt32(CookieHandler.LoginUserId);
                var userDetails = new UserDetails
                {
                    Email = dto.Email,
                    IPAddress = Request.UserHostAddress,
                    MachineName = dto.os + "-" + dto.location + dto.os,
                    BrowserName = Request.Browser.Browser,
                    Latitude = float.Parse(dto.txtlat),  // Get this value from your client-side code
                    Longitude = float.Parse(dto.txtlon),  // Get this value from your client-side code
                    Organization_ID = dto.Organization_ID,
                    Branch_ID = dto.Branch_ID,
                    CreatedAt = DateTime.Now,
                    LogginUserID = LoggedInUserId


                };

                using (MyRepository r = new MyRepository())
                {
                    r.InsertUserDetails(userDetails);

                }
            }
            catch (Exception)
            {


            }
        }
        public ActionResult Login(string message = "")
        {
            if (!string.IsNullOrEmpty(message))
            {
                ViewBag.Message = message;
            }
            ManageCookies manageCookies = new ManageCookies();
            bool sessionSet = manageCookies.GetCookies();
            string returnUrl = Session["ReturnUrl"] as string;

            if (sessionSet)
            {
                Session["ReturnUrl"] = null;

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                if (CookieHandler.LoginUserTypeID == (int)EnumUserTypes.SuperAdmin)
                {
                    return RedirectToAction("Index", "ManageOrganization");
                }
                else if (CookieHandler.LoginUserTypeID == (int)EnumUserTypes.Organization || CookieHandler.LoginUserTypeID == (int)EnumUserTypes.Branch)
                {
                    return RedirectToAction("Index", "ManageDashboard");
                }
                else if (CookieHandler.GuardsTypeID == (int)EnumguardType.FieldSupervisors || CookieHandler.GuardsTypeID == (int)EnumguardType.ShiftSupervisors)
                {
                    return RedirectToAction("Index", "ManageAttendance");
                }
                else if (CookieHandler.GuardsTypeID == (int)EnumguardType.DispatchersOrDispatchManger)
                {
                    return RedirectToAction("Index", "ManageScheduling");
                }
                else if (CookieHandler.GuardsTypeID == (int)EnumguardType.Staff)
                {
                    return RedirectToAction("Index", "ManageGuards");
                }
                else if (CookieHandler.GuardsTypeID == (int)EnumguardType.SecurityGuards || CookieHandler.GuardsTypeID == (int)EnumguardType.ArmedSecurityGaurd || CookieHandler.GuardsTypeID == (int)EnumguardType.UnarmedSecurityGuard || CookieHandler.GuardsTypeID == (int)EnumguardType.BodyGuard)
                {
                    return RedirectToAction("SecurityGuards", "ManageDashboard");
                }
                if (CookieHandler.LoginUserTypeID == (int)EnumUserTypes.Client)
                {
                    return RedirectToAction("Index", "ClientDashboard");
                }
            }
            return View();
        }
        [HttpPost]

        public ActionResult Login(LoginDTO dto, string returnUrl)
        {
            Session["lat"] = dto.txtlat;
            Session["lon"] = dto.txtlon;
            Session.Timeout = 90;

            string result = string.Empty;
            if (dto.Email != null && dto.Password != null)
            {
                var ld = _userProfileCconnection.ValidateUserProfile(dto.Email, dto.Password);
                if (ld != null)
                {
                    dto.Branch_ID = ld.Branch_ID;
                    dto.Organization_ID = ld.Organization_ID;
                    bool allowCookies = false;
                    if (Request.Cookies["UserConsent"] != null &&
                        Request.Cookies["UserConsent"].Value == "Allowed")
                    {
                        allowCookies = true;
                    }

                    ManageCookies manageCookies = new ManageCookies();

                    string EncodedCredentials = BusinessManager.Base64Encode(dto.Email + ":" + dto.Password);

                    manageCookies.SetCookies(EncodedCredentials, allowCookies);


                    //Session[SessionKeyItems.LoginUserID] = ld.UsersProfile_ID;
                    //Session[SessionKeyItems.LoginUserName] = ld.UserName;
                    //Session[SessionKeyItems.LoginUserPhoto] = ld.ProfilePhoto;
                    //Session[SessionKeyItems.LoginUserTypeID] = ld.UsersProfileType_ID;

                    Session[SessionKeyItems.DashboardAction] = ld.UsersProfile_ID;
                    CookieHandler.LoginUserId = ld.UsersProfile_ID;
                    CookieHandler.LoginUserName = ld.UserName;
                    CookieHandler.LoginUserPhoto = ld.ProfilePhoto;
                    CookieHandler.LoginUserTypeID = ld.UsersProfileType_ID;
                    UserLoggediHIostry(dto);

                    if (ld.UsersProfileType_ID == (int)EnumUserTypes.Organization)
                    {
                        //Session[SessionKeyItems.BranchID] = 0;
                        //Session[SessionKeyItems.GuardsTypeID] = 0;
                        //Session[SessionKeyItems.OrganizationID] = ld.UsersProfile_ID;

                        Session[SessionKeyItems.DashboardAction] = "Index";
                        CookieHandler.BranchId = 0;
                        CookieHandler.GuardsTypeID = 0;
                        CookieHandler.OrganizationId = Convert.ToInt32(ld.UsersProfile_ID);
                        bool shouldShowPopup = CookieHandler.BranchId == null ||
                               CookieHandler.BranchId == 0;

                        Session[SessionKeyItems.PopupShown] = shouldShowPopup;

                        return HandleReturnUrl(returnUrl, "Index", "ManageDashboard");
                    }
                    else if (ld.UsersProfileType_ID == (int)EnumUserTypes.SuperAdmin)
                    {
                        //Session[SessionKeyItems.GuardsTypeID] = 0;
                        //Session[SessionKeyItems.OrganizationID] = ld.UsersProfile_ID;
                        //Session[SessionKeyItems.BranchID] = 0;
                        Session[SessionKeyItems.DashboardAction] = "Index";
                        CookieHandler.GuardsTypeID = 0;
                        CookieHandler.OrganizationId = Convert.ToInt32(ld.UsersProfile_ID);
                        CookieHandler.BranchId = 0;
                        //bool shouldShowPopup = Session[SessionKeyItems.OrganizationID] == null ||
                        //       Convert.ToInt64(Session[SessionKeyItems.OrganizationID]) == 0 ||
                        //       Session[SessionKeyItems.BranchID] == null ||
                        //       Convert.ToInt64(Session[SessionKeyItems.BranchID]) == 0;

                        //Session[SessionKeyItems.PopupShown] = shouldShowPopup;

                        return HandleReturnUrl(returnUrl, "Index", "ManageOrganization");
                    }
                    else if (ld.UsersProfileType_ID == (int)EnumUserTypes.Branch)
                    {
                        //Session[SessionKeyItems.GuardsTypeID] = 0;
                        //Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
                        //Session[SessionKeyItems.BranchID] = ld.UsersProfile_ID;

                        Session[SessionKeyItems.DashboardAction] = "Index";
                        CookieHandler.GuardsTypeID = 0;
                        CookieHandler.OrganizationId = ld.Organization_ID;
                        CookieHandler.BranchId = Convert.ToInt32(ld.UsersProfile_ID);
                        return HandleReturnUrl(returnUrl, "Index", "ManageDashboard");
                    }
                    else if (ld.UsersProfileType_ID == (int)EnumUserTypes.Client)
                    {
                        //Session[SessionKeyItems.GuardsTypeID] = 0;
                        //Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
                        //Session[SessionKeyItems.BranchID] = ld.UsersProfile_ID;
                        //Session[SessionKeyItems.LoginUserID] = ld.UsersProfile_ID;
                        var clientDtl = _connection.GetClientDetailfromUserProfileId(Convert.ToInt32(ld.UsersProfile_ID)).FirstOrDefault();
                        if (clientDtl != null)
                        {
                            CookieHandler.ClientId = Convert.ToInt32(clientDtl.Clients_ID);
                            CookieHandler.LoginUserName = clientDtl.Title;
                            CookieHandler.LoginUserPhoto = clientDtl.ClientLogo;
                            CookieHandler.OrganizationId = clientDtl.Organization_ID;
                            CookieHandler.BranchId = clientDtl.Branch_ID;
                        }
                        Session[SessionKeyItems.DashboardAction] = "Index";
                        CookieHandler.GuardsTypeID = 0;
                        //CookieHandler.OrganizationId = ld.Organization_ID;
                        //CookieHandler.BranchId = Convert.ToInt32(ld.UsersProfile_ID);
                        CookieHandler.LoginUserId = ld.UsersProfile_ID;
                        return HandleReturnUrl(returnUrl, "Index", "ClientDashboard");
                    }
                    else if (ld.UsersProfileType_ID == (int)EnumUserTypes.Employee)
                    {
                        var guardetails = _userProfileCconnection.ValidateGuardByUserProfileId(ld.UsersProfile_ID);

                        if (guardetails != null)
                        {
                            //Session[SessionKeyItems.GuardsTypeID] = guardetails.GuardsType_ID;
                            //Session[SessionKeyItems.Guards_ID] = guardetails.Guards_ID;

                            CookieHandler.GuardsTypeID = guardetails.GuardsType_ID;
                            CookieHandler.Guards_ID = guardetails.Guards_ID;

                            ld.GuardsType_ID = guardetails.GuardsType_ID;
                            ld.Guards_ID = guardetails.Guards_ID;
                            //Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
                            //Session[SessionKeyItems.BranchID] = ld.Branch_ID;

                            CookieHandler.OrganizationId = ld.Organization_ID;
                            CookieHandler.BranchId = ld.Branch_ID;

                            if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.FieldSupervisors))
                            {
                                Session[SessionKeyItems.DashboardAction] = "FieldSupervisors";
                                return HandleReturnUrl(returnUrl, "Index", "ManageAttendance");
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ShiftSupervisors))
                            {
                                Session[SessionKeyItems.DashboardAction] = "ShiftSupervisors";
                                return HandleReturnUrl(returnUrl, "Index", "ManageAttendance");
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.SecurityGuards) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ArmedSecurityGaurd) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.UnarmedSecurityGuard) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.BodyGuard))
                            {
                                Session[SessionKeyItems.DashboardAction] = "SecurityGuards";
                                return HandleReturnUrl(returnUrl, "SecurityGuards", "ManageDashboard");
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.DispatchersOrDispatchManger))
                            {
                                Session[SessionKeyItems.DashboardAction] = "Dispatchers";
                                return HandleReturnUrl(returnUrl, "Index", "ManageScheduling");
                            }
                        }
                    }

                    Session[SessionKeyItems.DashboardAction] = "Index";
                    return HandleReturnUrl(returnUrl, "Index", "ManageGuards");
                }
                else
                {
                    result = "Your email or password seems incorrect. Please try again.";
                }
            }
            ViewBag.LoginMessage = result;
            return View(dto);



        }

        private ActionResult HandleReturnUrl(string returnUrl, string actionName, string controllerName)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(actionName, controllerName);
        }


        //Old Code >>>>>>>>>>>>>>>>>>>>>

        //public ActionResult Login(LoginDTO dto)
        //{
        //    Session["lat"] = dto.txtlat;

        //    Session["lon"] = dto.txtlon;





        //    string result = string.Empty;
        //    if (dto.Email != null && dto.Password != null)
        //    {
        //        //var loginDetail = _uow.UserProfileValidateRepository.GetFromProc("UserProfileValidate " + "'" + dto.Email + "','" + dto.Password + "'").FirstOrDefault();
        //        var ld = _userProfileCconnection.ValidateUserProfile(dto.Email, dto.Password);
        //        if (ld != null)
        //        {
        //            dto.Branch_ID = ld.Branch_ID;
        //            dto.Organization_ID = ld.Organization_ID;
        //            //UserLoggediHIostry(dto); -------------------- I moved it to Becasuse there is loginUserId = 0 
        //            ManageCookies manageCookies = new ManageCookies();
        //            string EncodedCredentials = BusinessManager.Base64Encode(dto.Email + ":" + dto.Password);
        //            manageCookies.SetCookies(EncodedCredentials);
        //            Session.Timeout = 90;



        //            Session[SessionKeyItems.LoginUserID] = ld.UsersProfile_ID;
        //            Session[SessionKeyItems.LoginUserName] = ld.UserName;
        //            Session[SessionKeyItems.LoginUserPhoto] = ld.ProfilePhoto;
        //            Session[SessionKeyItems.LoginUserTypeID] = ld.UsersProfileType_ID;


        //            Session[SessionKeyItems.DashboardAction] = ld.UsersProfile_ID;

        //            UserLoggediHIostry(dto);



        //            if (ld.UsersProfileType_ID == (int)EnumUserTypes.Organization)
        //            {
        //                Session[SessionKeyItems.BranchID] = 0;

        //                Session[SessionKeyItems.GuardsTypeID] = 0;
        //                Session[SessionKeyItems.OrganizationID] = ld.UsersProfile_ID;
        //                Session[SessionKeyItems.DashboardAction] = "Index";
        //                return RedirectToAction("Index", "ManageDashboard");
        //             //   return RedirectToAction("Index", "ManageGuards");


        //            }  else    if (ld.UsersProfileType_ID == (int)EnumUserTypes.SuperAdmin)
        //            {

        //                Session[SessionKeyItems.GuardsTypeID] = 0;
        //                Session[SessionKeyItems.OrganizationID] = ld.UsersProfile_ID;
        //                Session[SessionKeyItems.BranchID] = 0;

        //                Session[SessionKeyItems.DashboardAction] = "Index";
        //                return RedirectToAction("Index", "ManageOrganization");
        //                //   return RedirectToAction("Index", "ManageGuards");


        //            }
        //            else    if (ld.UsersProfileType_ID == (int)EnumUserTypes.Branch)
        //            {
        //                Session[SessionKeyItems.GuardsTypeID] = 0;

        //                Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
        //                Session[SessionKeyItems.BranchID] = ld.UsersProfile_ID;
        //                Session[SessionKeyItems.DashboardAction] = "Index";

        //                return RedirectToAction("Index", "ManageDashboard");
        //                //return RedirectToAction("Index", "ManageGuards");


        //            }
        //            else if (ld.UsersProfileType_ID == (int)EnumUserTypes.Client)
        //            {
        //                Session[SessionKeyItems.GuardsTypeID] = 0;

        //                Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
        //                Session[SessionKeyItems.BranchID] = ld.UsersProfile_ID;
        //                Session[SessionKeyItems.LoginUserID] = ld.UsersProfile_ID; // client table has user profile id, so we will take its join instead keeping session vlaue of client id.

        //                Session[SessionKeyItems.DashboardAction] = "Index";

        //                return RedirectToAction("Index", "ManageClientsLocation");
        //                //   return RedirectToAction("Index", "ClientDashboard");


        //            }
        //            else    if (ld.UsersProfileType_ID == (int)EnumUserTypes.Employee)
        //            {
        //                var guardetails = _userProfileCconnection.ValidateGuardByUserProfileId(ld.UsersProfile_ID);

        //                if (guardetails != null)
        //                {
        //                    Session[SessionKeyItems.GuardsTypeID] = guardetails.GuardsType_ID;
        //                    Session[SessionKeyItems.Guards_ID] = guardetails.Guards_ID;

        //                    ld.GuardsType_ID = guardetails.GuardsType_ID;
        //                    ld.Guards_ID = guardetails.Guards_ID;



        //                    Session[SessionKeyItems.OrganizationID] = ld.Organization_ID;
        //                    Session[SessionKeyItems.BranchID] = ld.Branch_ID;
        //                    // [UserProfileValidate] if  GuardsType_ID=1,2, 3, 4
        //                    //   1   FieldSupervisors  | 2  ShiftSupervisors  | 3  SecurityGuards | 4 Dispatchers

        //                    // profile type id  
        //                    if (guardetails != null && guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.FieldSupervisors))
        //                    {
        //                        Session[SessionKeyItems.DashboardAction] = "FieldSupervisors";
        //                        // return RedirectToAction("FieldSupervisors", "ManageDashboard");
        //                        return RedirectToAction("Index", "ManageAttendance");

        //                    }
        //                    else if (guardetails != null && guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ShiftSupervisors))
        //                    {
        //                        Session[SessionKeyItems.DashboardAction] = "ShiftSupervisors";
        //                        return RedirectToAction("Index", "ManageAttendance");

        //                        //  return RedirectToAction("ShiftSupervisors", "ManageDashboard");
        //                    }
        //                    else if (guardetails != null && guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.SecurityGuards) || guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ArmedSecurityGaurd) || guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.UnarmedSecurityGuard) || guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.BodyGuard))
        //                    {
        //                        Session[SessionKeyItems.DashboardAction] = "SecurityGuards";
        //                        // //MarkAttendanceCheckInOut
        //                        return RedirectToAction("SecurityGuards", "ManageDashboard");
        //                        //  return RedirectToAction("MarkAttendanceCheckInOut", "ManageAttendance");

        //                    }
        //                    else if (guardetails != null && guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.DispatchersOrDispatchManger))
        //                    {
        //                        Session[SessionKeyItems.DashboardAction] = "Dispatchers";
        //                        // /ManageScheduling/Index
        //                        //  return RedirectToAction("Dispatchers", "ManageDashboard");
        //                        return RedirectToAction("Index", "ManageScheduling");

        //                    }
        //                }
        //            }

        //            //  we will use guard join to redirect for relevent dashboard
        //            // https://securityguardsystem.cube9solutions.co.uk/ManageDashboard/Index
        //            //  return RedirectToAction("Index", "WebDashboard");
        //            Session[SessionKeyItems.DashboardAction] = "Index";
        //            //  / ManageGuards / Index
        //            return RedirectToAction("Index", "ManageGuards");

        //            // return RedirectToAction("Index", "ManageDashboard");

        //        }
        //        else
        //        {
        //            result = "Your email or password seems incorrect. Please try again.";
        //        }
        //    }
        //    ViewBag.LoginMessage = result;
        //    return View(dto);
        //}
        [HttpPost]
        public ActionResult Forgot(LoginDTO dto)
        {
            string result = string.Empty;
            if (dto.ForgotEmail != null)
            {
                var emailExist = _uow.UserProfileEmailExsitRepository.GetFromProc("UserProfileEmailExsit " + "'" + dto.ForgotEmail + "'").FirstOrDefault();
                if (emailExist != null)
                {
                    var eo = new EmailMessageObject();
                    var strmailto = dto.ForgotEmail;
                    eo.MailTo = strmailto.Split(",".ToCharArray());
                    eo.FromEmail = ConfigurationManager.AppSettings["CompanyEmail"];  /*"noreply@swiftexsecurity.com"*/
                    eo.Subject = "Reset Password - Request";
                    string url = BusinessManager.FullyQualifiedApplicationPath() + "/Home/UpdatePassword?email=";
                    string CompanyName = @ConfigurationManager.AppSettings["CompnayName"];
                    String msgbody = System.IO.File.ReadAllText(Server.MapPath("~/MailTemplates/ForgetPass.html"));
                    var strBody = msgbody
                        .Replace("id", emailExist.UsersProfileID.ToString())
                        .Replace("_activate_", url + emailExist.Email)
                        .Replace("_company_name_", @ConfigurationManager.AppSettings["CompnayName"])
                        .Replace("email@email.com", eo.FromEmail);
                    string formattinghtml = strBody;
                    eo.Body = formattinghtml;
                    BusinessManager.SendEmail(ref eo);
                    result = "A password reset Link has been Sent to Your Email Address.";

                }
                else
                {
                    result = "No Account Associated with This Email.";
                }
            }
            else
            {
                result = "Please Enter Your Email.";
            }
            TempData["LoginMessage"] = result;
            TempData["VisibleClassForgot"] = "visible";
            return RedirectToAction("Login");
        }
        //public ActionResult Logout()
        //{
        //    if (Request.Cookies["GlobalCookieName"] != null)
        //    {
        //        Response.Cookies["GlobalCookieName"].Expires = DateTime.Now.AddDays(-1);
        //    }
        //    Session.Clear();
        //    return RedirectToAction("Login");
        //}
        public ActionResult Logout(string msg = "")
        {
            if (Request.Cookies["GlobalCookieName"] != null)
            {
                var cookie = new HttpCookie("GlobalCookieName");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie); // Update the cookie with expiration
            }

            Session.Clear();
            Session.Abandon();
            if (!string.IsNullOrEmpty(msg))
            {
                return RedirectToAction("Login", new { message = msg });
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        public ActionResult Menu2()
        {
            //int LoginUserID = 0;
            //int LoginUserTypeID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //    LoginUserTypeID = Convert.ToInt32(Session[SessionKeyItems.LoginUserTypeID]);
            //}

            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int LoginUserTypeID = CookieHandler.LoginUserTypeID;

            IEnumerable<UserMenuRights_Result> menu = new List<UserMenuRights_Result>();
            if (LoginUserTypeID == (int)EnumUserTypes.Employee)
            {
                menu = _uow.UserMenuRightsRepository.GetFromProc("UserMenuRights " + LoginUserID);
                menu = menu.OrderBy(a => a.MainMenu_ID);
            }
            else
            {
                menu = _uow.UserMenuRightsRepository.GetFromProc("UserMenuRights " + 0);
            }
            return View(menu);
        }
        public ActionResult Menu()
        {
            //int LoginUserID = 0;
            //int LoginUserTypeID = 0;
            //if (Session[SessionKeyItems.LoginUserID] != null)
            //{
            //    LoginUserID = Convert.ToInt32(Session[SessionKeyItems.LoginUserID]);
            //    LoginUserTypeID = Convert.ToInt32(Session[SessionKeyItems.LoginUserTypeID]);
            //}
            int LoginUserID = Convert.ToInt32(CookieHandler.LoginUserId);
            int LoginUserTypeID = CookieHandler.LoginUserTypeID;
            IEnumerable<UserMenuRights_Result> menu = new List<UserMenuRights_Result>();
            if (LoginUserTypeID == (int)EnumUserTypes.Employee)
            {
                menu = _uow.UserMenuRightsRepository.GetFromProc("UserMenuRights " + LoginUserID);
                menu = menu.OrderBy(a => a.MainMenu_ID);
            }
            else
            {
                menu = _uow.UserMenuRightsRepository.GetFromProc("UserMenuRights " + 0);
            }
            return View(menu);
        }
        public ActionResult DesignedMenu()
        {
            return View();
        }
        public ActionResult TryDemo()
        {
            return View();
        }
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ServicesForHeaderMenu()
        {
            var list = _connection.ServicesForHomeHeader().OrderBy(a => a.SNO).ToList();
            return View(list);
        }

        public ActionResult ServicesForHomePageSection_one(String id)
        {
            long catID = id.ToId(id);
            var list = _connection.GetServicesCategoryList().Where(a => a.ParentId == 1).ToList();
            return View(list);
        }


        public ActionResult ServicesForHomePageSection_two(String id)
        {
            long catID = id.ToId(id);
            var list = _connection.GetServicesCategoryList().Where(a => a.ParentId == 2).ToList();
            return View(list);
        }


        public ActionResult Subscribers()
        {
            return View();
        }

        public ActionResult Subscribers_detail()
        {
            return View();
        }

        public ActionResult Shoplist()
        {

            var list = _connection.GetProducts().OrderByDescending(a => a.ProductId).Take(5);
            return View(list);

        }
        public ActionResult UpdatePassword(string email = "")
        {
            ViewBag.EmptyFields = TempData["EmptyFields"];
            ViewBag.confirmPassMessage = TempData["confirmPassMessage"];
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            ViewBag.Email = email;
            return View();
        }
        [HttpPost]
        public ActionResult UpdatePassword(string NewPassword, string ConfirmPassword, string email)
        {
            if (!string.IsNullOrEmpty(NewPassword) && !string.IsNullOrEmpty(ConfirmPassword))
            {
                var userById = _connection.GetUsersProfileList().FirstOrDefault(a => a.Email == email);
                //var userById = _connection.GetUsersProfileById(id);
                if (userById != null)
                {
                    if (NewPassword == ConfirmPassword)
                    {
                        UsersProfileV1 dto = new UsersProfileV1();
                        dto.UsersProfile_ID = userById.UsersProfile_ID;
                        dto.UsersProfileType_ID = userById.UsersProfileType_ID;
                        dto.UsersProfileStatus_ID = userById.UsersProfileStatus_ID;
                        dto.UserName = userById.UserName;
                        dto.FatherName = userById.FatherName;
                        dto.ProfileCode = userById.ProfileCode;
                        dto.Email = userById.Email;
                        dto.Password = NewPassword;
                        dto.Gender = userById.Gender;
                        dto.Address = userById.Address;
                        dto.City = userById.City;
                        dto.Phone = userById.Phone;
                        dto.MobileNumber = userById.MobileNumber;
                        dto.DateOfBirth = userById.DateOfBirth;
                        dto.ProfilePhoto = userById.ProfilePhoto;
                        dto.CreatedDate = userById.CreatedDate;
                        dto.CreatedBy = userById.CreatedBy;
                        dto.ModifiedDate = DateTime.Now;
                        dto.ModifiedBy = userById.ModifiedBy;
                        dto.Note = userById.Note;
                        dto.IsDeleted = userById.IsDeleted;
                        dto.Branch_ID = userById.Branch_ID;
                        dto.Organization_ID = userById.Organization_ID;
                        dto.Account_ID = userById.Account_ID;
                        dto.DepartmentId = userById.DepartmentId;
                        _connection.UpdateUsersProfile(dto);
                        TempData["SuccessMessage"] = "Your password has been successfully updated!";
                    }
                    else
                    {
                        TempData["confirmPassMessage"] = "The passwords do not match. Please try again.";
                    }
                }
            }
            else
            {
                TempData["EmptyFields"] = "Please fill in all fields";
            }
            return RedirectToAction("UpdatePassword", new { email = email });
        }

        public ActionResult CookieSettings()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SetCookie(string decision)
        {
            if (decision == "allow")
            {
                HttpCookie cookie = new HttpCookie("UserConsent", "Allowed");
                cookie.Expires = DateTime.Now.AddYears(1); // valid for 1 year
                Response.Cookies.Add(cookie);
                ViewBag.Message = "You allowed cookies!";

            }
            else
            {
                // Deny: Do not set cookie OR remove if exists
                if (Request.Cookies["UserConsent"] != null)
                {
                    HttpCookie cookie = new HttpCookie("UserConsent");
                    cookie.Expires = DateTime.Now.AddDays(-1); // delete
                    Response.Cookies.Add(cookie); 
                }
                ViewBag.Message = "You denied cookies!";
            }

            return Content("Success");
        }

        [HttpPost]
        public ActionResult SetCookieForpage(string decision)
        {
            if (decision == "allow")
            {
                HttpCookie cookie = new HttpCookie("UserConsent", "Allowed");
                cookie.Expires = DateTime.Now.AddYears(1); // valid for 1 year

                Response.Cookies.Add(cookie);
                ViewBag.Message = "You allowed cookies!";

            }
            else
            {
                // Deny: Do not set cookie OR remove if exists
                if (Request.Cookies["UserConsent"] != null)
                {
                    HttpCookie cookie = new HttpCookie("UserConsent");
                    cookie.Expires = DateTime.Now.AddDays(-1); // delete
                    Response.Cookies.Add(cookie);
                }
                ViewBag.Message = "You denied cookies!";
            }

            return RedirectToAction("CookieSettings");
        }

    }
}