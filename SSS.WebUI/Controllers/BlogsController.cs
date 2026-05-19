using SSS.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using SSS.Common;
using System.Security.Cryptography;
using System.Text;
using SSS.Repo.Model;

namespace SSS.WebUI.Controllers
{
    public class BlogsController : Controller
    {
        // GET: Blogs
        MyRepository _connection = new MyRepository();

        public ActionResult Index(string Id)
        {
            int catId = 0;
            if (!string.IsNullOrEmpty(Id))
            {
                catId = Id.ToId(Id);
            }

            if (catId > 0)
            {
                var lst = _connection.GetBloglist().ToList().Where(a => a.BlogCategoryId == catId);
                return View(lst);
            }
            var list = _connection.GetBlogsWithCommentCount().ToList().OrderByDescending(a => a.Id);
            return View(list);
            //var list = _connection.GetBloglist().ToList().OrderByDescending(a => a.Id);

        }

        public ActionResult Detail(string Id)
        {
            int ID = Id.ToId(Id);
            if (ID > 0)
            {
                Session["Blogid"] = ID;
            }
            else
            {
                ID = (int)Session["Blogid"];
            }

            //var list = _connection.GetBloglist().FirstOrDefault(a => a.Id == ID);
            var list = _connection.GetBlogByIdWithCommentCount(ID);
            return View(list);
        }

        public ActionResult SearchingBlog(string Title)
        {


            var lst = _connection.GetBloglist().Where(a => a.Title.Contains(Title) || a.Description.Contains(Title)).ToList();
            return View(lst);
        }


        public ActionResult BlogsForHomeSection()
        {
            var list = _connection.GetBloglist().ToList().Take(3).OrderByDescending(a => a.Id);
            return View(list);
        }

        public ActionResult RecentBlog()
        {
            var list = _connection.GetBloglist().ToList().Take(5).OrderByDescending(a => a.Id);
            return View(list);
        }


        public ActionResult SideBarBlogCategory()
        {
            var list = _connection.GetBlogCategorylist().ToList().Take(5).OrderByDescending(a => a.Id);
            return View(list);
        }



        public ActionResult BlogsComments()
        {
            int id = (int)Session["Blogid"];
            var list = _connection.GetBlogCommentslist().Where(x => x.BlogId == id).ToList().OrderBy(x => x.Id);
            return View(list);
        }

        public ActionResult Post_BlogsComments()
        {
            var captcha = GenerateAlphabeticCaptcha();
            Session["CaptchaCode"] = captcha.Code;
            Session["CaptchaToken"] = captcha.Token;

            ViewBag.CaptchaCode = captcha.Code;
            ViewBag.CaptchaToken = captcha.Token;

            return View();
        }

        [HttpPost]
        public ActionResult Post_BlogsComments(string name, string email, string message, string websiteURL, string CaptchaAnswer, string CaptchaToken)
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
                return View();
                //return RedirectToAction("ContactUs", "StaticPages");
            }


            Session["Message"] = null;
            if (name != null && email != null)
            {
                int pid = 0;
                int userid = 0;
                if (Session["Blogid"] != null)
                {
                    pid = (int)Session["Blogid"];
                }



                SSS.Repo.Model.BlogComments comment = new SSS.Repo.Model.BlogComments
                {
                    Name = name,
                    Email = email,
                    Comments = message,
                    UserId = userid,
                    BlogId = pid,
                    Website = websiteURL,
                    CreatedDate = System.DateTime.Now,
                    IsApproved = false
                };
                _connection.InsertBlogComments(comment);

                name = null;
                email = null;
                Session["Message"] = "Your Comment has been Submitted, wait for Approve from the Admin";
                return RedirectToAction("Detail", new { postid = pid });
            }
            else
            {
                return View();
            }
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




    }



}