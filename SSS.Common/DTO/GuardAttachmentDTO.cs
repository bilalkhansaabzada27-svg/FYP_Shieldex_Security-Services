using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SSS.Common.DTO
{
    public class GuardAttachmentDTO
    {
        public int ID { get; set; }
        public string AttachedFileTitle { get; set; }
        public HttpPostedFileBase AttachedFile { get; set; }
        public string  Photo { get; set; }
        public string AttachedComments { get; set; }
    }
}
