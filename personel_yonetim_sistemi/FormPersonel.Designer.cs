namespace personel_yonetim_sistemi
{
    partial class FormPersonel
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
            txtBoxPrsnlKullancıAdı = new TextBox();
            txtBoxPrsnlSifre = new TextBox();
            btnPrsnlgiris = new Button();
            BTNPersoneLcikis = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(119, 159);
            label1.Name = "label1";
            label1.Size = new Size(128, 22);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ButtonHighlight;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(188, 215);
            label2.Name = "label2";
            label2.Size = new Size(59, 22);
            label2.TabIndex = 1;
            label2.Text = "Şifre:";
            // 
            // txtBoxPrsnlKullancıAdı
            // 
            txtBoxPrsnlKullancıAdı.Location = new Point(268, 158);
            txtBoxPrsnlKullancıAdı.Name = "txtBoxPrsnlKullancıAdı";
            txtBoxPrsnlKullancıAdı.Size = new Size(136, 27);
            txtBoxPrsnlKullancıAdı.TabIndex = 2;
            // 
            // txtBoxPrsnlSifre
            // 
            txtBoxPrsnlSifre.Location = new Point(268, 214);
            txtBoxPrsnlSifre.Name = "txtBoxPrsnlSifre";
            txtBoxPrsnlSifre.Size = new Size(136, 27);
            txtBoxPrsnlSifre.TabIndex = 3;
            // 
            // btnPrsnlgiris
            // 
            btnPrsnlgiris.Location = new Point(268, 267);
            btnPrsnlgiris.Name = "btnPrsnlgiris";
            btnPrsnlgiris.Size = new Size(116, 40);
            btnPrsnlgiris.TabIndex = 4;
            btnPrsnlgiris.Text = "GİRİŞ";
            btnPrsnlgiris.UseVisualStyleBackColor = true;
            btnPrsnlgiris.Click += btnPrsnlgiris_Click;
            // 
            // BTNPersoneLcikis
            // 
            BTNPersoneLcikis.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNPersoneLcikis.ForeColor = Color.Maroon;
            BTNPersoneLcikis.Location = new Point(279, 336);
            BTNPersoneLcikis.Name = "BTNPersoneLcikis";
            BTNPersoneLcikis.Size = new Size(94, 36);
            BTNPersoneLcikis.TabIndex = 11;
            BTNPersoneLcikis.Text = "ÇIKIŞ";
            BTNPersoneLcikis.UseVisualStyleBackColor = true;
            BTNPersoneLcikis.Click += BTNPersoneLcikis_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum_2;
            pictureBox1.Location = new Point(-6, -5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(612, 503);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // FormPersonel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(590, 489);
            Controls.Add(BTNPersoneLcikis);
            Controls.Add(btnPrsnlgiris);
            Controls.Add(txtBoxPrsnlSifre);
            Controls.Add(txtBoxPrsnlKullancıAdı);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormPersonel";
            Text = "Personel Girişi";
            Load += FormPersonel_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtBoxPrsnlKullancıAdı;
        private TextBox txtBoxPrsnlSifre;
        private Button btnPrsnlgiris;
        private Button BTNPersoneLcikis;
        private PictureBox pictureBox1;
    }
}