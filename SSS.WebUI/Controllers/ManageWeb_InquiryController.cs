using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;
using SSS.WebUI.Security;
using System.Security.Cryptography;
using System.Text;

namespace SSS.WebUI.Controllers
{
    [SessionExpire]
    public class ManageWeb_InquiryController : Controller
    {
        // GET: ManageWeb_Inquiry
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            var list = _connection.GetWebInquiriesList().OrderByDescending(a=>a.InquiryID).ToList();
            return View(list);
        }
        [HttpPost]
        public ActionResult DeleteInquiry(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var inquiryId in id)
                {
                    _connection.DeleteWebInquiry(inquiryId);
                }
            }
            return RedirectToAction("Index");
        }


        public ActionResult Create(int id = 0)
        {
            //var captcha = GenerateAlphabeticCaptcha();
            //Session["CaptchaCode"] = captcha.Code;
            //Session["CaptchaToken"] = captcha.Token;

            //ViewBag.CaptchaCode = captcha.Code;
            //ViewBag.CaptchaToken = captcha.Token;


            if (id > 0)
            {
                var obj = _connection.GetWebInquiriesList().Where(a => a.InquiryID == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }
        private string GenerateCaptcha()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Web_Inquiry webInquiry, HttpPostedFileBase Image , string CaptchaAnswer, string CaptchaToken)
        {
            if (!VerifyAlphabeticCaptcha(CaptchaAnswer, CaptchaToken))
            {
                TempData["Message"] = "Verification failed. Please enter the correct characters shown in the image.";

                // Generate new CAPTCHA for the return view
                var newCaptcha = GenerateAlphabeticCaptcha();
                Session["CaptchaCode"] = newCaptcha.Code;
                Session["CaptchaToken"] = newCaptcha.Token;

                ViewBag.CaptchaCode = newCaptcha.Code;
                ViewBag.CaptchaToken = newCaptcha.Token;

                return RedirectToAction("ContactUs", "StaticPages");
            }
            webInquiry.CreatedDate = DateTime.Now;

            if (Image != null)
            {
                webInquiry.Attachment = UploadImage(AppConstants.GuardPhoto, Image);
            }
            else
            {
                webInquiry.Attachment = Convert.ToString(TempData["imageTemp"]);
            }

            if (webInquiry.InquiryID > 0)
            {
                _connection.UpdateWebInquiry(webInquiry);
            }
            else
            {
                _connection.InsertWebInquiry(webInquiry);
            }

            return RedirectToAction("Thanks", "StaticPages");
        }
        [HttpPost]
        public ActionResult RefreshCaptcha()
        {
            var captcha = GenerateAlphabeticCaptcha();
            Session["CaptchaCode"] = captcha.Code;
            Session["CaptchaToken"] = captcha.Token;

            return Json(new { code = captcha.Code, token = captcha.Token });
        }

        private AlphabeticCaptcha GenerateAlphabeticCaptcha()
        {
            var random = new Random();

            // Characters to use (avoiding confusing ones like 0, O, 1, I, l)
            var characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var length = 6; // 6-character CAPTCHA

            var code = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                code.Append(characters[random.Next(characters.Length)]);
            }

            // Generate a unique token for this CAPTCHA
            var token = GenerateSecureToken();

            return new AlphabeticCaptcha
            {
                Code = code.ToString(),
                Token = token
            };
        }

        private bool VerifyAlphabeticCaptcha(string userAnswer, string token)
        {
            if (string.IsNullOrEmpty(userAnswer) || string.IsNullOrEmpty(token))
                return false;

            var storedCode = Session["CaptchaCode"]?.ToString();
            var storedToken = Session["CaptchaToken"]?.ToString();

            if (string.IsNullOrEmpty(storedCode) || string.IsNullOrEmpty(storedToken))
                return false;

            // Verify token matches (prevents replay attacks)
            if (token != storedToken)
                return false;

            // Clear the CAPTCHA from session after verification
            HttpContext.Session.Remove("CaptchaCode");
            HttpContext.Session.Remove("CaptchaToken");

            // Compare codes (case-insensitive)
            return string.Equals(userAnswer.Trim(), storedCode, StringComparison.OrdinalIgnoreCase);
        }

        private string GenerateSecureToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[16];
                rng.GetBytes(bytes);
                return Convert.ToBase64String(bytes);
            }
        }

        // Model for CAPTCHA data
        public class AlphabeticCaptcha
        {
            public string Code { get; set; }
            public string Token { get; set; }
        }


        public ActionResult Delete(int id = 0)
        {
            if (id > 0)
            {
                _connection.DeleteWebInquiry(id);
            }
            return RedirectToAction("Index");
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