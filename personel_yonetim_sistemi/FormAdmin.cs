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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void btnAdminGiris_Click(object sender, EventArgs e)
        {
            if (txtBoxAdminKullanıcıadı.Text == "Gülnur" && txtBoxAdminsifre.Text == 1234567.ToString())
                new FormAdminAna().Show();
            else
                MessageBox.Show("HATALI GİRİŞ");



        }

        private void BTNAdmincikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();
        }
    }
}
