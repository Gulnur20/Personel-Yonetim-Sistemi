using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personel_yonetim_sistemi
{
    public class Admin:Person
    {
        public override string Rol()
        {
            return "Admin";
        }
    }
}
