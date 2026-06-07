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
    public partial class FormPersonel : Form
    {
        public FormPersonel()
        {
            InitializeComponent();
        }

        private void btnPrsnlgiris_Click(object sender, EventArgs e)
        {
            if (txtBoxPrsnlKullancıAdı.Text == "Gülnur" && txtBoxPrsnlSifre.Text == 12345.ToString())
                new FormPersonelana().Show();
            else
                MessageBox.Show("HATALI GİRİŞ");
        }

        private void BTNPersoneLcikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();

        }

        private void FormPersonel_Load(object sender, EventArgs e)
        {
           
        }
    }
}
