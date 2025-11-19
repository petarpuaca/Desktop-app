namespace KorisnickiInterfejs
{
    partial class FrmKreirajUgovor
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
            txtDatum = new TextBox();
            cmbZaposleni = new ComboBox();
            label3 = new Label();
            cmbKlijent = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            txtUkupanIznos = new TextBox();
            txtUkupanBrojDana = new TextBox();
            dgvStavke = new DataGridView();
            label6 = new Label();
            label7 = new Label();
            cmbVozilo = new ComboBox();
            label8 = new Label();
            txtCenaPoDanu = new TextBox();
            txtIznosZaVozilo = new TextBox();
            label9 = new Label();
            btnUbaciVozilo = new Button();
            btnSacuvaj = new Button();
            btnNazad = new Button();
            label10 = new Label();
            txtBrojDana = new TextBox();
            btnIzbaci = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStavke).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 46);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Datum izdavanja";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 85);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "Zaposleni";
            // 
            // txtDatum
            // 
            txtDatum.Location = new Point(194, 38);
            txtDatum.Name = "txtDatum";
            txtDatum.Size = new Size(282, 23);
            txtDatum.TabIndex = 2;
            // 
            // cmbZaposleni
            // 
            cmbZaposleni.FormattingEnabled = true;
            cmbZaposleni.Location = new Point(194, 77);
            cmbZaposleni.Name = "cmbZaposleni";
            cmbZaposleni.Size = new Size(282, 23);
            cmbZaposleni.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(75, 123);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 4;
            label3.Text = "Klijent";
            // 
            // cmbKlijent
            // 
            cmbKlijent.FormattingEnabled = true;
            cmbKlijent.Location = new Point(194, 115);
            cmbKlijent.Name = "cmbKlijent";
            cmbKlijent.Size = new Size(282, 23);
            cmbKlijent.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(77, 160);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 6;
            label4.Text = "Ukupan iznos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(75, 197);
            label5.Name = "label5";
            label5.Size = new Size(101, 15);
            label5.TabIndex = 7;
            label5.Text = "Ukupan broj dana";
            // 
            // txtUkupanIznos
            // 
            txtUkupanIznos.Location = new Point(194, 152);
            txtUkupanIznos.Name = "txtUkupanIznos";
            txtUkupanIznos.Size = new Size(282, 23);
            txtUkupanIznos.TabIndex = 8;
            // 
            // txtUkupanBrojDana
            // 
            txtUkupanBrojDana.Location = new Point(194, 189);
            txtUkupanBrojDana.Name = "txtUkupanBrojDana";
            txtUkupanBrojDana.Size = new Size(282, 23);
            txtUkupanBrojDana.TabIndex = 9;
            // 
            // dgvStavke
            // 
            dgvStavke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStavke.Location = new Point(75, 297);
            dgvStavke.Name = "dgvStavke";
            dgvStavke.Size = new Size(478, 231);
            dgvStavke.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(75, 268);
            label6.Name = "label6";
            label6.Size = new Size(134, 21);
            label6.TabIndex = 11;
            label6.Text = "Stavke ugovora";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(740, 297);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 12;
            label7.Text = "Vozilo";
            // 
            // cmbVozilo
            // 
            cmbVozilo.FormattingEnabled = true;
            cmbVozilo.Location = new Point(855, 289);
            cmbVozilo.Name = "cmbVozilo";
            cmbVozilo.Size = new Size(192, 23);
            cmbVozilo.TabIndex = 13;
            cmbVozilo.SelectedIndexChanged += cmbVozilo_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(737, 345);
            label8.Name = "label8";
            label8.Size = new Size(81, 15);
            label8.TabIndex = 14;
            label8.Text = "Cena po danu";
            // 
            // txtCenaPoDanu
            // 
            txtCenaPoDanu.Location = new Point(855, 337);
            txtCenaPoDanu.Name = "txtCenaPoDanu";
            txtCenaPoDanu.Size = new Size(192, 23);
            txtCenaPoDanu.TabIndex = 15;
            // 
            // txtIznosZaVozilo
            // 
            txtIznosZaVozilo.Location = new Point(855, 408);
            txtIznosZaVozilo.Name = "txtIznosZaVozilo";
            txtIznosZaVozilo.Size = new Size(192, 23);
            txtIznosZaVozilo.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(740, 408);
            label9.Name = "label9";
            label9.Size = new Size(78, 15);
            label9.TabIndex = 17;
            label9.Text = "Ukupan iznos";
            // 
            // btnUbaciVozilo
            // 
            btnUbaciVozilo.BackColor = Color.FromArgb(128, 128, 255);
            btnUbaciVozilo.Location = new Point(855, 449);
            btnUbaciVozilo.Name = "btnUbaciVozilo";
            btnUbaciVozilo.Size = new Size(192, 34);
            btnUbaciVozilo.TabIndex = 18;
            btnUbaciVozilo.Text = "Dodaj vozilo";
            btnUbaciVozilo.UseVisualStyleBackColor = false;
            btnUbaciVozilo.Click += btnUbaciVozilo_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.BackColor = Color.FromArgb(128, 255, 255);
            btnSacuvaj.Location = new Point(77, 591);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(147, 31);
            btnSacuvaj.TabIndex = 19;
            btnSacuvaj.Text = "Kreiraj ugovor";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(31, 794);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 20;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(740, 376);
            label10.Name = "label10";
            label10.Size = new Size(57, 15);
            label10.TabIndex = 21;
            label10.Text = "Broj dana";
            // 
            // txtBrojDana
            // 
            txtBrojDana.Location = new Point(855, 373);
            txtBrojDana.Name = "txtBrojDana";
            txtBrojDana.Size = new Size(192, 23);
            txtBrojDana.TabIndex = 22;
            txtBrojDana.TextChanged += txtBrojDana_TextChanged;
            // 
            // btnIzbaci
            // 
            btnIzbaci.BackColor = Color.FromArgb(255, 192, 128);
            btnIzbaci.Location = new Point(75, 534);
            btnIzbaci.Name = "btnIzbaci";
            btnIzbaci.Size = new Size(149, 33);
            btnIzbaci.TabIndex = 23;
            btnIzbaci.Text = "izbaci stavku";
            btnIzbaci.UseVisualStyleBackColor = false;
            btnIzbaci.Click += btnIzbaci_Click;
            // 
            // FrmKreirajUgovor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 856);
            Controls.Add(btnIzbaci);
            Controls.Add(txtBrojDana);
            Controls.Add(label10);
            Controls.Add(btnNazad);
            Controls.Add(btnSacuvaj);
            Controls.Add(btnUbaciVozilo);
            Controls.Add(label9);
            Controls.Add(txtIznosZaVozilo);
            Controls.Add(txtCenaPoDanu);
            Controls.Add(label8);
            Controls.Add(cmbVozilo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dgvStavke);
            Controls.Add(txtUkupanBrojDana);
            Controls.Add(txtUkupanIznos);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbKlijent);
            Controls.Add(label3);
            Controls.Add(cmbZaposleni);
            Controls.Add(txtDatum);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmKreirajUgovor";
            Text = "FrmKreirajUgovor";
            ((System.ComponentModel.ISupportInitialize)dgvStavke).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtDatum;
        private ComboBox cmbZaposleni;
        private Label label3;
        private ComboBox cmbKlijent;
        private Label label4;
        private Label label5;
        private TextBox txtUkupanIznos;
        private TextBox txtUkupanBrojDana;
        private DataGridView dgvStavke;
        private Label label6;
        private Label label7;
        private ComboBox cmbVozilo;
        private Label label8;
        private TextBox txtCenaPoDanu;
        private TextBox txtIznosZaVozilo;
        private Label label9;
        private Button btnUbaciVozilo;
        private Button btnSacuvaj;
        private Button btnNazad;
        private Label label10;
        private TextBox txtBrojDana;
        private Button btnIzbaci;
    }
}