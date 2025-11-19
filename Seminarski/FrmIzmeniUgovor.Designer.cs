namespace KorisnickiInterfejs
{
    partial class FrmIzmeniUgovor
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
            btnIzbaci = new Button();
            txtBrojDana = new TextBox();
            label10 = new Label();
            btnNazad = new Button();
            btnSacuvaj = new Button();
            btnUbaciVozilo = new Button();
            label9 = new Label();
            txtIznosZaVozilo = new TextBox();
            txtCenaPoDanu = new TextBox();
            label8 = new Label();
            cmbVozilo = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            dgvStavke = new DataGridView();
            txtUkupanBrojDana = new TextBox();
            txtUkupanIznos = new TextBox();
            label5 = new Label();
            label4 = new Label();
            cmbKlijent = new ComboBox();
            label3 = new Label();
            cmbZaposleni = new ComboBox();
            txtDatum = new TextBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStavke).BeginInit();
            SuspendLayout();
            // 
            // btnIzbaci
            // 
            btnIzbaci.BackColor = Color.FromArgb(255, 192, 128);
            btnIzbaci.Location = new Point(118, 557);
            btnIzbaci.Name = "btnIzbaci";
            btnIzbaci.Size = new Size(163, 35);
            btnIzbaci.TabIndex = 47;
            btnIzbaci.Text = "izbaci stavku";
            btnIzbaci.UseVisualStyleBackColor = false;
            btnIzbaci.Click += btnIzbaci_Click;
            // 
            // txtBrojDana
            // 
            txtBrojDana.Location = new Point(898, 396);
            txtBrojDana.Name = "txtBrojDana";
            txtBrojDana.Size = new Size(192, 23);
            txtBrojDana.TabIndex = 46;
            txtBrojDana.TextChanged += txtBrojDana_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(783, 399);
            label10.Name = "label10";
            label10.Size = new Size(57, 15);
            label10.TabIndex = 45;
            label10.Text = "Broj dana";
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(74, 817);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 44;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.BackColor = Color.FromArgb(128, 255, 255);
            btnSacuvaj.Location = new Point(120, 651);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(156, 35);
            btnSacuvaj.TabIndex = 43;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = false;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // btnUbaciVozilo
            // 
            btnUbaciVozilo.BackColor = Color.FromArgb(128, 128, 255);
            btnUbaciVozilo.Location = new Point(898, 472);
            btnUbaciVozilo.Name = "btnUbaciVozilo";
            btnUbaciVozilo.Size = new Size(192, 33);
            btnUbaciVozilo.TabIndex = 42;
            btnUbaciVozilo.Text = "Dodaj vozilo";
            btnUbaciVozilo.UseVisualStyleBackColor = false;
            btnUbaciVozilo.Click += btnUbaciVozilo_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(783, 431);
            label9.Name = "label9";
            label9.Size = new Size(78, 15);
            label9.TabIndex = 41;
            label9.Text = "Ukupan iznos";
            // 
            // txtIznosZaVozilo
            // 
            txtIznosZaVozilo.Location = new Point(898, 431);
            txtIznosZaVozilo.Name = "txtIznosZaVozilo";
            txtIznosZaVozilo.Size = new Size(192, 23);
            txtIznosZaVozilo.TabIndex = 40;
            // 
            // txtCenaPoDanu
            // 
            txtCenaPoDanu.Location = new Point(898, 360);
            txtCenaPoDanu.Name = "txtCenaPoDanu";
            txtCenaPoDanu.Size = new Size(192, 23);
            txtCenaPoDanu.TabIndex = 39;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(780, 368);
            label8.Name = "label8";
            label8.Size = new Size(81, 15);
            label8.TabIndex = 38;
            label8.Text = "Cena po danu";
            // 
            // cmbVozilo
            // 
            cmbVozilo.FormattingEnabled = true;
            cmbVozilo.Location = new Point(898, 320);
            cmbVozilo.Name = "cmbVozilo";
            cmbVozilo.Size = new Size(192, 23);
            cmbVozilo.TabIndex = 37;
            cmbVozilo.SelectedIndexChanged += cmbVozilo_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(783, 328);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 36;
            label7.Text = "Vozilo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(118, 291);
            label6.Name = "label6";
            label6.Size = new Size(134, 21);
            label6.TabIndex = 35;
            label6.Text = "Stavke ugovora";
            // 
            // dgvStavke
            // 
            dgvStavke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStavke.Location = new Point(118, 320);
            dgvStavke.Name = "dgvStavke";
            dgvStavke.Size = new Size(478, 231);
            dgvStavke.TabIndex = 34;
            // 
            // txtUkupanBrojDana
            // 
            txtUkupanBrojDana.Location = new Point(237, 212);
            txtUkupanBrojDana.Name = "txtUkupanBrojDana";
            txtUkupanBrojDana.Size = new Size(282, 23);
            txtUkupanBrojDana.TabIndex = 33;
            // 
            // txtUkupanIznos
            // 
            txtUkupanIznos.Location = new Point(237, 175);
            txtUkupanIznos.Name = "txtUkupanIznos";
            txtUkupanIznos.Size = new Size(282, 23);
            txtUkupanIznos.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(118, 220);
            label5.Name = "label5";
            label5.Size = new Size(101, 15);
            label5.TabIndex = 31;
            label5.Text = "Ukupan broj dana";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(120, 183);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 30;
            label4.Text = "Ukupan iznos";
            // 
            // cmbKlijent
            // 
            cmbKlijent.FormattingEnabled = true;
            cmbKlijent.Location = new Point(237, 138);
            cmbKlijent.Name = "cmbKlijent";
            cmbKlijent.Size = new Size(282, 23);
            cmbKlijent.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(118, 146);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 28;
            label3.Text = "Klijent";
            // 
            // cmbZaposleni
            // 
            cmbZaposleni.FormattingEnabled = true;
            cmbZaposleni.Location = new Point(237, 100);
            cmbZaposleni.Name = "cmbZaposleni";
            cmbZaposleni.Size = new Size(282, 23);
            cmbZaposleni.TabIndex = 27;
            // 
            // txtDatum
            // 
            txtDatum.Location = new Point(237, 61);
            txtDatum.Name = "txtDatum";
            txtDatum.Size = new Size(282, 23);
            txtDatum.TabIndex = 26;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 108);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 25;
            label2.Text = "Zaposleni";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 69);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 24;
            label1.Text = "Datum izdavanja";
            // 
            // FrmIzmeniUgovor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 901);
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
            Name = "FrmIzmeniUgovor";
            Text = "FrmIzmeniUgovor";
            ((System.ComponentModel.ISupportInitialize)dgvStavke).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIzbaci;
        private TextBox txtBrojDana;
        private Label label10;
        private Button btnNazad;
        private Button btnSacuvaj;
        private Button btnUbaciVozilo;
        private Label label9;
        private TextBox txtIznosZaVozilo;
        private TextBox txtCenaPoDanu;
        private Label label8;
        private ComboBox cmbVozilo;
        private Label label7;
        private Label label6;
        private DataGridView dgvStavke;
        private TextBox txtUkupanBrojDana;
        private TextBox txtUkupanIznos;
        private Label label5;
        private Label label4;
        private ComboBox cmbKlijent;
        private Label label3;
        private ComboBox cmbZaposleni;
        private TextBox txtDatum;
        private Label label2;
        private Label label1;
    }
}