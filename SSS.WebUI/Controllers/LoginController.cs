using SSS.Common.DTO;
using SSS.Common;
using SSS.WebUI.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static System.Collections.Specialized.BitVector32;
using SSS.Repo;
using SSS.Repository.Implementation;
using SSS.Repo.Model;
using System.Web.Helpers;

namespace SSS.WebUI.Controllers
{
    public class LoginController : ApiController
    {
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        UserProfileRepository _userProfileCconnection = new UserProfileRepository();

        [HttpPost]
        public ApiResponse ValidateUser([FromBody] LoginRequest request)
        {
            ApiResponse ar = new ApiResponse();

            if (!string.IsNullOrEmpty(request.Email) && !string.IsNullOrEmpty(request.Password))
            {
                var u = _userProfileCconnection.ValidateUserProfile(request.Email, request.Password);
                if (u != null)
                {
                    ar.Content = u;
                    ar.Message = "Login successful.";
                    ar.IsSuccess = true;
                }
                else
                {
                    ar.Message = "Please enter valid email and password.";
                }
            }
            else
            {
                ar.Message = "Email and Password are required.";
            }

            return ar;
        }

        // Define the request model
        public class LoginRequest
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }



        // GET: api/Login/UserLogin
        //[HttpGet]
        //public IEnumerable<string> UserLogin()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // POST: api/MyAttendanceHistory
        //[HttpPost]
        //public ApiResponse ValidateUser(string Email, string Password)
        //{
        //    ApiResponse ar = new ApiResponse();
        //    if (Email != null && Password != null)
        //    {
        //        var u = _userProfileCconnection.ValidateUserProfile(Email, Password);
        //        if (u != null)
        //        {
        //            ar.Content = u;
        //            ar.Message = "Login successful.";
        //            ar.IsSuccess = true;
        //        }
        //        else
        //        {
        //            ar.Message = "Please enter valid email and password.";
        //        }
        //    }
        //    else
        //    {
        //        ar.Message = "Email and Password is required.";
        //    }
        //    return ar;
        //}


        //[HttpGet]
        //public ApiResponse Login(string Email, string Password)
        //{
        //    ApiResponse ar = new ApiResponse();
        //    if (Email != null && Password != null)
        //    {
        //        var u = _userProfileCconnection.ValidateUserProfile(Email, Password);
        //        if (u != null)
        //        {
        //            ar.Content = u;
        //            ar.Message = "Login successful.";
        //            ar.IsSuccess = true;
        //        }
        //        else
        //        {
        //            ar.Message = "Please enter valid email and password.";
        //        }
        //    }
        //    else
        //    {
        //        ar.Message = "Email and Password is required.";
        //    }
        //    return ar;

        //}



    }

}

        


    

