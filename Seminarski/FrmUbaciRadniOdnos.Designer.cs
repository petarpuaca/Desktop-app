namespace KorisnickiInterfejs
{
    partial class FrmUbaciRadniOdnos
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
            label3 = new Label();
            label4 = new Label();
            cmbVrsta = new ComboBox();
            txtPlata = new TextBox();
            btnDodaj = new Button();
            cmbMeseci = new ComboBox();
            btnNazad = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 55);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 0;
            label1.Text = "vrsta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 94);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 1;
            label2.Text = "plata";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 131);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 2;
            label3.Text = "Broj meseci";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(127, 9);
            label4.Name = "label4";
            label4.Size = new Size(186, 21);
            label4.TabIndex = 3;
            label4.Text = "DODAJ RADNI ODNOS";
            // 
            // cmbVrsta
            // 
            cmbVrsta.FormattingEnabled = true;
            cmbVrsta.Location = new Point(160, 47);
            cmbVrsta.Name = "cmbVrsta";
            cmbVrsta.Size = new Size(127, 23);
            cmbVrsta.TabIndex = 4;
            // 
            // txtPlata
            // 
            txtPlata.Location = new Point(160, 86);
            txtPlata.Name = "txtPlata";
            txtPlata.Size = new Size(127, 23);
            txtPlata.TabIndex = 5;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.FromArgb(128, 255, 255);
            btnDodaj.Location = new Point(185, 179);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(75, 23);
            btnDodaj.TabIndex = 7;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // cmbMeseci
            // 
            cmbMeseci.FormattingEnabled = true;
            cmbMeseci.Location = new Point(162, 123);
            cmbMeseci.Name = "cmbMeseci";
            cmbMeseci.Size = new Size(125, 23);
            cmbMeseci.TabIndex = 8;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(12, 179);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 9;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // FrmUbaciRadniOdnos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNazad);
            Controls.Add(cmbMeseci);
            Controls.Add(btnDodaj);
            Controls.Add(txtPlata);
            Controls.Add(cmbVrsta);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUbaciRadniOdnos";
            Text = "FrmUbaciRadniOdnos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        public ComboBox cmbVrsta;
        public TextBox txtPlata;
        private Button btnDodaj;
        public ComboBox cmbMeseci;
        private Button btnNazad;
    }
}