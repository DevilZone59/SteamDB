using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SteamOtomasyonu
{
    public partial class Form_Raporlar : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["SteamBaglanti"].ConnectionString;

        public Form_Raporlar()
        {
            InitializeComponent();
        }

        private void RaporGetir(string prosedurAdi)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand(prosedurAdi, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvRapor.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnPahali_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Ozel_EnPahaliOyun");
        }

        private void btnEnCokSatan_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Ozel_EnCokSatanOyun");
        }

        private void btnEnCokAlan_Click(object sender, EventArgs e)
        {
            RaporGetir("sp_Ozel_EnCokSatinAlanKullanici");
        }
    }
}
