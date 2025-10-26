using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyonu
{
    public partial class HastaForm : Form
    {
        public HastaForm()
        {
            InitializeComponent();
            this.Load += HastaForm_Load;
        }

        SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=HastaneOtomasyon;Integrated Security=True");

        private void HastaForm_Load(object sender, EventArgs e)
        {

                string query = "SELECT ID, CinsiyetAdi FROM Cinsiyetler";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCinsiyet.DataSource = dt;
                cmbCinsiyet.DisplayMember = "CinsiyetAdi";
                cmbCinsiyet.ValueMember = "ID";
        }

        private void HastalariListele()
        {
            string query = "SELECT Tc, Ad, Soyad, Telefon, DogumTarihi FROM Hastalar";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtTc.TextLength != 11)
            {
                MessageBox.Show("TC kimlik numarası 11 haneli olmalıdır.");
                return;
            }

            SqlCommand komut = new SqlCommand("INSERT INTO Hastalar(Tc, Ad, Soyad, Cinsiyet, Telefon, DogumTarihi, Sifre) VALUES (@Tc, @Ad, @Soyad, @Cinsiyet, @Telefon, @DogumTarihi, @Sifre)", conn);

            komut.Parameters.AddWithValue("@Tc", txtTc.Text);
            komut.Parameters.AddWithValue("@Ad", txtAd.Text);
            komut.Parameters.AddWithValue("@Soyad", txtSoyad.Text);
            komut.Parameters.AddWithValue("@Cinsiyet", cmbCinsiyet.Text);
            komut.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
            komut.Parameters.AddWithValue("@DogumTarihi", dogumTarihi.Value.Date);
            komut.Parameters.AddWithValue("@Sifre", txtSifre.Text);

            conn.Open();
            komut.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Kayıt başarıyla eklendi.");
            this.Hide();
            GirisForm giris=new GirisForm();
            giris.Show();
            this.Hide();
            HastalariListele();
        }


        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtTc.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            cmbCinsiyet.SelectedIndex = -1;
            dogumTarihi.Value = DateTime.Today;
        }

    }
}
