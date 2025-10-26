using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyonu
{
    public partial class GirisForm : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=HastaneOtomasyon;Integrated Security=True");

        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            SqlCommand doktorCmd = new SqlCommand("SELECT * FROM Doktorlar WHERE tc = @tc AND Sifre = @Sifre", conn);
            doktorCmd.Parameters.AddWithValue("@tc", txtTCC.Text);
            doktorCmd.Parameters.AddWithValue("@Sifre", txtSifree.Text);

            SqlCommand hastaCmd = new SqlCommand("SELECT * FROM Hastalar WHERE Tc = @Tc AND Sifre = @Sifre", conn);
            hastaCmd.Parameters.AddWithValue("@Tc", txtTCC.Text);
            hastaCmd.Parameters.AddWithValue("@Sifre", txtSifree.Text);

            conn.Open();

            SqlDataReader drDoktor = doktorCmd.ExecuteReader();
            if (drDoktor.Read())
            {
                string tc = drDoktor["tc"].ToString();
                conn.Close();

                MessageBox.Show("Giriş başarılı (Doktor)");

                DoktorForm doktorForm = new DoktorForm(tc);  // TC'yi gönderiyoruz
                doktorForm.Show();
                this.Hide();
                return;
            }
            conn.Close();

            conn.Open();
            SqlDataReader drHasta = hastaCmd.ExecuteReader();
            if (drHasta.Read())
            {
                conn.Close();

                MessageBox.Show("Giriş başarılı (Hasta)");
                 SplashScreen Splash = new SplashScreen();
                 Splash.Show();

                this.Hide();
                return;
            }
            conn.Close();

            MessageBox.Show("Giriş başarısız. TC veya şifre hatalı.");
        }

        private void btnKayıtOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            HastaForm hasta = new HastaForm();
            hasta.Show();
            this.Hide();
        }

        private void txtSifree_TextChanged(object sender, EventArgs e)
        {
            txtSifree.UseSystemPasswordChar = true;
        }
    }
}
