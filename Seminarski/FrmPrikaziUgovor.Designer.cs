namespace KorisnickiInterfejs
{
    partial class FrmPrikaziUgovor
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            btnNazad = new Button();
            btnObrisi = new Button();
            btnIzmeni = new Button();
            txtPretrazi = new TextBox();
            btnPretrazi = new Button();
            Ponisti = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(29, 114);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(858, 273);
            dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(678, 84);
            label1.Name = "label1";
            label1.Size = new Size(209, 20);
            label1.TabIndex = 1;
            label1.Text = "Trenutno sklopljeni ugovori";
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.FromArgb(255, 128, 255);
            btnNazad.Location = new Point(29, 582);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(75, 23);
            btnNazad.TabIndex = 2;
            btnNazad.Text = "Nazad";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.FromArgb(255, 128, 128);
            btnObrisi.Location = new Point(29, 415);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(75, 23);
            btnObrisi.TabIndex = 3;
            btnObrisi.Text = "Obrisi";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnIzmeni
            // 
            btnIzmeni.BackColor = Color.FromArgb(255, 255, 128);
            btnIzmeni.Location = new Point(146, 415);
            btnIzmeni.Name = "btnIzmeni";
            btnIzmeni.Size = new Size(75, 23);
            btnIzmeni.TabIndex = 4;
            btnIzmeni.Text = "Izmeni";
            btnIzmeni.UseVisualStyleBackColor = false;
            btnIzmeni.Click += btnIzmeni_Click;
            // 
            // txtPretrazi
            // 
            txtPretrazi.Location = new Point(29, 85);
            txtPretrazi.Name = "txtPretrazi";
            txtPretrazi.Size = new Size(289, 23);
            txtPretrazi.TabIndex = 5;
            // 
            // btnPretrazi
            // 
            btnPretrazi.Location = new Point(324, 85);
            btnPretrazi.Name = "btnPretrazi";
            btnPretrazi.Size = new Size(75, 23);
            btnPretrazi.TabIndex = 6;
            btnPretrazi.Text = "Pretrazi";
            btnPretrazi.UseVisualStyleBackColor = true;
            btnPretrazi.Click += btnPretrazi_Click;
            // 
            // Ponisti
            // 
            Ponisti.Location = new Point(405, 84);
            Ponisti.Name = "Ponisti";
            Ponisti.Size = new Size(75, 23);
            Ponisti.TabIndex = 7;
            Ponisti.Text = "Ponisti";
            Ponisti.UseVisualStyleBackColor = true;
            Ponisti.Click += Ponisti_Click;
            // 
            // FrmPrikaziUgovor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1073, 650);
            Controls.Add(Ponisti);
            Controls.Add(btnPretrazi);
            Controls.Add(txtPretrazi);
            Controls.Add(btnIzmeni);
            Controls.Add(btnObrisi);
            Controls.Add(btnNazad);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "FrmPrikaziUgovor";
            Text = "FrmPrikaziUgovor";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button btnNazad;
        private Button btnObrisi;
        private Button btnIzmeni;
        private TextBox txtPretrazi;
        private Button btnPretrazi;
        private Button Ponisti;
    }
}