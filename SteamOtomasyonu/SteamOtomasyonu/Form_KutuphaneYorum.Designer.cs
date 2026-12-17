namespace SteamOtomasyonu
{
    partial class Form_KutuphaneYorum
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_KutuphaneYorum));
            this.lblBaslikSol = new System.Windows.Forms.Label();
            this.lblBaslikSag = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtLibraryId = new System.Windows.Forms.TextBox();
            this.txtOynamaSaati = new System.Windows.Forms.TextBox();
            this.txtYorum = new System.Windows.Forms.TextBox();
            this.cmbKullanici = new System.Windows.Forms.ComboBox();
            this.cmbOyun = new System.Windows.Forms.ComboBox();
            this.cmbPuan = new System.Windows.Forms.ComboBox();
            this.btnSaatGuncelle = new System.Windows.Forms.Button();
            this.btnYorumEkle = new System.Windows.Forms.Button();
            this.btnYorumSil = new System.Windows.Forms.Button();
            this.btnAnaMenu = new System.Windows.Forms.Button();
            this.dgvKutuphane = new System.Windows.Forms.DataGridView();
            this.dgvYorumlar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKutuphane)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYorumlar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslikSol
            // 
            this.lblBaslikSol.AutoSize = true;
            this.lblBaslikSol.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslikSol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.lblBaslikSol.Location = new System.Drawing.Point(30, 20);
            this.lblBaslikSol.Name = "lblBaslikSol";
            this.lblBaslikSol.Size = new System.Drawing.Size(237, 25);
            this.lblBaslikSol.TabIndex = 0;
            this.lblBaslikSol.Text = "KULLANICI KÜTÜPHANESİ";
            // 
            // lblBaslikSag
            // 
            this.lblBaslikSag.AutoSize = true;
            this.lblBaslikSag.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslikSag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.lblBaslikSag.Location = new System.Drawing.Point(560, 20);
            this.lblBaslikSag.Name = "lblBaslikSag";
            this.lblBaslikSag.Size = new System.Drawing.Size(276, 25);
            this.lblBaslikSag.TabIndex = 1;
            this.lblBaslikSag.Text = "OYUN İNCELEMELERİ VE PUAN";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "Kütüphane ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(30, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Oynama Süresi (Saat):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(560, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Kullanıcı:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(560, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Oyun:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(560, 145);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 6;
            this.label5.Text = "Puan (1-5):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(560, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 15);
            this.label6.TabIndex = 7;
            this.label6.Text = "Yorum:";
            // 
            // txtLibraryId
            // 
            this.txtLibraryId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.txtLibraryId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLibraryId.ForeColor = System.Drawing.Color.White;
            this.txtLibraryId.Location = new System.Drawing.Point(185, 62);
            this.txtLibraryId.Name = "txtLibraryId";
            this.txtLibraryId.ReadOnly = true;
            this.txtLibraryId.Size = new System.Drawing.Size(150, 23);
            this.txtLibraryId.TabIndex = 8;
            // 
            // txtOynamaSaati
            // 
            this.txtOynamaSaati.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.txtOynamaSaati.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOynamaSaati.ForeColor = System.Drawing.Color.White;
            this.txtOynamaSaati.Location = new System.Drawing.Point(185, 102);
            this.txtOynamaSaati.Name = "txtOynamaSaati";
            this.txtOynamaSaati.Size = new System.Drawing.Size(150, 23);
            this.txtOynamaSaati.TabIndex = 9;
            // 
            // txtYorum
            // 
            this.txtYorum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.txtYorum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtYorum.ForeColor = System.Drawing.Color.White;
            this.txtYorum.Location = new System.Drawing.Point(650, 182);
            this.txtYorum.Name = "txtYorum";
            this.txtYorum.Size = new System.Drawing.Size(400, 23);
            this.txtYorum.TabIndex = 10;
            // 
            // cmbKullanici
            // 
            this.cmbKullanici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.cmbKullanici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKullanici.ForeColor = System.Drawing.Color.White;
            this.cmbKullanici.FormattingEnabled = true;
            this.cmbKullanici.Location = new System.Drawing.Point(650, 62);
            this.cmbKullanici.Name = "cmbKullanici";
            this.cmbKullanici.Size = new System.Drawing.Size(180, 21);
            this.cmbKullanici.TabIndex = 11;
            // 
            // cmbOyun
            // 
            this.cmbOyun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.cmbOyun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOyun.ForeColor = System.Drawing.Color.White;
            this.cmbOyun.FormattingEnabled = true;
            this.cmbOyun.Location = new System.Drawing.Point(650, 102);
            this.cmbOyun.Name = "cmbOyun";
            this.cmbOyun.Size = new System.Drawing.Size(180, 21);
            this.cmbOyun.TabIndex = 12;
            // 
            // cmbPuan
            // 
            this.cmbPuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.cmbPuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPuan.ForeColor = System.Drawing.Color.White;
            this.cmbPuan.FormattingEnabled = true;
            this.cmbPuan.Items.AddRange(new object[] {
            "5",
            "4",
            "3",
            "2",
            "1"});
            this.cmbPuan.Location = new System.Drawing.Point(650, 142);
            this.cmbPuan.Name = "cmbPuan";
            this.cmbPuan.Size = new System.Drawing.Size(180, 21);
            this.cmbPuan.TabIndex = 13;
            // 
            // btnSaatGuncelle
            // 
            this.btnSaatGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.btnSaatGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaatGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaatGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnSaatGuncelle.Location = new System.Drawing.Point(350, 62);
            this.btnSaatGuncelle.Name = "btnSaatGuncelle";
            this.btnSaatGuncelle.Size = new System.Drawing.Size(165, 64);
            this.btnSaatGuncelle.TabIndex = 14;
            this.btnSaatGuncelle.Text = "Oynama Saatini Güncelle";
            this.btnSaatGuncelle.UseVisualStyleBackColor = false;
            this.btnSaatGuncelle.Click += new System.EventHandler(this.btnSaatGuncelle_Click);
            // 
            // btnYorumEkle
            // 
            this.btnYorumEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(126)))), ((int)(((byte)(73)))));
            this.btnYorumEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYorumEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYorumEkle.ForeColor = System.Drawing.Color.White;
            this.btnYorumEkle.Location = new System.Drawing.Point(855, 62);
            this.btnYorumEkle.Name = "btnYorumEkle";
            this.btnYorumEkle.Size = new System.Drawing.Size(195, 48);
            this.btnYorumEkle.TabIndex = 15;
            this.btnYorumEkle.Text = "İnceleme Ekle";
            this.btnYorumEkle.UseVisualStyleBackColor = false;
            this.btnYorumEkle.Click += new System.EventHandler(this.btnYorumEkle_Click);
            // 
            // btnYorumSil
            // 
            this.btnYorumSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(38)))), ((int)(((byte)(53)))));
            this.btnYorumSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYorumSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYorumSil.ForeColor = System.Drawing.Color.White;
            this.btnYorumSil.Location = new System.Drawing.Point(855, 120);
            this.btnYorumSil.Name = "btnYorumSil";
            this.btnYorumSil.Size = new System.Drawing.Size(195, 48);
            this.btnYorumSil.TabIndex = 16;
            this.btnYorumSil.Text = "Seçili Yorumu Sil";
            this.btnYorumSil.UseVisualStyleBackColor = false;
            this.btnYorumSil.Click += new System.EventHandler(this.btnYorumSil_Click);
            // 
            // btnAnaMenu
            // 
            this.btnAnaMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.btnAnaMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaMenu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnaMenu.ForeColor = System.Drawing.Color.White;
            this.btnAnaMenu.Location = new System.Drawing.Point(30, 520);
            this.btnAnaMenu.Name = "btnAnaMenu";
            this.btnAnaMenu.Size = new System.Drawing.Size(1020, 40);
            this.btnAnaMenu.TabIndex = 17;
            this.btnAnaMenu.Text = "Ana Menüye Dön";
            this.btnAnaMenu.UseVisualStyleBackColor = false;
            this.btnAnaMenu.Click += new System.EventHandler(this.btnAnaMenu_Click);
            // 
            // dgvKutuphane
            // 
            this.dgvKutuphane.AllowUserToAddRows = false;
            this.dgvKutuphane.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKutuphane.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.dgvKutuphane.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKutuphane.Location = new System.Drawing.Point(30, 150);
            this.dgvKutuphane.Name = "dgvKutuphane";
            this.dgvKutuphane.ReadOnly = true;
            this.dgvKutuphane.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKutuphane.Size = new System.Drawing.Size(485, 350);
            this.dgvKutuphane.TabIndex = 18;
            this.dgvKutuphane.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKutuphane_CellClick);
            // 
            // dgvYorumlar
            // 
            this.dgvYorumlar.AllowUserToAddRows = false;
            this.dgvYorumlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYorumlar.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.dgvYorumlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYorumlar.Location = new System.Drawing.Point(560, 225);
            this.dgvYorumlar.Name = "dgvYorumlar";
            this.dgvYorumlar.ReadOnly = true;
            this.dgvYorumlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYorumlar.Size = new System.Drawing.Size(490, 275);
            this.dgvYorumlar.TabIndex = 19;
            this.dgvYorumlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYorumlar_CellClick);
            // 
            // Form_KutuphaneYorum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(29)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(1084, 581);
            this.Controls.Add(this.dgvYorumlar);
            this.Controls.Add(this.dgvKutuphane);
            this.Controls.Add(this.btnAnaMenu);
            this.Controls.Add(this.btnYorumSil);
            this.Controls.Add(this.btnYorumEkle);
            this.Controls.Add(this.btnSaatGuncelle);
            this.Controls.Add(this.cmbPuan);
            this.Controls.Add(this.cmbOyun);
            this.Controls.Add(this.cmbKullanici);
            this.Controls.Add(this.txtYorum);
            this.Controls.Add(this.txtOynamaSaati);
            this.Controls.Add(this.txtLibraryId);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblBaslikSag);
            this.Controls.Add(this.lblBaslikSol);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_KutuphaneYorum";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Steam Yönetim Paneli - Kütüphane ve İncelemeler";
            this.Load += new System.EventHandler(this.Form_KutuphaneYorum_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKutuphane)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYorumlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslikSol;
        private System.Windows.Forms.Label lblBaslikSag;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLibraryId;
        private System.Windows.Forms.TextBox txtOynamaSaati;
        private System.Windows.Forms.TextBox txtYorum;
        private System.Windows.Forms.ComboBox cmbKullanici;
        private System.Windows.Forms.ComboBox cmbOyun;
        private System.Windows.Forms.ComboBox cmbPuan;
        private System.Windows.Forms.Button btnSaatGuncelle;
        private System.Windows.Forms.Button btnYorumEkle;
        private System.Windows.Forms.Button btnYorumSil;
        private System.Windows.Forms.Button btnAnaMenu;
        private System.Windows.Forms.DataGridView dgvKutuphane;
        private System.Windows.Forms.DataGridView dgvYorumlar;
    }
}