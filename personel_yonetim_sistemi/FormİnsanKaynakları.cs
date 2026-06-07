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
    public partial class FormİnsanKaynakları : Form
    {
        public FormİnsanKaynakları()
        {
            InitializeComponent();
        }

        private void btnIKGiris_Click(object sender, EventArgs e)
        {
            if (txtBoxIKkullanıcıadı.Text == "Gülnur" && txtBoxIKsifre.Text == 123456.ToString())
                new FormIKana().Show();
            else
                MessageBox.Show("HATALI GİRİŞ");

        }

        private void BTNIKcikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();
        }
    }
}
