using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class GuardEducationDTO
    {
        public int ID { get; set; }
        public string Institute { get; set; }
        public string CompletionYear { get; set; }
        public string Degree { get; set; }
    }
}
