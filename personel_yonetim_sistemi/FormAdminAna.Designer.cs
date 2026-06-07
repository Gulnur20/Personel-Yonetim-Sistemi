namespace personel_yonetim_sistemi
{
    partial class FormAdminAna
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
            label1 = new Label();
            txtBoxAdminANAsifre = new TextBox();
            txtBoxAdminANAKullanıcıadı = new TextBox();
            label2 = new Label();
            label3 = new Label();
            BTNekleAdminANA = new Button();
            label4 = new Label();
            BTNIKanacikis = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(350, 165);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 0;
            // 
            // txtBoxAdminANAsifre
            // 
            txtBoxAdminANAsifre.Location = new Point(350, 278);
            txtBoxAdminANAsifre.Name = "txtBoxAdminANAsifre";
            txtBoxAdminANAsifre.Size = new Size(125, 27);
            txtBoxAdminANAsifre.TabIndex = 12;
            // 
            // txtBoxAdminANAKullanıcıadı
            // 
            txtBoxAdminANAKullanıcıadı.Location = new Point(350, 229);
            txtBoxAdminANAKullanıcıadı.Name = "txtBoxAdminANAKullanıcıadı";
            txtBoxAdminANAKullanıcıadı.Size = new Size(125, 27);
            txtBoxAdminANAKullanıcıadı.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(262, 278);
            label2.Name = "label2";
            label2.Size = new Size(59, 22);
            label2.TabIndex = 10;
            label2.Text = "Şifre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(193, 229);
            label3.Name = "label3";
            label3.Size = new Size(128, 22);
            label3.TabIndex = 9;
            label3.Text = "Kullanıcı Adı:";
            // 
            // BTNekleAdminANA
            // 
            BTNekleAdminANA.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNekleAdminANA.Location = new Point(350, 324);
            BTNekleAdminANA.Name = "BTNekleAdminANA";
            BTNekleAdminANA.Size = new Size(114, 34);
            BTNekleAdminANA.TabIndex = 13;
            BTNekleAdminANA.Text = "EKLE";
            BTNekleAdminANA.UseVisualStyleBackColor = true;
            BTNekleAdminANA.Click += BTNekleAdminANA_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.Font = new Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(160, 131);
            label4.Name = "label4";
            label4.Size = new Size(416, 34);
            label4.TabIndex = 14;
            label4.Text = "PERSONEL EKLEME SAYFASI";
            // 
            // BTNIKanacikis
            // 
            BTNIKanacikis.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNIKanacikis.ForeColor = Color.Maroon;
            BTNIKanacikis.Location = new Point(366, 378);
            BTNIKanacikis.Name = "BTNIKanacikis";
            BTNIKanacikis.Size = new Size(86, 34);
            BTNIKanacikis.TabIndex = 15;
            BTNIKanacikis.Text = "ÇIKIŞ";
            BTNIKanacikis.UseVisualStyleBackColor = true;
            BTNIKanacikis.Click += BTNIKanacikis_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum;
            pictureBox1.Location = new Point(-63, -4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(814, 584);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // FormAdminAna
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(729, 579);
            Controls.Add(BTNIKanacikis);
            Controls.Add(label4);
            Controls.Add(BTNekleAdminANA);
            Controls.Add(txtBoxAdminANAsifre);
            Controls.Add(txtBoxAdminANAKullanıcıadı);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormAdminAna";
            Text = "FormAdminAna";
            Load += FormAdminAna_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtBoxAdminANAsifre;
        private TextBox txtBoxAdminANAKullanıcıadı;
        private Label label2;
        private Label label3;
        private Button BTNekleAdminANA;
        private Label label4;
        private Button BTNIKanacikis;
        private PictureBox pictureBox1;
    }
}