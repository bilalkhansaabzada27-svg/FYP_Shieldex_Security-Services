using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSS.EF;
using System.ComponentModel.DataAnnotations;

namespace SSS.Common
{
    public class UserRightsViewModel
    {
        [Required(ErrorMessage = "This field is required.")]
        public int UserProfile_ID { get; set; }
        public IEnumerable<SubMenu> SubMenu { get; set; }
        public IEnumerable<ManyMenuEditUserID_Result> menu { get; set; }
        public string chkbox { get; set; }
    }
}
