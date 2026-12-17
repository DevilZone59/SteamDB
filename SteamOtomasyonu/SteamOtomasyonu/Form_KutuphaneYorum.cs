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
    public partial class Form_KutuphaneYorum : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;
        int seciliReviewId = 0;

        public Form_KutuphaneYorum()
        {
            InitializeComponent();
        }

        private void Form_KutuphaneYorum_Load(object sender, EventArgs e)
        {
            KullanicilariGetir();
            OyunlariGetir();
            KutuphaneListele();
            YorumlariListele();
            if (cmbPuan.Items.Count > 0) cmbPuan.SelectedIndex = 0;
        }

        private void KullanicilariGetir()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT user_id, username FROM Table_User", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbKullanici.DataSource = dt;
                cmbKullanici.DisplayMember = "username";
                cmbKullanici.ValueMember = "user_id";
            }
        }

        private void OyunlariGetir()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT game_id, title FROM Table_Game", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbOyun.DataSource = dt;
                cmbOyun.DisplayMember = "title";
                cmbOyun.ValueMember = "game_id";
            }
        }

        private void KutuphaneListele()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_UserLibraryDetails", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKutuphane.DataSource = dt;
            }
        }

        private void YorumlariListele()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT r.review_id, u.username, g.title, r.rating, r.comment, r.review_date FROM Table_Review r INNER JOIN Table_User u ON r.user_id = u.user_id INNER JOIN Table_Game g ON r.game_id = g.game_id ORDER BY r.review_id DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvYorumlar.DataSource = dt;
            }
        }

        private void dgvKutuphane_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKutuphane.Rows[e.RowIndex];
                txtLibraryId.Text = satir.Cells["library_id"].Value.ToString();
                txtOynamaSaati.Text = satir.Cells["playtime_hours"].Value.ToString();
            }
        }

        private void btnSaatGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLibraryId.Text))
            {
                MessageBox.Show("Lütfen kütüphane tablosundan bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Library_UpdatePlaytime", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@library_id", SqlDbType.Int).Value = Convert.ToInt32(txtLibraryId.Text);
                    cmd.Parameters.Add("@playtime_hours", SqlDbType.Decimal).Value = Convert.ToDecimal(txtOynamaSaati.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Oynama süresi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KutuphaneListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYorumEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Review_Insert", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Convert.ToInt32(cmbKullanici.SelectedValue);
                    cmd.Parameters.Add("@game_id", SqlDbType.Int).Value = Convert.ToInt32(cmbOyun.SelectedValue);
                    cmd.Parameters.Add("@rating", SqlDbType.Int).Value = Convert.ToInt32(cmbPuan.Text);
                    cmd.Parameters.Add("@comment", SqlDbType.NVarChar, 500).Value = txtYorum.Text.Trim();

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("İnceleme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtYorum.Clear();
                YorumlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvYorumlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvYorumlar.Rows[e.RowIndex];
                seciliReviewId = Convert.ToInt32(satir.Cells["review_id"].Value);
            }
        }

        private void btnYorumSil_Click(object sender, EventArgs e)
        {
            if (seciliReviewId == 0)
            {
                MessageBox.Show("Lütfen listeden silinecek bir yorum seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Review_Delete", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@review_id", SqlDbType.Int).Value = seciliReviewId;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("İnceleme silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                seciliReviewId = 0;
                YorumlariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Form_AnaMenu anaMenu = new Form_AnaMenu();
            anaMenu.Show();
            this.Close();
        }
    }
}
