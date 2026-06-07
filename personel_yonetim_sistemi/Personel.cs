using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace personel_yonetim_sistemi
{

    public class Personel :Person
    {
        public int KalanIzin { get; set; } = 14;
        public override string Rol()
        {
            return "Personel";
        }

        public List<Izin> Izinler { get; set; } = new List<Izin>();
        public void IzinEkle(int gun)
        {
            if (gun > KalanIzin)
                MessageBox.Show("Yetersiz izin hakkı");

            KalanIzin -= gun;
        }

    }
}
