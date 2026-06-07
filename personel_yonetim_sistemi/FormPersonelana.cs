using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace personel_yonetim_sistemi
{
    public partial class FormPersonelana : Form
    {
        public FormPersonelana()
        {
            InitializeComponent();
        }

        private void BTNPersonelAna_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();   
        }

        private void FormPersonelana_Load(object sender, EventArgs e)
        {
            lstBoxPersonelAna.Items.Clear();

            foreach (Izin izin in PersonelListe.Izinler)
            {
                if (izin.personel == PersonelListe.AktifKullanici)
                {
                    lstBoxPersonelAna.Items.Add(izin);
                }
            }
        }
    }
}
