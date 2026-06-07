using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personel_yonetim_sistemi
{
    public abstract class Person
    {
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public abstract string Rol();
        public override string ToString()
        { return KullaniciAdi + " " + Sifre; }
            
       
        

    }
}
