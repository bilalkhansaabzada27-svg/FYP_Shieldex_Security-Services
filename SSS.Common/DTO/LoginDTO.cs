 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class LoginDTO
    {
        public string location { get; set; }
        public string browser { get; set; }
        public string os { get; set; }

        public string txtlat { get; set; }
        public string txtlon { get; set; } 
        [Required(ErrorMessage = "This field is required.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "This field is required.")]
        public string Password { get; set; }

        public string ForgotEmail { get; set; }
        public int Organization_ID { get; set; }
        public int Branch_ID { get; set; }
    }
}
