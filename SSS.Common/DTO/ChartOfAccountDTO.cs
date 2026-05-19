using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ChartOfAccountDTO
    {


        public int? AccountLevelTest { get; set; }
        public int ProfileID { get; set; }
        public int AccountID { get; set; }
        public string Account_Code { get; set; }
        public string Account_CodeNew { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string Account_Name { get; set; }
        [Required(ErrorMessage = "This field cannot be blank.")]
        public string Account_Class { get; set; }
        public int? AccountGroupids { get; set; }
        public string Account_Type { get; set; }
        public int AccountLevel { get; set; }
        public Nullable<int> BS_Note_ID { get; set; }
        public Nullable<int> PL_Note_ID { get; set; }
        public Nullable<int> Parent_Account_ID { get; set; }
        public int? AccountGroupID { get; set; }
    }
}
