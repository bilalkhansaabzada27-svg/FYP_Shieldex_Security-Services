using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSS.Common
{
    public class ApiResponse
    {
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; }
        public object Content { get; set; }

    }
}
