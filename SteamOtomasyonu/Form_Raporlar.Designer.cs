namespace SteamOtomasyonu
{
    partial class Form_Raporlar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Raporlar));
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnEnPahali = new System.Windows.Forms.Button();
            this.btnEnCokSatan = new System.Windows.Forms.Button();
            this.btnEnCokAlan = new System.Windows.Forms.Button();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.lblBaslik.Location = new System.Drawing.Point(30, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(186, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "ÖZEL RAPORLAR";
            // 
            // btnEnPahali
            // 
            this.btnEnPahali.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(57)))), ((int)(((byte)(74)))));
            this.btnEnPahali.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnPahali.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.btnEnPahali.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnPahali.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEnPahali.ForeColor = System.Drawing.Color.White;
            this.btnEnPahali.Location = new System.Drawing.Point(30, 70);
            this.btnEnPahali.Name = "btnEnPahali";
            this.btnEnPahali.Size = new System.Drawing.Size(220, 42);
            this.btnEnPahali.TabIndex = 1;
            this.btnEnPahali.Text = "En Pahalı Oyun";
            this.btnEnPahali.UseVisualStyleBackColor = false;
            this.btnEnPahali.Click += new System.EventHandler(this.btnEnPahali_Click);
            // 
            // btnEnCokSatan
            // 
            this.btnEnCokSatan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(57)))), ((int)(((byte)(74)))));
            this.btnEnCokSatan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnCokSatan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.btnEnCokSatan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnCokSatan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEnCokSatan.ForeColor = System.Drawing.Color.White;
            this.btnEnCokSatan.Location = new System.Drawing.Point(270, 70);
            this.btnEnCokSatan.Name = "btnEnCokSatan";
            this.btnEnCokSatan.Size = new System.Drawing.Size(220, 42);
            this.btnEnCokSatan.TabIndex = 2;
            this.btnEnCokSatan.Text = "En Çok Satan Oyun";
            this.btnEnCokSatan.UseVisualStyleBackColor = false;
            this.btnEnCokSatan.Click += new System.EventHandler(this.btnEnCokSatan_Click);
            // 
            // btnEnCokAlan
            // 
            this.btnEnCokAlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(57)))), ((int)(((byte)(74)))));
            this.btnEnCokAlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnCokAlan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(192)))), ((int)(((byte)(244)))));
            this.btnEnCokAlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnCokAlan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEnCokAlan.ForeColor = System.Drawing.Color.White;
            this.btnEnCokAlan.Location = new System.Drawing.Point(510, 70);
            this.btnEnCokAlan.Name = "btnEnCokAlan";
            this.btnEnCokAlan.Size = new System.Drawing.Size(220, 42);
            this.btnEnCokAlan.TabIndex = 3;
            this.btnEnCokAlan.Text = "En Çok Alan Kullanıcı";
            this.btnEnCokAlan.UseVisualStyleBackColor = false;
            this.btnEnCokAlan.Click += new System.EventHandler(this.btnEnCokAlan_Click);
            // 
            // dgvRapor
            // 
            this.dgvRapor.AllowUserToAddRows = false;
            this.dgvRapor.AllowUserToDeleteRows = false;
            this.dgvRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRapor.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(40)))), ((int)(((byte)(56)))));
            this.dgvRapor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRapor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapor.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(71)))), ((int)(((byte)(94)))));
            this.dgvRapor.Location = new System.Drawing.Point(30, 130);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.ReadOnly = true;
            this.dgvRapor.RowHeadersVisible = false;
            this.dgvRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRapor.Size = new System.Drawing.Size(700, 270);
            this.dgvRapor.TabIndex = 4;
            // 
            // Form_Raporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(33)))), ((int)(((byte)(43)))));
            this.ClientSize = new System.Drawing.Size(764, 441);
            this.Controls.Add(this.dgvRapor);
            this.Controls.Add(this.btnEnCokAlan);
            this.Controls.Add(this.btnEnCokSatan);
            this.Controls.Add(this.btnEnPahali);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form_Raporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Özel Raporlar";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnEnPahali;
        private System.Windows.Forms.Button btnEnCokSatan;
        private System.Windows.Forms.Button btnEnCokAlan;
        private System.Windows.Forms.DataGridView dgvRapor;
    }
}