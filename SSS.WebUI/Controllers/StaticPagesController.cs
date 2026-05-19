using System;
using SSS.Repo;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static SSS.WebUI.Controllers.ManageWeb_InquiryController;
using System.Text;
using System.Security.Cryptography;
using SSS.Common;
using SSS.Repo.Model;

namespace SSS.WebUI.Controllers
{
    public class StaticPagesController : Controller
    {
        // GET: StaticPages
        MyRepository _connection = new MyRepository();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Jobs()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 8).FirstOrDefault();
            return View(obj);
        }
        public ActionResult BoardOfDirectors()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 7).FirstOrDefault();
            return View(obj);
        }
        public ActionResult Introduction()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 6).FirstOrDefault();
            return View(obj);
        }
        public ActionResult PrivacyPolicy()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 5).FirstOrDefault();
            return View(obj);
        }
        public ActionResult TermsandCondition()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 4).FirstOrDefault();
            return View(obj);
        }
        public ActionResult Careers()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 3).FirstOrDefault();
            return View(obj);
        }
        public ActionResult Training()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 2).FirstOrDefault();
            return View(obj);
        }
        public ActionResult ContactUs()
        {
            var captcha = GenerateAlphabeticCaptcha();
            Session["CaptchaCode"] = captcha.Code;
            Session["CaptchaToken"] = captcha.Token;

            ViewBag.CaptchaCode = captcha.Code;
            ViewBag.CaptchaToken = captcha.Token;

            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Web_Inquiry webInquiry, HttpPostedFileBase Image, string CaptchaAnswer, string CaptchaToken)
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
                return View(webInquiry);
                //return RedirectToAction("ContactUs", "StaticPages");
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

        [HttpPost]
        //[ValidateAntiForgeryToken] // If you have this, token must be correct

        public ActionResult RefreshCaptchas()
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
        private string GenerateSecureToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[16];
                rng.GetBytes(bytes);
                return Convert.ToBase64String(bytes);
            }
        }

        public class AlphabeticCaptcha
        {
            public string Code { get; set; }
            public string Token { get; set; }
        }

        public ActionResult AboutUs()
        {
            var obj = _connection.GetWeb_StaticPageslist().Where(a => a.StaticPageID == 1).FirstOrDefault();
            return View(obj);
        }
        public ActionResult Management()
        {
            return View();
        }
        public ActionResult GetAQuote()
        {
            return View();
        }

        //Thanks Page

        public ActionResult Thanks()
        {
            return View();
        }

        public ActionResult Retailsecurity()
        {
            return View();
        }

        public ActionResult Banksecurity()
        {
            return View();
        }
        public ActionResult Hotelsecurity()
        {
            return View();
        }
        public ActionResult CorporateSecurity()
        {
            return View();
        }
        public ActionResult AboutUS_V2()
        {
            return View();
        }
        public ActionResult EventSecurity()
        {
            return View();
        }

        public ActionResult AccessControl()
        {
            return View();
        }
        public ActionResult FAQ()
        {
            return View();
        }

    }
}