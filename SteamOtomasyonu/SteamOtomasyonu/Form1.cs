using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SteamOtomasyonu
{
    public partial class Form1 : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_Admin_Login", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@admin_username", SqlDbType.NVarChar, 50).Value = txtKullaniciAdi.Text.Trim();
                cmd.Parameters.Add("@admin_password", SqlDbType.NVarChar, 50).Value = txtSifre.Text.Trim();

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Giriş başarılı! Steam Yönetim Paneline yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form_AnaMenu anaMenu = new Form_AnaMenu();
                    anaMenu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
