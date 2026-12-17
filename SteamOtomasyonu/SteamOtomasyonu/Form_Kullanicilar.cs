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
    public partial class Form_Kullanicilar : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form_Kullanicilar()
        {
            InitializeComponent();
        }

        private void Form_Kullanicilar_Load(object sender, EventArgs e)
        {
            UlkeleriGetir();
            KullanicilariListele();
        }

        private void UlkeleriGetir()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT country_id, country_name FROM Table_Country", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbUlke.DataSource = dt;
                cmbUlke.DisplayMember = "country_name";
                cmbUlke.ValueMember = "country_id";
            }
        }

        private void KullanicilariListele()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_User_List", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKullanicilar.DataSource = dt;
            }
        }

        private void Temizle()
        {
            txtUserId.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtBakiye.Clear();
            if (cmbUlke.Items.Count > 0) cmbUlke.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_User_Insert", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@password_hash", SqlDbType.NVarChar, 100).Value = txtPassword.Text.Trim();
                    cmd.Parameters.Add("@wallet_balance", SqlDbType.Decimal).Value = Convert.ToDecimal(txtBakiye.Text);
                    cmd.Parameters.Add("@country_id", SqlDbType.Int).Value = Convert.ToInt32(cmbUlke.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Kullanıcı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KullanicilariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserId.Text))
            {
                MessageBox.Show("Lütfen listeden güncellenecek bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    SqlCommand cmd = new SqlCommand("sp_User_Update", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Convert.ToInt32(txtUserId.Text);
                    cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@wallet_balance", SqlDbType.Decimal).Value = Convert.ToDecimal(txtBakiye.Text);
                    cmd.Parameters.Add("@country_id", SqlDbType.Int).Value = Convert.ToInt32(cmbUlke.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KullanicilariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserId.Text))
            {
                MessageBox.Show("Lütfen listeden silinecek bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili kullanıcıyı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        SqlCommand cmd = new SqlCommand("sp_User_Delete", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@user_id", SqlDbType.Int).Value = Convert.ToInt32(txtUserId.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    MessageBox.Show("Kullanıcı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KullanicilariListele();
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

        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKullanicilar.Rows[e.RowIndex];
                txtUserId.Text = satir.Cells["user_id"].Value.ToString();
                txtUsername.Text = satir.Cells["username"].Value.ToString();
                txtEmail.Text = satir.Cells["email"].Value.ToString();
                txtBakiye.Text = satir.Cells["wallet_balance"].Value.ToString();
                cmbUlke.Text = satir.Cells["country_name"].Value.ToString();
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("SELECT u.user_id, u.username, u.email, u.wallet_balance, c.country_name, u.register_date FROM Table_User u LEFT JOIN Table_Country c ON u.country_id = c.country_id WHERE u.username LIKE @ara", conn);
                cmd.Parameters.Add("@ara", SqlDbType.NVarChar, 50).Value = "%" + txtAra.Text.Trim() + "%";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKullanicilar.DataSource = dt;
            }
        }
    }
}
