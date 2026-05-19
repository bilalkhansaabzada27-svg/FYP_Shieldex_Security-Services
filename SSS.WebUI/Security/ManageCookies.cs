using SSS.Common;
using SSS.EF;
using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SSS.WebUI.Security
{
    public class ManageCookies
    {
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();
        MyRepository _connection = new MyRepository();

        public void SetCookies(string EncodedCredentials, bool allowCookies)
        {
            HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"] ??
                                new HttpCookie("GlobalCookieName");

            cookie.Values["EncodedCredentials"] = EncodedCredentials;

            if (allowCookies)
            {
                // ✅ User allowed cookies → set for 6 months
                cookie.Expires = DateTime.Now.AddMonths(6);
            }
            else
            {
                // ✅ User denied → temporary cookie for 15 minutes
                cookie.Expires = DateTime.Now.AddMonths(1);
            }

            HttpContext.Current.Response.Cookies.Add(cookie);
        }


        //public void SetCookies(string EncodedCredentials)
        //{


        //    HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"] ??

        //    new HttpCookie("GlobalCookieName ");

        //    cookie.Values["EncodedCredentials"] = EncodedCredentials;          


        //    cookie.Expires = DateTime.Now.AddMonths(6);

        //    HttpContext.Current.Response.Cookies.Add(cookie);


        //}
        //public bool  GetCookies()
        //{


        //    try
        //    {                
        //        if (HttpContext.Current.Request.Cookies["GlobalCookieName"] != null)
        //        {
        //            var globalCookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];

        //            // Check if the "EncodedCredentials" key exists in the cookie
        //            if (globalCookie["EncodedCredentials"] != null)
        //            {
        //                string EncodedCredentials = globalCookie["EncodedCredentials"].ToString();
        //                string data = BusinessManager.Base64Decode(EncodedCredentials);

        //                if (!string.IsNullOrEmpty(data))
        //                {
        //                    string[] credentials = data.Split(':');

        //                    if (credentials.Length == 2)
        //                    {
        //                        string username = credentials[0].Trim();
        //                        string password = credentials[1].Trim();

        //                        bool sessionSet = SetSession(username, password);

        //                        if (!sessionSet)
        //                        {
        //                            ClearCookies();
        //                        }

        //                        return sessionSet;
        //                    }
        //                    else
        //                    {
        //                        // Handle invalid format case here
        //                        ClearCookies();
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    // Handle decoding failure
        //                    ClearCookies();
        //                    return false;
        //                }
        //            }
        //            else
        //            {                        
        //                ClearCookies();
        //                return false;
        //            }
        //        }
        //        else
        //        {                    
        //            return false;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ClearCookies();
        //        ex.ToString();
        //        return false;
        //    }

        //    return false;
        //}
        public bool GetCookies()
        {
            try
            {
                if (HttpContext.Current.Request.Cookies["GlobalCookieName"] != null)
                {
                    var globalCookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];

                    string userIdString = globalCookie["LoginUserId"];
                    int usrID = Convert.ToInt32(userIdString);
                    var dtl = _connection.GetUsersProfileById(usrID);
                    string username = string.Empty;
                    string password = string.Empty;
                    if (dtl != null)
                    {
                        username = dtl.Email;
                        password = dtl.Password;
                    }
                    

                    if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                    {
                        bool sessionSet = SetSession(username.Trim(), password.Trim());

                        if (!sessionSet)
                        {
                            ClearCookies(); 
                        }

                        return sessionSet;
                    }
                    else
                    {
                        ClearCookies();
                        return false;
                    }
                }
                else
                {
                    // Cookie does not exist
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Handle any exception by clearing the cookies and returning false
                ClearCookies();
                ex.ToString(); // Optionally log or handle the exception
                return false;
            }
        }


        private bool SetSession(string Email, string Password)
        {
            SSS_DBEntities storeDb = new SSS_DBEntities();
            if (Email != null && Password != null)
            {
                var loginDetail = storeDb.UserProfileValidate(Email, Password).FirstOrDefault();
                if (loginDetail != null)
                {
                    //HttpContext.Current.Session[SessionKeyItems.LoginUserID] = loginDetail.UsersProfile_ID;
                    //HttpContext.Current.Session[SessionKeyItems.LoginUserName] = loginDetail.UserName;
                    //HttpContext.Current.Session[SessionKeyItems.LoginUserPhoto] = loginDetail.ProfilePhoto;
                    //HttpContext.Current.Session[SessionKeyItems.LoginUserTypeID] = loginDetail.UsersProfileType_ID;

                    CookieHandler.LoginUserId = loginDetail.UsersProfile_ID;
                    CookieHandler.LoginUserName = loginDetail.UserName;
                    CookieHandler.LoginUserPhoto = loginDetail.ProfilePhoto;
                    CookieHandler.LoginUserTypeID = loginDetail.UsersProfileType_ID;


                    if (loginDetail.UsersProfileType_ID == (int)EnumUserTypes.Organization)
                    {
                        //HttpContext.Current.Session[SessionKeyItems.OrganizationID] = loginDetail.UsersProfile_ID;
                        
                        CookieHandler.OrganizationId = Convert.ToInt32(loginDetail.UsersProfile_ID);
                        //HttpContext.Current.Session[SessionKeyItems.SelectedBranch] = "Select Location";
                        //var listOfBranch = storeDb.UsersProfileLocationID((int)loginDetail.UsersProfile_ID).FirstOrDefault();
                        //CookieHandler.SelectedBranch = listOfBranch.UserName;
                    }
                    if (loginDetail.UsersProfileType_ID == (int)EnumUserTypes.Branch)
                    {
                        //HttpContext.Current.Session[SessionKeyItems.GuardsTypeID] = 0;
                        //HttpContext.Current.Session[SessionKeyItems.OrganizationID] = loginDetail.Organization_ID;
                        //HttpContext.Current.Session[SessionKeyItems.BranchID] = loginDetail.UsersProfile_ID;

                        CookieHandler.GuardsTypeID = 0;
                        CookieHandler.OrganizationId = Convert.ToInt32(loginDetail.Organization_ID);
                        CookieHandler.BranchId = Convert.ToInt32(loginDetail.UsersProfile_ID);

                        var listOfBranch = storeDb.UsersProfileLocationID((int)loginDetail.UsersProfile_ID).FirstOrDefault();
                        //HttpContext.Current.Session[SessionKeyItems.SelectedBranch] = listOfBranch.UserName;
                        CookieHandler.SelectedBranch = listOfBranch.UserName;
                    }
                    if (loginDetail.UsersProfileType_ID == (int)EnumUserTypes.Employee)
                    {
                        //HttpContext.Current.Session[SessionKeyItems.OrganizationID] = loginDetail.Organization_ID;
                        //HttpContext.Current.Session[SessionKeyItems.BranchID] = loginDetail.Branch_ID;
                        //var listOfBranch = storeDb.UsersProfileLocationID(loginDetail.Branch_ID).FirstOrDefault();
                        //HttpContext.Current.Session[SessionKeyItems.SelectedBranch] = listOfBranch.UserName;

                        var guardetails = _userProfileCconnection.ValidateGuardByUserProfileId(loginDetail.UsersProfile_ID);
                        if (guardetails != null)
                        {
                            //HttpContext.Current.Session[SessionKeyItems.LoginUserID] = guardetails.UsersProfile_ID;
                            //HttpContext.Current.Session[SessionKeyItems.GuardsTypeID] = guardetails.GuardsType_ID;
                            //HttpContext.Current.Session[SessionKeyItems.Guards_ID] = guardetails.Guards_ID;
                            //HttpContext.Current.Session[SessionKeyItems.OrganizationID] = loginDetail.Organization_ID;
                            //HttpContext.Current.Session[SessionKeyItems.BranchID] = loginDetail.Branch_ID;

                            CookieHandler.LoginUserId = guardetails.UsersProfile_ID;
                            CookieHandler.GuardsTypeID = guardetails.GuardsType_ID;
                            CookieHandler.Guards_ID = guardetails.Guards_ID;
                            CookieHandler.OrganizationId = Convert.ToInt32(loginDetail.Organization_ID);
                            CookieHandler.BranchId = Convert.ToInt32(loginDetail.Branch_ID);

                            string actionName = "";
                            string controllerName = "";

                            if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.FieldSupervisors))
                            {
                                HttpContext.Current.Session[SessionKeyItems.DashboardAction] = "FieldSupervisors";
                                actionName = "Index";
                                controllerName = "ManageAttendance";
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ShiftSupervisors))
                            {
                                HttpContext.Current.Session[SessionKeyItems.DashboardAction] = "ShiftSupervisors";
                                actionName = "Index";
                                controllerName = "ManageAttendance";
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.SecurityGuards) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.ArmedSecurityGaurd) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.UnarmedSecurityGuard) ||
                                     guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.BodyGuard))
                            {
                                HttpContext.Current.Session[SessionKeyItems.DashboardAction] = "SecurityGuards";
                                actionName = "SecurityGuards";
                                controllerName = "ManageDashboard";
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.DispatchersOrDispatchManger))
                            {
                                HttpContext.Current.Session[SessionKeyItems.DashboardAction] = "Dispatchers";
                                actionName = "Index";
                                controllerName = "ManageScheduling";
                            }
                            else if (guardetails.GuardsType_ID == Convert.ToInt32(EnumguardType.Staff))
                            {
                                HttpContext.Current.Session[SessionKeyItems.DashboardAction] = "Staff";
                                actionName = "Index";
                                controllerName = "ManageGuards";
                            }
                            string redirectUrl = DetermineRedirectUrl(actionName, controllerName);
                            HttpContext.Current.Response.Redirect(redirectUrl);
                            return true;
                        }
                    }
                    
                    return true;
                }
            }
            return false;
        }
        private string DetermineRedirectUrl(string actionName, string controllerName)
        {
            UrlHelper urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);            
            string returnUrl = HttpContext.Current.Session["ReturnUrl"] as string;

            if (!string.IsNullOrEmpty(returnUrl) && urlHelper.IsLocalUrl(returnUrl))
            {                
                return returnUrl;
            }
            else if (!string.IsNullOrEmpty(actionName) && !string.IsNullOrEmpty(controllerName))
            {                
                return urlHelper.Action(actionName, controllerName);
            }
            else
            {         
                return urlHelper.Action("Login", "Home");
            }
        }
        private void ClearCookies()
        {
            if (HttpContext.Current.Request.Cookies["GlobalCookieName"] != null)
            {
                HttpCookie myCookie = new HttpCookie("GlobalCookieName")
                {
                    Expires = DateTime.Now.AddDays(-1d)
                };
                HttpContext.Current.Response.Cookies.Add(myCookie);
            }
        }
    }
}