namespace personel_yonetim_sistemi
{
    partial class FormKullanıcıGirisi
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnPersonel = new Button();
            btnİK = new Button();
            btnAdmin = new Button();
            btncikis = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnPersonel
            // 
            btnPersonel.Location = new Point(263, 136);
            btnPersonel.Name = "btnPersonel";
            btnPersonel.Size = new Size(295, 84);
            btnPersonel.TabIndex = 0;
            btnPersonel.Text = "PERSONEL";
            btnPersonel.UseVisualStyleBackColor = true;
            btnPersonel.Click += btnPersonel_Click;
            // 
            // btnİK
            // 
            btnİK.Location = new Point(263, 235);
            btnİK.Name = "btnİK";
            btnİK.Size = new Size(295, 84);
            btnİK.TabIndex = 1;
            btnİK.Text = "İNSAN KAYNAKLARI";
            btnİK.UseVisualStyleBackColor = true;
            btnİK.Click += btnİK_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.Location = new Point(263, 334);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(295, 84);
            btnAdmin.TabIndex = 2;
            btnAdmin.Text = "ADMİN";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btncikis
            // 
            btncikis.Location = new Point(263, 435);
            btncikis.Name = "btncikis";
            btncikis.Size = new Size(295, 84);
            btncikis.TabIndex = 3;
            btncikis.Text = "ÇIKIŞ";
            btncikis.UseVisualStyleBackColor = true;
            btncikis.Click += btncikis_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(862, 650);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // o
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(853, 646);
            Controls.Add(btncikis);
            Controls.Add(btnAdmin);
            Controls.Add(btnİK);
            Controls.Add(btnPersonel);
            Controls.Add(pictureBox1);
            Name = "o";
            Text = "Kullanıcı Girişi";
            Load += o_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnPersonel;
        private Button btnİK;
        private Button btnAdmin;
        private Button btncikis;
        private PictureBox pictureBox1;
    }
}
