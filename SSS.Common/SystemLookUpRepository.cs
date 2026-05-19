using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.Common.DTO;

namespace SSS.Common
{
    public class SystemLookUpRepository
    {
        public List<CommonDTO> GetGender()
        {
            List<CommonDTO> genderList = new List<CommonDTO>();

            genderList.Add(new CommonDTO
            {
                Title = "NA"
            });
            genderList.Add(new CommonDTO
            {
                Title = "Male"
            });
            genderList.Add(new CommonDTO
            {
                Title = "Female"
            });
            return genderList;
        }
        public List<CommonDTO> GetReligionList(int countryid)
        {
            List<CommonDTO> religionList = new List<CommonDTO>();

            if (countryid==Convert.ToInt32(EnumCountry.Pakistan))
            {
                religionList.Add(new CommonDTO
                {
                    Title = "Muslim"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Chiristian"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Sikh"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Hindu"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Ahmadi"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Qadiani"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Others"
                });
            }
            else
            {
                religionList.Add(new CommonDTO
                {
                    Title = "White"
                });
                religionList.Add(new CommonDTO
                {
                    Title = "Black/African/American"
                });

             
                religionList.Add(new CommonDTO
                {
                    Title = "Hispanic/Latino"
                });

                religionList.Add(new CommonDTO
                {
                    Title = "Asian"
                });

                religionList.Add(new CommonDTO
                {
                    Title = "American Indian/Alaska Native"
                });
            }
            
            return religionList;
        }
        public List<CommonDTO> GetFeedbackList()
        {
            List<CommonDTO> feedbackList = new List<CommonDTO>();
            feedbackList.Add(new CommonDTO
            {
                Title = "Un-Satisfactory"
            });
            feedbackList.Add(new CommonDTO
            {
                Title = "Satisfactory"
            });
            feedbackList.Add(new CommonDTO
            {
                Title = "Good"
            });
            feedbackList.Add(new CommonDTO
            {
                Title = "Excellent"
            });
            return feedbackList;
        }
        public List<CommonDTO> GetTaxList()
        {
            List<CommonDTO> taxList = new List<CommonDTO>();
            taxList.Add(new CommonDTO
            {
                Title = "USD"
            });
            //taxList.Add(new CommonDTO
            //{
            //    Title = "PKR"
            //});
            //taxList.Add(new CommonDTO
            //{
            //    Title = "%"
            //});
            
            return taxList;
        }
        public List<CommonDTO> TransType()
        {
            List<CommonDTO> trans = new List<CommonDTO>();
            trans.Add(new CommonDTO
            {
                Title = "Dr"
            });
            trans.Add(new CommonDTO
            {
                Title = "Cr"
            });

            return trans;
        }
        public IEnumerable<CommonDTO> GetClassLevel()
        {
            List<CommonDTO> list = new List<CommonDTO>();
            CommonDTO obj = new CommonDTO();

            obj.Title = "ASSESTS";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "LIABILITY";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "CAPITAL";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "REVENUE";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "EXPENSE";
            list.Add(obj);

            return list;
        }
        public IEnumerable<CommonDTO> GetAccountLevel()
        {
            List<CommonDTO> list = new List<CommonDTO>();
            CommonDTO obj = new CommonDTO();

            obj.Title = "1";
            obj.Id = 1;
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "2";
            obj.Id = 2;
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "3";
            obj.Id = 3;
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "4";
            obj.Id = 4;
            list.Add(obj);
            return list;


        }

        public IEnumerable<CommonDTO> GetDayName()
        {
            List<CommonDTO> list = new List<CommonDTO>();
            CommonDTO obj = new CommonDTO();

            obj.Title = "Monday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Tuesday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Wednesday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Thursday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Friday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Saturday";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Sunday";
            list.Add(obj);
            return list;
        }

        public IEnumerable<CommonDTO> GetPeriodName()
        {
            List<CommonDTO> list = new List<CommonDTO>();
            CommonDTO obj = new CommonDTO();

            obj.Title = "Weekly";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Bi-Weekly";
            list.Add(obj);
            return list;
        }

        public IEnumerable<CommonDTO> GetMonthName()
        {
            List<CommonDTO> list = new List<CommonDTO>();
            CommonDTO obj = new CommonDTO();

            obj.Title = "Jan";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Feb";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Mar";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Apr";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "May";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Jun";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Jul";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Aug";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Sep";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Oct";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Nov";
            list.Add(obj);
            obj = new CommonDTO();
            obj.Title = "Dec";
            list.Add(obj);
            return list;
        }
    }
}
