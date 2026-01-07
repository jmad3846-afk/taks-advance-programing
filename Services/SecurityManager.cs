using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wherer_house_managment_system.Services
{
    public sealed class SecurityManager
    {
        public static bool Login(string user, string pass) => user == "admin" && pass == "admin";
    }
}
