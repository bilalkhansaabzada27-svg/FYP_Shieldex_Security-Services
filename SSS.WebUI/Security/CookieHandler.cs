using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SSS.WebUI.Security
{
    public static class CookieHandler
    {
        private static HttpCookie GetOrCreateCookie()
        {
            bool allowCookies = false;
            if (HttpContext.Current.Request.Cookies["UserConsent"] != null &&
                HttpContext.Current.Request.Cookies["UserConsent"].Value == "Allowed")
            {
                allowCookies = true;
            }




            HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"] ?? new HttpCookie("GlobalCookieName");
            if (allowCookies)
            {
                cookie.Expires = DateTime.Now.AddMonths(6);  // Set cookie expiration

            }

            else
            {
                cookie.Expires = DateTime.Now.AddHours(1);  // Set cookie expiration

            }
            return cookie;
        }

        private static void SaveCookie(HttpCookie cookie)
        {
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        public static int BranchId
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["BranchID"], out int branchId))
                {
                    return branchId;
                }
                return 0; // Return null if not found
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["BranchID"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        public static int OrganizationId
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["OrganizationID"], out int organizationId))
                {
                    return organizationId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["OrganizationID"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        public static long LoginUserId
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["LoginUserID"], out int userId))
                {
                    return userId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["LoginUserID"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        public static string LoginUserName
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                return cookie != null ? cookie["LoginUserName"] : null;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["LoginUserName"] = value;
                SaveCookie(cookie);
            }
        }
        public static string LoginUserPhoto
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                return cookie != null ? cookie["LoginUserPhoto"] : null;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["LoginUserPhoto"] = value;
                SaveCookie(cookie);
            }
        }
        public static int LoginUserTypeID
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["LoginUserTypeID"], out int userId))
                {
                    return userId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["LoginUserTypeID"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        

        public static int GuardsTypeID
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["GuardsTypeID"], out int userId))
                {
                    return userId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["GuardsTypeID"] = value.ToString();
                SaveCookie(cookie);
            }
        }
        public static int Guards_ID
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["Guards_ID"], out int userId))
                {
                    return userId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["Guards_ID"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        public static int ClientId
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                if (cookie != null && int.TryParse(cookie["ClientId"], out int userId))
                {
                    return userId;
                }
                return 0;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["ClientId"] = value.ToString();
                SaveCookie(cookie);
            }
        }

        public static string SelectedBranch
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                return cookie != null ? cookie["SelectedBranch"] : null;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["SelectedBranch"] = value;
                SaveCookie(cookie);
            }
        }
        public static string SelectedOrganization
        {
            get
            {
                HttpCookie cookie = HttpContext.Current.Request.Cookies["GlobalCookieName"];
                return cookie != null ? cookie["SelectedOrganization"] : null;
            }
            set
            {
                HttpCookie cookie = GetOrCreateCookie();
                cookie.Values["SelectedOrganization"] = value;
                SaveCookie(cookie);
            }
        }
    }

}