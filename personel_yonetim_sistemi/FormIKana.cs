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
    public partial class FormIKana : Form
    {
        public FormIKana()
        {
            InitializeComponent();
            PersonelleriYukle();
        }

        private void PersonelleriYukle()
        {
            comboBoxIKANA.Items.Clear();

            foreach (Person p in PersonelListe.Personeller)
            {
                comboBoxIKANA.Items.Add(p);
            }
        }





        private void btnIKANAekle_Click(object sender, EventArgs e)
        {
            if (comboBoxIKANA.SelectedItem == null)
            {
                MessageBox.Show("Lütfen personel seçin");
                return;
            }

            Izin yeniIzin = new Izin();


            Person secilenPersonel = (Person)comboBoxIKANA.SelectedItem;
            yeniIzin.Gun = Convert.ToInt32(comboBoxIKANA.SelectedItem);
            PersonelListe.Izinler.Add(yeniIzin);
            Oturum.AktifPersonel.Izinler.Add(yeniIzin);
            MessageBox.Show("İzin eklendi");
            
        }

        private void BTNIKanacikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIŞ YAPILIYOR");
            new FormKullanıcıGirisi().Show();
        }
    }
}
