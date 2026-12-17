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
    public partial class Form_Siparisler : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form_Siparisler()
        {
            InitializeComponent();
        }

        private void Form_Siparisler_Load(object sender, EventArgs e)
        {
            KullanicilariGetir();
            OyunlariGetir();
            SiparisleriListele();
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

        private void SiparisleriListele()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM vw_OrderSummary ORDER BY order_id DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSiparisler.DataSource = dt;
            }
        }

        private void Temizle()
        {
            txtOrderId.Clear();
            txtAdet.Text = "1";
            if (cmbKullanici.Items.Count > 0) cmbKullanici.SelectedIndex = 0;
            if (cmbOyun.Items.Count > 0) cmbOyun.SelectedIndex = 0;
        }

        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Order_Insert", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Convert.ToInt32(cmbKullanici.SelectedValue);
                    cmd.Parameters.Add("@game_id", SqlDbType.Int).Value = Convert.ToInt32(cmbOyun.SelectedValue);
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = Convert.ToInt32(txtAdet.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Satış başarıyla tamamlandı ve stok güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SiparisleriListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderId.Text))
            {
                MessageBox.Show("Lütfen listeden iptal edilecek bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili siparişi iptal etmek istediğinize emin misiniz? Key stoğu Trigger ile otomatik iade edilecektir.", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        SqlCommand cmd = new SqlCommand("sp_Order_Delete", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@order_id", SqlDbType.Int).Value = Convert.ToInt32(txtOrderId.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    MessageBox.Show("Sipariş iptal edildi ve key stoğu geri eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SiparisleriListele();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            Form_AnaMenu anaMenu = new Form_AnaMenu();
            anaMenu.Show();
            this.Close();
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvSiparisler.Rows[e.RowIndex];
                txtOrderId.Text = satir.Cells["order_id"].Value.ToString();
                cmbKullanici.Text = satir.Cells["username"].Value.ToString();
                cmbOyun.Text = satir.Cells["game_title"].Value.ToString();
                txtAdet.Text = satir.Cells["quantity"].Value.ToString();
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_OrderSummary WHERE username LIKE @ara OR game_title LIKE @ara ORDER BY order_id DESC", conn);
                cmd.Parameters.Add("@ara", SqlDbType.NVarChar, 100).Value = "%" + txtAra.Text.Trim() + "%";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSiparisler.DataSource = dt;
            }
        }
    }
}
