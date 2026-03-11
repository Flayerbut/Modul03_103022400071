namespace Modul03_103022400071
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textNilaiAwal = new TextBox();
            textHasil = new TextBox();
            cmbSatuanAwal = new ComboBox();
            cmbSatuanAkhir = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 54);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 0;
            label1.Text = "Satuan Awal";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(289, 54);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 1;
            label2.Text = "Nilai Awal";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 191);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 2;
            label3.Text = "Satuan Akhir";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(289, 191);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 3;
            label4.Text = "Nilai Akhir";
            // 
            // textNilaiAwal
            // 
            textNilaiAwal.Location = new Point(289, 77);
            textNilaiAwal.Name = "textNilaiAwal";
            textNilaiAwal.Size = new Size(125, 27);
            textNilaiAwal.TabIndex = 4;
            // 
            // textHasil
            // 
            textHasil.Location = new Point(289, 214);
            textHasil.Name = "textHasil";
            textHasil.Size = new Size(125, 27);
            textHasil.TabIndex = 5;
            textHasil.TextChanged += textBox2_TextChanged;
            // 
            // cmbSatuanAwal
            // 
            cmbSatuanAwal.FormattingEnabled = true;
            cmbSatuanAwal.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cmbSatuanAwal.Location = new Point(59, 77);
            cmbSatuanAwal.Name = "cmbSatuanAwal";
            cmbSatuanAwal.Size = new Size(151, 28);
            cmbSatuanAwal.TabIndex = 6;
            // 
            // cmbSatuanAkhir
            // 
            cmbSatuanAkhir.FormattingEnabled = true;
            cmbSatuanAkhir.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cmbSatuanAkhir.Location = new Point(59, 214);
            cmbSatuanAkhir.Name = "cmbSatuanAkhir";
            cmbSatuanAkhir.Size = new Size(151, 28);
            cmbSatuanAkhir.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbSatuanAkhir);
            Controls.Add(cmbSatuanAwal);
            Controls.Add(textHasil);
            Controls.Add(textNilaiAwal);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textNilaiAwal;
        private TextBox textHasil;
        private ComboBox cmbSatuanAwal;
        private ComboBox cmbSatuanAkhir;
    }
}
