namespace personel_yonetim_sistemi
{
    partial class FormAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAdminGiris = new Button();
            txtBoxAdminsifre = new TextBox();
            txtBoxAdminKullanıcıadı = new TextBox();
            label2 = new Label();
            label1 = new Label();
            BTNAdmincikis = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnAdminGiris
            // 
            btnAdminGiris.Location = new Point(297, 315);
            btnAdminGiris.Name = "btnAdminGiris";
            btnAdminGiris.Size = new Size(119, 41);
            btnAdminGiris.TabIndex = 9;
            btnAdminGiris.Text = "GİRİŞ";
            btnAdminGiris.UseVisualStyleBackColor = true;
            btnAdminGiris.Click += btnAdminGiris_Click;
            // 
            // txtBoxAdminsifre
            // 
            txtBoxAdminsifre.Location = new Point(365, 229);
            txtBoxAdminsifre.Name = "txtBoxAdminsifre";
            txtBoxAdminsifre.Size = new Size(149, 27);
            txtBoxAdminsifre.TabIndex = 8;
            // 
            // txtBoxAdminKullanıcıadı
            // 
            txtBoxAdminKullanıcıadı.Location = new Point(365, 180);
            txtBoxAdminKullanıcıadı.Name = "txtBoxAdminKullanıcıadı";
            txtBoxAdminKullanıcıadı.Size = new Size(149, 27);
            txtBoxAdminKullanıcıadı.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(277, 229);
            label2.Name = "label2";
            label2.Size = new Size(59, 22);
            label2.TabIndex = 6;
            label2.Text = "Şifre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(208, 180);
            label1.Name = "label1";
            label1.Size = new Size(128, 22);
            label1.TabIndex = 5;
            label1.Text = "Kullanıcı Adı:";
            // 
            // BTNAdmincikis
            // 
            BTNAdmincikis.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNAdmincikis.ForeColor = Color.Maroon;
            BTNAdmincikis.Location = new Point(308, 381);
            BTNAdmincikis.Name = "BTNAdmincikis";
            BTNAdmincikis.Size = new Size(98, 41);
            BTNAdmincikis.TabIndex = 12;
            BTNAdmincikis.Text = "ÇIKIŞ";
            BTNAdmincikis.UseVisualStyleBackColor = true;
            BTNAdmincikis.Click += BTNAdmincikis_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum_2;
            pictureBox1.Location = new Point(-3, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(749, 571);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(744, 566);
            Controls.Add(BTNAdmincikis);
            Controls.Add(btnAdminGiris);
            Controls.Add(txtBoxAdminsifre);
            Controls.Add(txtBoxAdminKullanıcıadı);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormAdmin";
            Text = "Admin";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdminGiris;
        private TextBox txtBoxAdminsifre;
        private TextBox txtBoxAdminKullanıcıadı;
        private Label label2;
        private Label label1;
        private Button BTNAdmincikis;
        private PictureBox pictureBox1;
    }
}