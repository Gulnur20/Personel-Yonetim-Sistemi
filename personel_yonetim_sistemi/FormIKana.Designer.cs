namespace personel_yonetim_sistemi
{
    partial class FormIKana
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
            comboBoxIKANA = new ComboBox();
            btnIKANAekle = new Button();
            label2 = new Label();
            label3 = new Label();
            BTNIKanacikis = new Button();
            txtBoxIKANA = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Candara", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(184, 107);
            label1.Name = "label1";
            label1.Size = new Size(330, 41);
            label1.TabIndex = 0;
            label1.Text = "İZİN EKLEME SİSTEMİ";
            // 
            // comboBoxIKANA
            // 
            comboBoxIKANA.FormattingEnabled = true;
            comboBoxIKANA.Location = new Point(330, 231);
            comboBoxIKANA.Name = "comboBoxIKANA";
            comboBoxIKANA.Size = new Size(151, 28);
            comboBoxIKANA.TabIndex = 1;
            // 
            // btnIKANAekle
            // 
            btnIKANAekle.Location = new Point(284, 320);
            btnIKANAekle.Name = "btnIKANAekle";
            btnIKANAekle.Size = new Size(105, 36);
            btnIKANAekle.TabIndex = 3;
            btnIKANAekle.Text = "EKLE";
            btnIKANAekle.UseVisualStyleBackColor = true;
            btnIKANAekle.Click += btnIKANAekle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(221, 276);
            label2.Name = "label2";
            label2.Size = new Size(103, 22);
            label2.TabIndex = 7;
            label2.Text = "Gün Sayısı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(235, 237);
            label3.Name = "label3";
            label3.Size = new Size(89, 22);
            label3.TabIndex = 8;
            label3.Text = "Personel";
            // 
            // BTNIKanacikis
            // 
            BTNIKanacikis.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            BTNIKanacikis.ForeColor = Color.Maroon;
            BTNIKanacikis.Location = new Point(284, 374);
            BTNIKanacikis.Name = "BTNIKanacikis";
            BTNIKanacikis.Size = new Size(97, 34);
            BTNIKanacikis.TabIndex = 9;
            BTNIKanacikis.Text = "ÇIKIŞ";
            BTNIKanacikis.UseVisualStyleBackColor = true;
            BTNIKanacikis.Click += BTNIKanacikis_Click;
            // 
            // txtBoxIKANA
            // 
            txtBoxIKANA.Location = new Point(330, 271);
            txtBoxIKANA.Name = "txtBoxIKANA";
            txtBoxIKANA.Size = new Size(125, 27);
            txtBoxIKANA.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yeşil_Damlalar_Temel_Sade_Sunum;
            pictureBox1.Location = new Point(-1, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(707, 545);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // FormIKana
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(693, 540);
            Controls.Add(txtBoxIKANA);
            Controls.Add(BTNIKanacikis);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnIKANAekle);
            Controls.Add(comboBoxIKANA);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormIKana";
            Text = "FormIKana";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxIKANA;
        private Button btnIKANAekle;
        private Label label2;
        private Label label3;
        private Button BTNIKanacikis;
        private TextBox txtBoxIKANA;
        private PictureBox pictureBox1;
    }
}