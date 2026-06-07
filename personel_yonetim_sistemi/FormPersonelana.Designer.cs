namespace personel_yonetim_sistemi
{
    partial class FormPersonelana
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
            BTNPersonelAna = new Button();
            label5 = new Label();
            lstBoxPersonelAna = new ListBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BTNPersonelAna
            // 
            BTNPersonelAna.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNPersonelAna.ForeColor = Color.Maroon;
            BTNPersonelAna.Location = new Point(284, 337);
            BTNPersonelAna.Name = "BTNPersonelAna";
            BTNPersonelAna.Size = new Size(86, 31);
            BTNPersonelAna.TabIndex = 10;
            BTNPersonelAna.Text = "ÇIKIŞ";
            BTNPersonelAna.UseVisualStyleBackColor = true;
            BTNPersonelAna.Click += BTNPersonelAna_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ButtonHighlight;
            label5.Font = new Font("Candara", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(136, 61);
            label5.Name = "label5";
            label5.Size = new Size(375, 41);
            label5.TabIndex = 13;
            label5.Text = "PERSONEL ANA SAYFASI";
            // 
            // lstBoxPersonelAna
            // 
            lstBoxPersonelAna.FormattingEnabled = true;
            lstBoxPersonelAna.Location = new Point(182, 177);
            lstBoxPersonelAna.Name = "lstBoxPersonelAna";
            lstBoxPersonelAna.Size = new Size(298, 124);
            lstBoxPersonelAna.TabIndex = 14;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum;
            pictureBox1.Location = new Point(-7, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(655, 565);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // FormPersonelana
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(636, 527);
            Controls.Add(lstBoxPersonelAna);
            Controls.Add(label5);
            Controls.Add(BTNPersonelAna);
            Controls.Add(pictureBox1);
            Name = "FormPersonelana";
            Text = "FormPersonelana";
            Load += FormPersonelana_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button BTNPersonelAna;
        private Label label5;
        private ListBox lstBoxPersonelAna;
        private PictureBox pictureBox1;
    }
}