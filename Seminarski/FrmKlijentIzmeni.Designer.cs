namespace KorisnickiInterfejs
{
    partial class FrmKlijentIzmeni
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
            btnIzaberi = new Button();
            dgvKlijenti = new DataGridView();
            label1 = new Label();
            btnNazad = new Button();
            btnObrisi = new Button();
            btnPretrazi = new Button();
            txtPretrazi = new TextBox();
            btnPonisti = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKlijenti).BeginInit();
            SuspendLayout();
            // 
            // btnIzaberi
            // 
            btnIzaberi.BackColor = Color.FromArgb(255, 255, 128);
            btnIzaberi.Location = new Point(502, 343);
            btnIzaberi.Name = "btnIzaberi";
            btnIzaberi.Size = new Size(108, 23);
            btnIzaberi.TabIndex = 0;
            btnIzaberi.Text = "Promeni";
            btnIzaberi.UseVisualStyleBackColor = false;
            btnIzaberi.Click += btnIzaberi_Click;
            // 
            // dgvKlijenti
            // 
            dgvKlijenti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKlijenti.Location = new Point(119, 92);
            dgvKlijenti.Name = "dgvKlijenti";
            dgvKlijenti.Size = new Size(510, 222);
            dgvKlijenti.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(257, 30);
            label1.Name = "label1";
            label1.Size = new Size(196, 15);
            label1.TabIndex = 2;
            label1.Text = "TRENUTNI KLIJENTI U SISTEMU";
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(119, 343);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 3;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.FromArgb(255, 128, 128);
            btnObrisi.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnObrisi.Location = new Point(378, 343);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 4;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnPretrazi
            // 
            btnPretrazi.Location = new Point(378, 63);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(75, 23);
            btnPretrazi.TabIndex = 5;
            btnPretrazi.Text = "Pretrazi";
            btnPretrazi.UseVisualStyleBackColor = true;
            btnPretrazi.Click += btnPretrazi_Click;
            // 
            // txtPretrazi
            // 
            txtPretrazi.Location = new Point(119, 63);
            txtPretrazi.Name = "txtPretrazi";
            txtPretrazi.Size = new Size(242, 23);
            txtPretrazi.TabIndex = 6;
            // 
            // btnPonisti
            // 
            btnPonisti.Location = new Point(459, 63);
            btnPonisti.Name = "btnPonisti";
            btnPonisti.Size = new Size(75, 23);
            btnPonisti.TabIndex = 7;
            btnPonisti.Text = "Ponisti";
            btnPonisti.UseVisualStyleBackColor = true;
            btnPonisti.Click += btnPonisti_Click;
            // 
            // FrmKlijentIzmeni
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPonisti);
            Controls.Add(txtPretrazi);
            Controls.Add(btnPretrazi);
            Controls.Add(btnObrisi);
            Controls.Add(btnNazad);
            Controls.Add(label1);
            Controls.Add(dgvKlijenti);
            Controls.Add(btnIzaberi);
            Name = "FrmKlijentIzmeni";
            Text = "FrmKlijentIzmeni";
            ((System.ComponentModel.ISupportInitialize)dgvKlijenti).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIzaberi;
        public DataGridView dgvKlijenti;
        private Label label1;
        private Button btnNazad;
        private Button btnObrisi;
        private Button btnPretrazi;
        private TextBox txtPretrazi;
        private Button btnPonisti;
    }
}