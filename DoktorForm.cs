using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyonu
{
    public partial class DoktorForm : Form
    {
        private string doktorTC;
        SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=HastaneOtomasyon;Integrated Security=True");

        public DoktorForm()
        {
        }

        public DoktorForm(string tc)
        {
            InitializeComponent();
            doktorTC = tc;
            this.Load += DoktorForm_Load;
        }

        private void DoktorForm_Load(object sender, EventArgs e)
        {
            
        }

        private void RandevulariGetir()
        {
            try
            {
                conn.Open();

                // 1. DoktorID'yi TC'ye göre al
                SqlCommand cmd = new SqlCommand("SELECT DoktorID FROM Doktorlar WHERE TC = @tc", conn);
                cmd.Parameters.AddWithValue("@tc", doktorTC);
                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Doktor bulunamadı!");
                    return;
                }

                int doktorID = Convert.ToInt32(result);

                // 2. Doktorun randevularını getir
                string query = @"
                    SELECT 
                        R.RandevuID,
                        H.Ad + ' ' + H.Soyad AS HastaAdSoyad,
                        R.TarihSaat,
                        R.SaatAraligi,
                        R.Sikayet
                    FROM 
                        Randevular R
                    JOIN Hastalar H ON R.HastaTC = H.TC
                    WHERE R.DoktorID = @doktorID
                    ORDER BY R.TarihSaat";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@doktorID", doktorID);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgRandevu.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnRandevu_Click(object sender, EventArgs e)
        {
            RandevulariGetir();
        }
    }
}
