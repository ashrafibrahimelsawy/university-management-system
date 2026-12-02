using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UNIVIRSTY_SYSTEM.models
{
    internal class user 
    {
        public string username { get; set; }
        public string password { get; set; }
        public user(string uname, string pass)
        {
            username = uname;
            password = pass;
        }
    }
}
