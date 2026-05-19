using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SSS.WebUI
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
               name: "products",
               url: "products",
               defaults: new { controller = "Shop", action = "Index", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "application",
               url: "application",
               defaults: new { controller = "JobApplication", action = "Create", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "Cookies",
               url: "Cookies",
               defaults: new { controller = "Home", action = "CookieSettings", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "thanks",
               url: "thanks",
               defaults: new { controller = "StaticPages", action = "Thanks", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "scheduledGuards",
               url: "scheduledGuards",
               defaults: new { controller = "ClientDashboard", action = "Index", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "guardsAttendance",
               url: "guardsAttendance",
               defaults: new { controller = "ClientDashboard", action = "GuardsAttendance", id = UrlParameter.Optional }
             );
            routes.MapRoute(
               name: "myLocations",
               url: "myLocations",
               defaults: new { controller = "ClientDashboard", action = "ClientLocationsForClient", id = UrlParameter.Optional }
             );

            routes.MapRoute(
           name: "product-detail",
           url: "product-detail/{id}",
           defaults: new { controller = "Shop", action = "Product_detail", id = UrlParameter.Optional }
         );

            routes.MapRoute(
           name: "blogs",
           url: "blogs",
           defaults: new { controller = "Blogs", action = "Index", id = UrlParameter.Optional }
         );

            routes.MapRoute(
          name: "our-process",
          url: "our-process",
          defaults: new { controller = "StaticPages", action = "Management", id = UrlParameter.Optional }
        );

            routes.MapRoute(
         name: "Retail-Security",
         url: "Retail-Security",
         defaults: new { controller = "StaticPages", action = "Retailsecurity", id = UrlParameter.Optional }
       );
            routes.MapRoute(
         name: "Bank-Security",
         url: "Bank-Security",
         defaults: new { controller = "StaticPages", action = "Banksecurity", id = UrlParameter.Optional }
       );
            routes.MapRoute(
         name: "Corporate-Security",
         url: "Corporate-Security",
         defaults: new { controller = "StaticPages", action = "CorporateSecurity", id = UrlParameter.Optional }
       );

            routes.MapRoute(
         name: "Hotel-Security",
         url: "Hotel-Security",
         defaults: new { controller = "StaticPages", action = "Hotelsecurity", id = UrlParameter.Optional }
       );

            routes.MapRoute(
         name: "Event-Security",
         url: "Event-Security",
         defaults: new { controller = "StaticPages", action = "EventSecurity", id = UrlParameter.Optional }
       );
            routes.MapRoute(
         name: "AccessControl",
         url: "AccessControl",
         defaults: new { controller = "StaticPages", action = "AccessControl", id = UrlParameter.Optional }
       );
            routes.MapRoute(
          name: "FAQ",
          url: "FAQ",
          defaults: new { controller = "StaticPages", action = "FAQ", id = UrlParameter.Optional }
        );
      //      routes.MapRoute(
      //  name: "services-detail/event-security",
      //  url: "services-detail/event-security",
      //  defaults: new { controller = "StaticPages", action = "EventSecurity", id = UrlParameter.Optional }
      //);
      //      routes.MapRoute(
      //  name: "services-detail/retail-security",
      //  url: "services-detail/retail-security",
      //  defaults: new { controller = "StaticPages", action = "Retailsecurity", id = UrlParameter.Optional }
      //);
      //      routes.MapRoute(
      //  name: "services-detail/corporate-security",
      //  url: "services-detail/corporate-security",
      //  defaults: new { controller = "StaticPages", action = "CorporateSecurity", id = UrlParameter.Optional }
      //);

            routes.MapRoute(
           name: "blog-detail",
           url: "blog-detail/{id}",
           defaults: new { controller = "Blogs", action = "Detail", id = UrlParameter.Optional }
         );
            routes.MapRoute(
          name: "blog-by-category",
          url: "blog-by-category/{id}",
          defaults: new { controller = "Blogs", action = "Index", id = UrlParameter.Optional }
        );
            routes.MapRoute(
          name: "product-by-category",
          url: "product-by-category/{id}",
          defaults: new { controller = "Shop", action = "Index", id = UrlParameter.Optional }
        );

            routes.MapRoute(
            name: "services-detail",
            url: "services-detail/{id}",
            defaults: new { controller = "BrowseServices", action = "Detail", id = UrlParameter.Optional }
          );

            routes.MapRoute(
           name: "training",
           url: "training/{id}",
           defaults: new { controller = "StaticPages", action = "Training", id = UrlParameter.Optional }
         );
            routes.MapRoute(
           name: "careers",
           url: "careers/{id}",
           defaults: new { controller = "StaticPages", action = "Careers", id = UrlParameter.Optional }
         );
            routes.MapRoute(
           name: "contact-us",
           url: "contact-us/{id}",
           defaults: new { controller = "StaticPages", action = "ContactUs", id = UrlParameter.Optional }
         );
            routes.MapRoute(
           name: "terms-and-condition",
           url: "terms-and-condition/{id}",
           defaults: new { controller = "StaticPages", action = "TermsandCondition", id = UrlParameter.Optional }
         );
            routes.MapRoute(
           name: "privacy-policy",
           url: "privacy-policy/{id}",
           defaults: new { controller = "StaticPages", action = "PrivacyPolicy", id = UrlParameter.Optional }
         );

            //  routes.MapRoute(
            //  name: "about-us",
            //  url: "about-us/{id}",
            //  defaults: new { controller = "StaticPages", action = "AboutUs", id = UrlParameter.Optional }
            //);

            routes.MapRoute(
                       name: "about-us",
                       url: "about-us/{id}",
                       defaults: new { controller = "StaticPages", action = "AboutUS_V2", id = UrlParameter.Optional }
                     );


            routes.MapRoute(
          name: "introduction",
          url: "introduction/{id}",
          defaults: new { controller = "StaticPages", action = "Introduction", id = UrlParameter.Optional }
        );

            routes.MapRoute(
         name: "board-of-directors",
         url: "board-of-directors/{id}",
         defaults: new { controller = "StaticPages", action = "BoardOfDirectors", id = UrlParameter.Optional }
       );

            routes.MapRoute(
         name: "jobs",
         url: "jobs/{id}",
         defaults: new { controller = "StaticPages", action = "Jobs", id = UrlParameter.Optional }
       );

            routes.MapRoute(
            name: "page-not-found",
            url: "page-not-found",
            defaults: new { controller = "PageNotFound", action = "Index", id = UrlParameter.Optional }
          );

            routes.MapRoute(
            name: "web-dashboard",
            url: "web-dashboard",
            defaults: new { controller = "WebDashboard", action = "Index", id = UrlParameter.Optional }
          );
            routes.MapRoute(
          name: "need-help",
          url: "need-help",
          defaults: new { controller = "NeedHelp", action = "Index", id = UrlParameter.Optional }
        );

            routes.MapRoute(
             name: "login",
             url: "login",
             defaults: new { controller = "Home", action = "Login", id = UrlParameter.Optional }
         );

            routes.MapRoute(
         name: "MySchedule",
         url: "MySchedule",
         defaults: new { controller = "ManageGuardsLeave", action = "LoadScheduleDetailGuardAndClient", id = UrlParameter.Optional }
       );


            routes.MapRoute(
         name: "LeaveBalance",
         url: "LeaveBalance",
         defaults: new { controller = "ManageGuardsLeave", action = "GuardsLeaveBalances", id = UrlParameter.Optional }
       );


            if (ConfigurationManager.AppSettings["EnableHome"] != null)
            {


                if (ConfigurationManager.AppSettings["EnableHome"].ToString() == "1")
                {


                    if (Convert.ToInt32(ConfigurationManager.AppSettings["EnumWeb"].ToString()) == (int)SSS.Common.WebEnum.WebsiteGreen)
                    {
                        routes.MapRoute(
                        name: "Default",
                        url: "{controller}/{action}/{id}",
                        defaults: new { controller = "HomeGreen", action = "Index", id = UrlParameter.Optional }
                         );
                    }
                    else if ((Convert.ToInt32(ConfigurationManager.AppSettings["EnumWeb"].ToString()) == (int)SSS.Common.WebEnum.WebsiteOrange))
                    {
                        routes.MapRoute(
                        name: "Default",
                        url: "{controller}/{action}/{id}",
                        defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
                         );
                    }
                    else if ((Convert.ToInt32(ConfigurationManager.AppSettings["EnumWeb"].ToString()) == (int)SSS.Common.WebEnum.WebsitePale))
                    {
                        routes.MapRoute(
                       name: "Default",
                       url: "{controller}/{action}/{id}",
                       defaults: new { controller = "HomePale", action = "Index", id = UrlParameter.Optional }
                        );
                    }

                }
                else
                {

                    routes.MapRoute(
                        name: "Default",
                        url: "{controller}/{action}/{id}",
                        defaults: new { controller = "Home", action = "Login", id = UrlParameter.Optional }
                    );
                }

                //routes.MapRoute(
                //    name: "Default",
                //    url: "{controller}/{action}/{id}",
                //    defaults: new { controller = "Home", action = "Login", id = UrlParameter.Optional }
                //);

            }
        }
    }
}
