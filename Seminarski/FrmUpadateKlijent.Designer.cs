namespace KorisnickiInterfejs
{
    partial class FrmUpadateKlijent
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
            cmbGrad = new ComboBox();
            label5 = new Label();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            txtPrezime = new TextBox();
            txtIme = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnZapamti = new Button();
            lbl = new Label();
            btnNazad = new Button();
            SuspendLayout();
            // 
            // cmbGrad
            // 
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(358, 222);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(164, 23);
            cmbGrad.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(254, 230);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 20;
            label5.Text = "Grad";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(358, 180);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(164, 23);
            txtTelefon.TabIndex = 19;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(358, 136);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(164, 23);
            txtEmail.TabIndex = 18;
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(358, 93);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(164, 23);
            txtPrezime.TabIndex = 17;
            // 
            // txtIme
            // 
            txtIme.Location = new Point(358, 52);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(164, 23);
            txtIme.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(254, 188);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 15;
            label4.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(254, 139);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 14;
            label3.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 96);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 13;
            label2.Text = "Prezime";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(254, 60);
            label1.Name = "label1";
            label1.Size = new Size(27, 15);
            label1.TabIndex = 12;
            label1.Text = "Ime";
            // 
            // btnZapamti
            // 
            btnZapamti.Location = new Point(358, 299);
            btnZapamti.Name = "btnZapamti";
            btnZapamti.Size = new Size(164, 23);
            btnZapamti.TabIndex = 11;
            btnZapamti.Text = "Zapamti";
            btnZapamti.UseVisualStyleBackColor = true;
            btnZapamti.Click += btnZapamti_Click;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbl.Location = new Point(358, 9);
            lbl.Name = "lbl";
            lbl.Size = new Size(164, 30);
            lbl.TabIndex = 22;
            lbl.Text = "Izmeni klijenta";
            // 
            // btnNazad
            // 
            btnNazad.Location = new Point(30, 360);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 23;
            btnNazad.Text = "nazad";
            btnNazad.UseVisualStyleBackColor = true;
            btnNazad.Click += btnNazad_Click;
            // 
            // FrmUpadateKlijent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNazad);
            Controls.Add(lbl);
            Controls.Add(cmbGrad);
            Controls.Add(label5);
            Controls.Add(txtTelefon);
            Controls.Add(txtEmail);
            Controls.Add(txtPrezime);
            Controls.Add(txtIme);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnZapamti);
            Name = "FrmUpadateKlijent";
            Text = "FrmUpadateKlijent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public ComboBox cmbGrad;
        private Label label5;
        public TextBox txtTelefon;
        public TextBox txtEmail;
        public TextBox txtPrezime;
        public TextBox txtIme;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnZapamti;
        private Label lbl;
        private Button btnNazad;
    }
}