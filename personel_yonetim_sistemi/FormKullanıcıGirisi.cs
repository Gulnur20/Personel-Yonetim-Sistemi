namespace personel_yonetim_sistemi
{
    public partial class FormKullanýcýGirisi : Form
    {
        public FormKullanýcýGirisi()
        {
            InitializeComponent();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            new FormPersonel().Show();
        }

        private void btnÝK_Click(object sender, EventArgs e)
        {
            new FormÝnsanKaynaklarý().Show();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            new FormAdmin().Show();
        }

        private void btncikis_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ÇIKIÞ YAPILIYOR");
        }

        private void o_Load(object sender, EventArgs e)
        {

        }
    }
}
