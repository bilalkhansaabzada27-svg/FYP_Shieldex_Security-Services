//using Newtonsoft.Json;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SSS.Common
{
    public class BusinessManager
    {

        public static decimal CalcualteHourlyRate(decimal monthlySalary)
        {

          //  decimal monthlySalary = 30000m;

            // Define the number of working hours in a month (assuming 40 hours per week and 4 weeks per month)
            decimal workingHoursPerMonth = 40m * 4m;

            // Calculate the hourly rate
            decimal hourlyRate = monthlySalary / workingHoursPerMonth;

            return hourlyRate;
        }
        public static string FormatToTwoDecimalPlaces2(decimal numericValue)
        {
           // decimal numericValue = 3494309432324.00m;
            string formatted = numericValue.ToString("#,##0.00");
            return formatted;
        }
        public static decimal FormatToTwoDecimalPlaces(decimal value)
        {
            // Format the value to two decimal places
            decimal formattedValue = Math.Round(value, 2, MidpointRounding.AwayFromZero);
            return formattedValue;
        }
        public static decimal CalculateTax(decimal totalAmount, decimal taxPercent)
        {
            // Calculate the tax amount
            decimal taxAmount = (totalAmount * taxPercent) / 100;  // SSS.Common.BusinessManager.FormatToTwoDecimalPlaces(
            return taxAmount;
        }


        private const string EncryptionKey = "MAKV2SPBNI99212";
        public static string Encrypt(string clearText)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                var pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                if (encryptor != null)
                {
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            return clearText;
        }
        public static string GenralDateForamt()//crud screen
        {
            return "MM/dd/yyyy";
        }

        public static string InOutTime()//crud screen
        {
            return "hh:mm tt";
        }

        public static string GetPostedTime(DateTime postedDateTime)
        {
            string msg = string.Empty;
            var crrentDateTime = DateTime.Now;
            var postedDateTimeTemap = DateTime.Now.AddMinutes(-8);
            DateTime.TryParse(postedDateTime.ToString(), out postedDateTimeTemap);
            var diff = crrentDateTime.Subtract(postedDateTimeTemap);

            if (diff.Days >= 365)
            {
                msg = diff.Days / 365 + " years ago";
            }
            else if (diff.Days >= 30)
            {
                msg = diff.Days / 30 + " month ago";
            }
            else if (diff.Days > 0)
            {
                msg = diff.Days.ToString() + " days ago";
            }
            else if (diff.Hours > 0)
            {
                msg = diff.Hours.ToString() + " hours ago";

            }
            else if (diff.Minutes > 0)
            {
                msg = diff.Minutes.ToString() + " minuts ago";

            }
            else
            {
                msg = diff.Seconds.ToString() + " seconds ago";
            }
            return msg;
        }
        //this will get domain url where application is deployed
        public static string FullyQualifiedApplicationPath()
        {

            //Return variable declaration
            string appPath = null;

            //Getting the current context of HTTP request
            HttpContext context = HttpContext.Current;

            //Checking the current context content
            if (context != null)
            {
                //Formatting the fully qualified website url/name
                appPath = string.Format("{0}://{1}{2}{3}",
                context.Request.Url.Scheme,
                context.Request.Url.Host,
                context.Request.Url.Port == 80 ? string.Empty : ":" + context.Request.Url.Port,
                context.Request.ApplicationPath);
            }

            return appPath;

        }
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }
        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        public static string Decrypt(string cipherText)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (var encryptor = Aes.Create())
            {
                var pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                if (encryptor != null)
                {
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            return cipherText;
        }
        public static string SearchDatePickerFormat()
        {
            return "dd-MMM-yyyy";
        }
        public static DateTime GetEsTnow()
        {
            var timeToConvert = DateTime.Now;
            var est = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            var targetTime = TimeZoneInfo.ConvertTime(timeToConvert, est);
            return targetTime;
        }
        public static string Truncate(string input, int length)
        {
            if (!string.IsNullOrEmpty(input))
            {
                if (input.Length <= length)
                {
                    return input;
                }
                return input.Substring(0, length) + "...";
            }
            return "";
        }
        public static string FileTime()
        {
            string strFile = GetEsTnow().ToFileTimeUtc().ToString(CultureInfo.InvariantCulture);
            return strFile;
        }



        public static bool SendEmail(ref EmailMessageObject emailmessage)
        {
            var mailmessage = new MailMessage();

            if (emailmessage.FromName != string.Empty)
            {
                try
                {
                    emailmessage.FromEmail = emailmessage.FromName + " <" + emailmessage.FromEmail + ">";
                }
                catch (Exception ex)
                {
                    Console.Write(ex.ToString());
                }

            }
            mailmessage.From = new MailAddress(emailmessage.FromEmail);

            foreach (string mailto in emailmessage.MailTo)
            {
                if (mailto != string.Empty)
                {
                    mailmessage.To.Add(new MailAddress(mailto));
                }
            }
            //cc email
            if (emailmessage.CCEmail != null)
            {
                foreach (string mailtocc in emailmessage.CCEmail)
                {
                    if (mailtocc != string.Empty)
                    {
                        mailmessage.CC.Add(new MailAddress(mailtocc));
                    }
                }
            }
            //bcc email
            if (emailmessage.BCCEmail != null)
            {
                foreach (string mailtobcc in emailmessage.BCCEmail)
                {
                    if (mailtobcc != string.Empty)
                    {
                        mailmessage.Bcc.Add(new MailAddress(mailtobcc));
                    }
                }
            }


            mailmessage.Subject = emailmessage.Subject;
            mailmessage.Body = emailmessage.Body;
            mailmessage.IsBodyHtml = true;
            mailmessage.Priority = MailPriority.High;
            //const string smtp = "mail.swiftexsecurity.com"; // "50.61.225.202";//"mail.eonlinequran.com";//// ConfigurationManager.AppSettings["SMTP"].ToString();
            string smtp = ConfigurationManager.AppSettings["SMTP"];
            // string smtp = "relay-hosting.secureserver.net";
            var smtpmail = new SmtpClient(smtp) { UseDefaultCredentials = false };

            //  smtpmail.Host = ConfigurationManager.AppSettings["HOSTNAME"].ToString();
            // smtpmail.Port = 465;//Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPORT"].ToString());

            // const string username = "noreply@swiftexsecurity.com";
            string username = ConfigurationManager.AppSettings["SMTPUserName"];
            //  const string password = "#Ax8jv933";
            string password = ConfigurationManager.AppSettings["Password"];

            smtpmail.Credentials = new NetworkCredential(username, password);

            try
            {
                smtpmail.Send(mailmessage);
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }

            return true;
        }


        //public static void GenerateThumbNail(string sourceImageUrl, string destImageUrl, int imageWidth, int imageHeight)
        //{
        //    // Dim bitmap As System.Drawing.Bitmap 
        //    // bitmap = New System.Drawing.Bitmap(imageUrl, False) 


        //    // imageWidth = CInt(ConfigurationManager.AppSettings.Get("ProductThumbImageWidth")) ' bitmap.Width 
        //    // imageHeight = CInt(ConfigurationManager.AppSettings.Get("ProductThumbImageHeight")) ' bitmap.Height 

        //    Image fullSizeImg = Image.FromFile(sourceImageUrl);

        //    //Do we need to create a thumbnail? 
        //    // Response.ContentType = "image/gif" 
        //    if (imageHeight > 0 & imageWidth > 0)
        //    {
        //        var dummyCallBack = new Image.GetThumbnailImageAbort(ThumbnailCallback);

        //        // Dim thumbNailImg As System.Drawing.Image 
        //        fullSizeImg = fullSizeImg.GetThumbnailImage(imageWidth, imageHeight, dummyCallBack, IntPtr.Zero);
        //        fullSizeImg.Save(destImageUrl);
        //        // thumbNailImg.Save(Response.OutputStream) 

        //        //Clean up / Dispose... 
        //        fullSizeImg.Dispose();
        //    }
        //    else
        //    {
        //        fullSizeImg.Save(destImageUrl);
        //        // .Save(Response.OutputStream, ImageFormat.Gif) 
        //    }

        //    //Clean up / Dispose... 
        //    fullSizeImg.Dispose();

        //}
        private static bool ThumbnailCallback()
        {
            return false;
        }
        public static string GetRandomNumber(int length)
        {

            var rnd = new Random();
            const string charPool = "1234567890";
            var rs = new StringBuilder();

            while (length-- > 0)
                rs.Append(charPool[(int)(rnd.NextDouble() * charPool.Length)]);

            return rs.ToString();
        }
        public static string GetRandomString(int length)
        {

            var rnd = new Random();
            const string charPool = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";
            var rs = new StringBuilder();

            while (length-- > 0)
                rs.Append(charPool[(int)(rnd.NextDouble() * charPool.Length)]);

            return rs.ToString();
        }
        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        public static DateTime GetTimeZoneOffset()
        {
            TimeZone curTimeZone = TimeZone.CurrentTimeZone;
            DateTime curUTC = curTimeZone.ToUniversalTime(DateTime.Now.AddHours(5));
            return curUTC;
        }
        public static int GetMonthDays(int month, int year)
        {
            var days = 0;
            switch (month)
            {
                case 1:
                    days = 31;
                    break;
                case 2:
                {
                    days = year%4 == 0 ? 29 : 28;
                    break;
                }
                case 3:
                    days = 31;
                    break;
                case 4:
                    days = 30;
                    break;
                case 5:
                    days = 31;
                    break;
                case 6:
                    days = 30;
                    break;
                case 7:
                    days = 31;
                    break;
                case 8:
                    days = 31;
                    break;
                case 9:
                    days = 30;
                    break;
                case 10:
                    days = 31;
                    break;
                case 11:
                    days = 30;
                    break;
                case 12:
                    days = 31;
                    break;
            }
            return days;
        }

        public static DateTime DateTimeNow()
        {
            TimeZone curTimeZone = TimeZone.CurrentTimeZone;
            DateTime curUTC = curTimeZone.ToUniversalTime(DateTime.Now.AddHours(5));
            return curUTC;
        }
        public static string GridDateFormat()
        {
            return "{0:MM/dd/yyyy}";
        }


        //Expan Menu

        public static string ExpanDashboard(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains("ManageDashboard/Index"))
                style = stylevalue;
            return style;
        }


        public static string ExpanReminders(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains("ManageReminders/Index"))
                style = stylevalue;
            return style;
        }

        //public static string ExpanGuards(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageGuards/Index")
        //        || weburl.Contains("ManageGuardsLeave/Index")
        //        || weburl.Contains("ManageAttendance/Index")

        //        )
        //        style = stylevalue;
        //    return style;
        //}

        //public static string ExpanScheduling(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageScheduling/Index")
        //        )
        //        style = stylevalue;
        //    return style;
        //}

        //public static string ExpanClients(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageClients/Index")
        //        || weburl.Contains("ManageClientContract/Index")
        //        || weburl.Contains("ManageClientFeedback/Index")

        //        )
        //        style = stylevalue;
        //    return style;
        //}
        //public static string ExpanBillingSalary(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageBilling/Index")
        //        || weburl.Contains("ManageSalary/Index")
        //        )
        //        style = stylevalue;
        //    return style;
        //}

        //public static string ExpanItems(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageItems/Index")
        //        || weburl.Contains("ManageItemGroups/Index")
        //        || weburl.Contains("ManageMaintenanceRecord/Index")
        //        || weburl.Contains("ManageFiringRecords/Index")
        //        || weburl.Contains("ManageVendor/Index")
        //        || weburl.Contains("ManagePurchases/Index")
        //        )
        //        style = stylevalue;
        //    return style;
        //}

        //public static string ExpanStock(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageStockTransfer/Index")
        //        || weburl.Contains("ManageStockAssignment/Index")
        //        )
        //        style = stylevalue;
        //    return style;
        //}

        //public static string ExpanAccounts(string weburl)
        //{
        //    const string stylevalue = "active";
        //    string style = string.Empty;
        //    if (weburl.Contains("ManageAccounts/Index")
        //        || weburl.Contains("ManageOpeningBalance/Index")
        //        || weburl.Contains("ManageVouchers/Index")
        //        || weburl.Contains("ManageLedger/Crud")


        //        )
        //        style = stylevalue;
        //    return style;
        //}
        public static string ExpanMenu(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains(HttpContext.Current.Request.Url.AbsolutePath)
                )
            {
                style = stylevalue;
            }
            return style;
        }
        public static string ExpanUsers(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains("ManageUsers/Index")
                || weburl.Contains("ManageUserRights/Index")
                )
                style = stylevalue;
            return style;
        }

        public static string ExpanLocations(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains("ManageLocations/Index")
                )
                style = stylevalue;
            return style;
        }

        public static string ExpanOrganization(string weburl)
        {
            const string stylevalue = "active";
            string style = string.Empty;
            if (weburl.Contains("ManageOrganization/Index")
                )
                style = stylevalue;
            return style;
        }


        public static string SendWhatsAppMassage(string phone = "", string msge = "")
        {
            string apiUrl = "https://panel.freesms.pk/api/send/whatsapp";
            string apiKey = ConfigurationManager.AppSettings["FreeSMSSecret"].ToString(); // your API secret from (Tools -> API Keys) page
            string accountId = ConfigurationManager.AppSettings["FreeSMSUniqueAccountID"].ToString();
            string recipient = phone;
            string message = msge;

            var client = new RestClient(apiUrl);
            var request = new RestRequest(Method.POST);

            request.AddParameter("secret", apiKey);
            request.AddParameter("account", accountId);
            request.AddParameter("recipient", recipient);
            request.AddParameter("type", "text");
            request.AddParameter("message", message);

            IRestResponse response = client.Execute(request);

            if (response.IsSuccessful)
            {
                var result = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.Content);

                return "1";
            }
            else
            {
                
                return "0";
            }


        }


    }
}
