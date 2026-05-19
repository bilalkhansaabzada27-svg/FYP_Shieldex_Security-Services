using SSS.Common;
using SSS.Repo;
using SSS.Repo.Model;
using SSS.Repository.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using static SSS.WebUI.Controllers.ManageWeb_InquiryController;

namespace SSS.WebUI.Controllers
{
    public class QuotationController : Controller
    {
        // GET: Quotation
        MyRepository _connection = new MyRepository();
        private readonly UnitOfWork _uow = new UnitOfWork();
        public ActionResult Index()
        {
            var captcha = GenerateAlphabeticCaptcha();
            Session["CaptchaCode"] = captcha.Code;
            Session["CaptchaToken"] = captcha.Token;

            ViewBag.CaptchaCode = captcha.Code;
            ViewBag.CaptchaToken = captcha.Token;

            BindDropdown();
            return View();
        }

        [HttpPost]
        public ActionResult DeleteQuotes(List<int> id)
        {
            if (id != null && id.Count > 0)
            {
                foreach (var quoteid in id)
                {
                    _connection.DeleteQuotations(quoteid);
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

            BindDropdown();


            if (id > 0)
            {
                var obj = _connection.GetQuotationsList().Where(a => a.QuoteId == id).FirstOrDefault();
                return View(obj);
            }
            return View();
        }

        [HttpPost]
        public ActionResult Delete(List<int> id)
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


        private string GenerateCaptcha()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(Quotations quotation, string CaptchaAnswer, string CaptchaToken)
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

                return RedirectToAction("Index", "Home");
            }



            BindDropdown();
            if (quotation.QuoteId > 0)
            {
                _connection.UpdateQuotation(quotation);
            }
            else
            {
                _connection.InsertQuotation(quotation);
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

        //private void BindDropDown()
        //{
        //    var contract = _uow.ContractStatusRepository.Get();
        //    List<SelectListItem> contractList = new SelectList(contract, "ContractStatusID", "Contract_Status_Title").ToList();
        //    ViewBag.Contracts = contractList;
        //    SystemLookUpRepository _lookUpRepository = new SystemLookUpRepository();
        //    var tax = new SelectList(_lookUpRepository.GetTaxList(), "Title", "Title").ToList();
        //    ViewBag.TaxLists = tax;
        //}

        public void BindDropdown()
        {

            var serCat = _connection.ServicesForQuotations().OrderBy(a => a.SNO).Where(a => a.Id != 3).ToList();
            ViewBag.ServiceParentCategory = new SelectList(serCat, "Id", "Title");
        }
    }
}