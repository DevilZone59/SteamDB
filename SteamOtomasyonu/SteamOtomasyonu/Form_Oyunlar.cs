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
    public partial class Form_Oyunlar : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form_Oyunlar()
        {
            InitializeComponent();
        }

        private void Form_Oyunlar_Load(object sender, EventArgs e)
        {
            ComboBoxlariDoldur();
            OyunlariListele();
        }

        private void ComboBoxlariDoldur()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter daKat = new SqlDataAdapter("SELECT category_id, category_name FROM Table_Category", conn);
                DataTable dtKat = new DataTable();
                daKat.Fill(dtKat);
                cmbKategori.DataSource = dtKat;
                cmbKategori.DisplayMember = "category_name";
                cmbKategori.ValueMember = "category_id";

                SqlDataAdapter daGel = new SqlDataAdapter("SELECT developer_id, developer_name FROM Table_Developer", conn);
                DataTable dtGel = new DataTable();
                daGel.Fill(dtGel);
                cmbGelistirici.DataSource = dtGel;
                cmbGelistirici.DisplayMember = "developer_name";
                cmbGelistirici.ValueMember = "developer_id";

                SqlDataAdapter daYay = new SqlDataAdapter("SELECT publisher_id, publisher_name FROM Table_Publisher", conn);
                DataTable dtYay = new DataTable();
                daYay.Fill(dtYay);
                cmbYayinci.DataSource = dtYay;
                cmbYayinci.DisplayMember = "publisher_name";
                cmbYayinci.ValueMember = "publisher_id";

                SqlDataAdapter daPlat = new SqlDataAdapter("SELECT platform_id, platform_name FROM Table_Platform", conn);
                DataTable dtPlat = new DataTable();
                daPlat.Fill(dtPlat);
                cmbPlatform.DataSource = dtPlat;
                cmbPlatform.DisplayMember = "platform_name";
                cmbPlatform.ValueMember = "platform_id";
            }
        }

        private void OyunlariListele()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_Game_List", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOyunlar.DataSource = dt;
            }
        }

        private void Temizle()
        {
            txtOyunId.Clear();
            txtOyunAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            dtpCikisTarihi.Value = DateTime.Now;
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbGelistirici.Items.Count > 0) cmbGelistirici.SelectedIndex = 0;
            if (cmbYayinci.Items.Count > 0) cmbYayinci.SelectedIndex = 0;
            if (cmbPlatform.Items.Count > 0) cmbPlatform.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Game_Insert", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@title", SqlDbType.NVarChar, 100).Value = txtOyunAdi.Text.Trim();
                    cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = Convert.ToDecimal(txtFiyat.Text);
                    cmd.Parameters.Add("@stock_key_count", SqlDbType.Int).Value = Convert.ToInt32(txtStok.Text);
                    cmd.Parameters.Add("@release_date", SqlDbType.Date).Value = dtpCikisTarihi.Value.Date;
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = Convert.ToInt32(cmbKategori.SelectedValue);
                    cmd.Parameters.Add("@developer_id", SqlDbType.Int).Value = Convert.ToInt32(cmbGelistirici.SelectedValue);
                    cmd.Parameters.Add("@publisher_id", SqlDbType.Int).Value = Convert.ToInt32(cmbYayinci.SelectedValue);
                    cmd.Parameters.Add("@platform_id", SqlDbType.Int).Value = Convert.ToInt32(cmbPlatform.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Oyun başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OyunlariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOyunId.Text))
            {
                MessageBox.Show("Lütfen listeden güncellenecek bir oyun seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_Game_Update", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@game_id", SqlDbType.Int).Value = Convert.ToInt32(txtOyunId.Text);
                    cmd.Parameters.Add("@title", SqlDbType.NVarChar, 100).Value = txtOyunAdi.Text.Trim();
                    cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = Convert.ToDecimal(txtFiyat.Text);
                    cmd.Parameters.Add("@stock_key_count", SqlDbType.Int).Value = Convert.ToInt32(txtStok.Text);
                    cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = Convert.ToInt32(cmbKategori.SelectedValue);
                    cmd.Parameters.Add("@developer_id", SqlDbType.Int).Value = Convert.ToInt32(cmbGelistirici.SelectedValue);
                    cmd.Parameters.Add("@publisher_id", SqlDbType.Int).Value = Convert.ToInt32(cmbYayinci.SelectedValue);
                    cmd.Parameters.Add("@platform_id", SqlDbType.Int).Value = Convert.ToInt32(cmbPlatform.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Oyun bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OyunlariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOyunId.Text))
            {
                MessageBox.Show("Lütfen listeden silinecek bir oyun seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili oyunu silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        SqlCommand cmd = new SqlCommand("sp_Game_Delete", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@game_id", SqlDbType.Int).Value = Convert.ToInt32(txtOyunId.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    MessageBox.Show("Oyun silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OyunlariListele();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgvOyunlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvOyunlar.Rows[e.RowIndex];
                txtOyunId.Text = satir.Cells["game_id"].Value.ToString();
                txtOyunAdi.Text = satir.Cells["title"].Value.ToString();
                txtFiyat.Text = satir.Cells["price"].Value.ToString();
                txtStok.Text = satir.Cells["stock_key_count"].Value.ToString();
                dtpCikisTarihi.Value = Convert.ToDateTime(satir.Cells["release_date"].Value);
                cmbKategori.Text = satir.Cells["category_name"].Value.ToString();
                cmbGelistirici.Text = satir.Cells["developer_name"].Value.ToString();
                cmbYayinci.Text = satir.Cells["publisher_name"].Value.ToString();
                cmbPlatform.Text = satir.Cells["platform_name"].Value.ToString();
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM vw_GameDetails WHERE title LIKE @ara", conn);
                cmd.Parameters.Add("@ara", SqlDbType.NVarChar, 100).Value = "%" + txtAra.Text.Trim() + "%";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOyunlar.DataSource = dt;
            }
        }
    }
}
