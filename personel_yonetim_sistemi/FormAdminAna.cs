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
    public partial class FormAdminAna : Form
    {
        public FormAdminAna()
        {
            InitializeComponent();
        }

        private void BTNekleAdminANA_Click(object sender, EventArgs e)
        {
            Personel p = new Personel
            {

                KullaniciAdi = txtBoxAdminANAKullanıcıadı.Text,
                Sifre = txtBoxAdminANAsifre.Text,
            };

            PersonelListe.Personeller.Add(p);

            MessageBox.Show("Personel eklendi");

        }

        private void BTNIKanacikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();
        }

        private void FormAdminAna_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
