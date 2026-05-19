using SSS.Common;
using SSS.Repo;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace SSS.WebUI.Controllers
{
    public class ForgetController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();

        [HttpPost]
        public ApiResponse PasswordReset([FromBody] ForgetRequest request)
        {
            ApiResponse ar = new ApiResponse();


            #region logic for email sending

            string result = string.Empty;
            if (request.Email!= null)
            {
                var emailExist = _uow.UserProfileEmailExsitRepository.GetFromProc("UserProfileEmailExsit " + "'" + request.Email + "'").FirstOrDefault();
                if (emailExist != null)
                {
                    var eo = new EmailMessageObject();
                    var strmailto = request.Email;
                    eo.MailTo = strmailto.Split(",".ToCharArray());
                    eo.FromEmail = ConfigurationManager.AppSettings["CompanyEmail"];  /*"noreply@swiftexsecurity.com"*/
                    eo.Subject = "Reset Password - Request";
                    string url = BusinessManager.FullyQualifiedApplicationPath() + "/Home/UpdatePassword?email=";

                    string CompanyName = @ConfigurationManager.AppSettings["CompnayName"];

                    //String msgbody = System.IO.File.ReadAllText(Server.MapPath("~/MailTemplates/ForgetPass.html"));

                    string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MailTemplates", "ForgetPass.html");
                    string msgbody = File.ReadAllText(templatePath);


                    var strBody = msgbody
                        .Replace("id", emailExist.UsersProfileID.ToString())
                        .Replace("_activate_", url + emailExist.Email)
                        .Replace("_company_name_", @ConfigurationManager.AppSettings["CompnayName"])
                        .Replace("email@email.com", eo.FromEmail);
                    string formattinghtml = strBody;
                    eo.Body = formattinghtml;
                    BusinessManager.SendEmail(ref eo);
                    ar.Message = "A password reset Link has been Sent to Your Email Address.";

                }
                else
                {
                    ar.Message = "No Account Associated with This Email.";
                }
            }
            else
            {
                ar.Message = "Please Enter Your Email.";
            }
           

            #endregion


            return ar;
        }

        // Define the request model
        public class ForgetRequest
        {
            public string Email { get; set; }
          
        }
    }
}
