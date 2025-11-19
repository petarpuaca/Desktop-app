namespace KorisnickiInterfejs
{
    partial class FrmKreirajKlijent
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
            btnZapamti = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtIme = new TextBox();
            txtPrezime = new TextBox();
            txtEmail = new TextBox();
            txtTelefon = new TextBox();
            label5 = new Label();
            cmbGrad = new ComboBox();
            btnNazad = new Button();
            SuspendLayout();
            // 
            // btnZapamti
            // 
            btnZapamti.BackColor = Color.Cyan;
            btnZapamti.Location = new Point(225, 272);
            btnZapamti.Name = "btnZapamti";
            btnZapamti.Size = new Size(121, 23);
            btnZapamti.TabIndex = 0;
            btnZapamti.Text = "Zapamti";
            btnZapamti.UseVisualStyleBackColor = false;
            btnZapamti.Click += btnZapamti_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(121, 33);
            label1.Name = "label1";
            label1.Size = new Size(27, 15);
            label1.TabIndex = 1;
            label1.Text = "Ime";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(121, 69);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 2;
            label2.Text = "Prezime";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(121, 112);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 3;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(121, 161);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 4;
            label4.Text = "Telefon";
            // 
            // txtIme
            // 
            txtIme.Location = new Point(225, 25);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(121, 23);
            txtIme.TabIndex = 5;
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(225, 66);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(121, 23);
            txtPrezime.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(225, 109);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(121, 23);
            txtEmail.TabIndex = 7;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(225, 153);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(121, 23);
            txtTelefon.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(121, 203);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 9;
            label5.Text = "Grad";
            // 
            // cmbGrad
            // 
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(225, 195);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(121, 23);
            cmbGrad.TabIndex = 10;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(12, 393);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 11;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // FrmKreirajKlijent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNazad);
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
            Name = "FrmKreirajKlijent";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnZapamti;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        public TextBox txtIme;
        public TextBox txtPrezime;
        public TextBox txtEmail;
        public TextBox txtTelefon;
        private Label label5;
        public ComboBox cmbGrad;
        private Button btnNazad;
    }
}