using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Models
{
    public class LoginDto
    {
        // Dùng Username theo API của bạn
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
