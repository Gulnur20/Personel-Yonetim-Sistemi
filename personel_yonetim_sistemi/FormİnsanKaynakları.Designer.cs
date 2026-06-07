namespace personel_yonetim_sistemi
{
    partial class FormİnsanKaynakları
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
            label2 = new Label();
            txtBoxIKkullanıcıadı = new TextBox();
            txtBoxIKsifre = new TextBox();
            btnIKGiris = new Button();
            BTNIKcikis = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(129, 185);
            label1.Name = "label1";
            label1.Size = new Size(128, 22);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(198, 234);
            label2.Name = "label2";
            label2.Size = new Size(59, 22);
            label2.TabIndex = 1;
            label2.Text = "Şifre:";
            // 
            // txtBoxIKkullanıcıadı
            // 
            txtBoxIKkullanıcıadı.Location = new Point(286, 185);
            txtBoxIKkullanıcıadı.Name = "txtBoxIKkullanıcıadı";
            txtBoxIKkullanıcıadı.Size = new Size(125, 27);
            txtBoxIKkullanıcıadı.TabIndex = 2;
            // 
            // txtBoxIKsifre
            // 
            txtBoxIKsifre.Location = new Point(286, 234);
            txtBoxIKsifre.Name = "txtBoxIKsifre";
            txtBoxIKsifre.Size = new Size(125, 27);
            txtBoxIKsifre.TabIndex = 3;
            // 
            // btnIKGiris
            // 
            btnIKGiris.Location = new Point(231, 283);
            btnIKGiris.Name = "btnIKGiris";
            btnIKGiris.Size = new Size(108, 38);
            btnIKGiris.TabIndex = 4;
            btnIKGiris.Text = "GİRİŞ";
            btnIKGiris.UseVisualStyleBackColor = true;
            btnIKGiris.Click += btnIKGiris_Click;
            // 
            // BTNIKcikis
            // 
            BTNIKcikis.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNIKcikis.ForeColor = Color.Maroon;
            BTNIKcikis.Location = new Point(240, 337);
            BTNIKcikis.Name = "BTNIKcikis";
            BTNIKcikis.Size = new Size(87, 32);
            BTNIKcikis.TabIndex = 12;
            BTNIKcikis.Text = "ÇIKIŞ";
            BTNIKcikis.UseVisualStyleBackColor = true;
            BTNIKcikis.Click += BTNIKcikis_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum_2;
            pictureBox1.Location = new Point(1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(580, 516);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // FormİnsanKaynakları
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(581, 513);
            Controls.Add(BTNIKcikis);
            Controls.Add(btnIKGiris);
            Controls.Add(txtBoxIKsifre);
            Controls.Add(txtBoxIKkullanıcıadı);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormİnsanKaynakları";
            Text = "İnsan Kaynakları Girişi";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtBoxIKkullanıcıadı;
        private TextBox txtBoxIKsifre;
        private Button btnIKGiris;
        private Button BTNIKcikis;
        private PictureBox pictureBox1;
    }
}