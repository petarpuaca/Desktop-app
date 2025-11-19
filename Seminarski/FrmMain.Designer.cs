namespace KorisnickiInterfejs
{
    partial class FrmMain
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
            menuStrip1 = new MenuStrip();
            klijentToolStripMenuItem = new ToolStripMenuItem();
            kreirajKlijentaToolStripMenuItem = new ToolStripMenuItem();
            promeniToolStripMenuItem = new ToolStripMenuItem();
            ugovorToolStripMenuItem = new ToolStripMenuItem();
            kreirajToolStripMenuItem = new ToolStripMenuItem();
            pretraziToolStripMenuItem = new ToolStripMenuItem();
            radniOdnosToolStripMenuItem = new ToolStripMenuItem();
            ubaciToolStripMenuItem = new ToolStripMenuItem();
            lblPrijavljeni = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { klijentToolStripMenuItem, ugovorToolStripMenuItem, radniOdnosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // klijentToolStripMenuItem
            // 
            klijentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { kreirajKlijentaToolStripMenuItem, promeniToolStripMenuItem });
            klijentToolStripMenuItem.Name = "klijentToolStripMenuItem";
            klijentToolStripMenuItem.Size = new Size(52, 20);
            klijentToolStripMenuItem.Text = "Klijent";
            // 
            // kreirajKlijentaToolStripMenuItem
            // 
            kreirajKlijentaToolStripMenuItem.Name = "kreirajKlijentaToolStripMenuItem";
            kreirajKlijentaToolStripMenuItem.Size = new Size(180, 22);
            kreirajKlijentaToolStripMenuItem.Text = "Kreiraj";
            kreirajKlijentaToolStripMenuItem.Click += kreirajKlijentaToolStripMenuItem_Click;
            // 
            // promeniToolStripMenuItem
            // 
            promeniToolStripMenuItem.Name = "promeniToolStripMenuItem";
            promeniToolStripMenuItem.Size = new Size(180, 22);
            promeniToolStripMenuItem.Text = "Pretrazi";
            promeniToolStripMenuItem.Click += promeniToolStripMenuItem_Click;
            // 
            // ugovorToolStripMenuItem
            // 
            ugovorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { kreirajToolStripMenuItem, pretraziToolStripMenuItem });
            ugovorToolStripMenuItem.Name = "ugovorToolStripMenuItem";
            ugovorToolStripMenuItem.Size = new Size(58, 20);
            ugovorToolStripMenuItem.Text = "Ugovor";
            ugovorToolStripMenuItem.Click += ugovorToolStripMenuItem_Click;
            // 
            // kreirajToolStripMenuItem
            // 
            kreirajToolStripMenuItem.Name = "kreirajToolStripMenuItem";
            kreirajToolStripMenuItem.Size = new Size(113, 22);
            kreirajToolStripMenuItem.Text = "Kreiraj";
            kreirajToolStripMenuItem.Click += kreirajToolStripMenuItem_Click;
            // 
            // pretraziToolStripMenuItem
            // 
            pretraziToolStripMenuItem.Name = "pretraziToolStripMenuItem";
            pretraziToolStripMenuItem.Size = new Size(113, 22);
            pretraziToolStripMenuItem.Text = "Pretrazi";
            pretraziToolStripMenuItem.Click += pretraziToolStripMenuItem_Click;
            // 
            // radniOdnosToolStripMenuItem
            // 
            radniOdnosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ubaciToolStripMenuItem });
            radniOdnosToolStripMenuItem.Name = "radniOdnosToolStripMenuItem";
            radniOdnosToolStripMenuItem.Size = new Size(84, 20);
            radniOdnosToolStripMenuItem.Text = "RadniOdnos";
            // 
            // ubaciToolStripMenuItem
            // 
            ubaciToolStripMenuItem.Name = "ubaciToolStripMenuItem";
            ubaciToolStripMenuItem.Size = new Size(104, 22);
            ubaciToolStripMenuItem.Text = "Ubaci";
            ubaciToolStripMenuItem.Click += ubaciToolStripMenuItem_Click;
            // 
            // lblPrijavljeni
            // 
            lblPrijavljeni.AutoSize = true;
            lblPrijavljeni.Location = new Point(12, 404);
            lblPrijavljeni.Name = "lblPrijavljeni";
            lblPrijavljeni.Size = new Size(144, 15);
            lblPrijavljeni.TabIndex = 1;
            lblPrijavljeni.Text = "Trenutni korisnik sistema :";
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPrijavljeni);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem klijentToolStripMenuItem;
        private ToolStripMenuItem ugovorToolStripMenuItem;
        private ToolStripMenuItem radniOdnosToolStripMenuItem;
        private ToolStripMenuItem kreirajKlijentaToolStripMenuItem;
        private ToolStripMenuItem promeniToolStripMenuItem;
        private ToolStripMenuItem kreirajToolStripMenuItem;
        private ToolStripMenuItem pretraziToolStripMenuItem;
        private ToolStripMenuItem ubaciToolStripMenuItem;
        private Label lblPrijavljeni;
    }
}