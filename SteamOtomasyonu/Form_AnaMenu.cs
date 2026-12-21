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
    public partial class Form_AnaMenu : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form_AnaMenu()
        {
            InitializeComponent();
        }

        private void Form_AnaMenu_Load(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }

        public void IstatistikleriGetir()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_Dashboard_Stats", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblToplamKullanici.Text = "Toplam Kullanıcı: " + dr["ToplamKullanici"].ToString();
                    lblToplamOyun.Text = "Toplam Oyun: " + dr["ToplamOyun"].ToString();
                    lblToplamSiparis.Text = "Toplam Sipariş: " + dr["ToplamSiparis"].ToString();
                    lblToplamCiro.Text = "Toplam Ciro: " + Convert.ToDecimal(dr["ToplamCiro"]).ToString("N2") + " ₺";
                }
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnOyunlar_Click(object sender, EventArgs e)
        {
            Form_Oyunlar oyunForm = new Form_Oyunlar();
            oyunForm.Show();
            this.Hide();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            Form_Kullanicilar kullaniciForm = new Form_Kullanicilar();
            kullaniciForm.Show();
            this.Hide();

        }

        private void btnSiparisler_Click(object sender, EventArgs e)
        {
            Form_Siparisler siparisForm = new Form_Siparisler();
            siparisForm.Show();
            this.Hide();
        }

        private void btnKutuphaneYorum_Click(object sender, EventArgs e)
        {
            Form_KutuphaneYorum kutuphaneForm = new Form_KutuphaneYorum();
            kutuphaneForm.Show();
            this.Hide();

        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?", "Güvenli Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                Form1 girisForm = new Form1();
                girisForm.Show();
                this.Close();
            }

        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            Form_Raporlar frm = new Form_Raporlar();
            frm.ShowDialog();
        }
    }
}
