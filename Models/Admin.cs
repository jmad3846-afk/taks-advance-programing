using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wherer_house_managment_system.Models
{
    public class Admin : User
    {
        public bool CanManageUsers { get; set; } = true;
    }
}
