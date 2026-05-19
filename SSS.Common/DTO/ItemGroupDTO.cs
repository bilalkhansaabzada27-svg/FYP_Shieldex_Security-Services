using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common.DTO
{
    public class ItemGroupDTO
    {
        public int ItemGroup_ID { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string GroupTitle { get; set; }
        [Required(ErrorMessage = "This field is required.")]
        public string Description { get; set; }
    }
}
