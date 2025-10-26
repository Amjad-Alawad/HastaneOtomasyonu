using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaneOtomasyonu
{
    public partial class RandevuForm : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=.;Initial Catalog=HastaneOtomasyon;Integrated Security=True");

        public RandevuForm()
        {
            InitializeComponent();

            // Branş seçimi değiştiğinde doktorları listele
            listBrans.SelectedIndexChanged += ListBransSecildigindeDoktorGoster;
        }

        private void RandevuForm_Load(object sender, EventArgs e)
        {
            txtSaat.Items.Add("09:00 - 10:00");
            txtSaat.Items.Add("11:00 - 12:00");
            txtSaat.Items.Add("01:00 - 02:00");
            txtSaat.Items.Add("03:00 - 04:00");
            txtSaat.Items.Add("05:00 - 06:00");

            BransListele();
        }

        private void BransListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select BransID , BransAdi From Branslar", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            listBrans.DataSource = dt;
            listBrans.DisplayMember = "BransAdi";
            listBrans.ValueMember = "BransID";
            listBrans.SelectedIndex = -1;  // Başlangıçta seçili olmasın
        }

        private void ListBransSecildigindeDoktorGoster(object sender, EventArgs e)
        {
            if (listBrans.SelectedValue == null)
                return;

            int secilenBransID;
            if (!int.TryParse(listBrans.SelectedValue.ToString(), out secilenBransID))
                return;

            DoktorlariListele(secilenBransID);
        }

        private void DoktorlariListele(int bransID)
        {
            string sorgu = "SELECT DoktorID, Ad FROM Doktorlar WHERE BransID = @BransID";
            SqlDataAdapter da = new SqlDataAdapter(sorgu, conn);
            da.SelectCommand.Parameters.AddWithValue("@BransID", bransID);
            DataTable dt = new DataTable();
            da.Fill(dt);

            listDoktorlar.DataSource = dt;
            listDoktorlar.DisplayMember = "Ad";
            listDoktorlar.ValueMember = "DoktorID";
            listDoktorlar.SelectedIndex = -1; 
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTC.Text))
            {
                MessageBox.Show("Lütfen geçerli bir hasta sorgulayın");
                return;
            }

            if (listDoktorlar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir doktor seçiniz");
                return;
            }

            if (txtSaat.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen Saat Seçiniz");
                return;
            }

            conn.Open();

            if (!HastaVarMi(txtTC.Text.Trim()))
            {
                MessageBox.Show("Hasta kaydı bulunamadı, önce kayıt yapmalısınız.");
                conn.Close();
                return;
            }

            var hastaBilgisi = HastaBilgisiGetir(txtTC.Text.Trim());

           
            if (!string.Equals(hastaBilgisi.ad, txtAD.Text.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Girilen hasta adı, TC numarasına kayıtlı hasta adı ile eşleşmiyor.");
                conn.Close();
                return;
            }

            DateTime tarih = Tarih.Value.Date;

            SqlCommand cmd = new SqlCommand("INSERT INTO Randevular(HastaTC, DoktorID, TarihSaat, SaatAraligi, Sikayet, HastaAd) " +
                                            "VALUES(@HastaTC, @DoktorID, @TarihSaat, @SaatAraligi, @Sikayet, @HastaAd)", conn);


            cmd.Parameters.AddWithValue("@HastaTC", txtTC.Text);
            cmd.Parameters.AddWithValue("@HastaAd", hastaBilgisi.ad);
            cmd.Parameters.AddWithValue("@DoktorID", listDoktorlar.SelectedValue);
            cmd.Parameters.AddWithValue("@TarihSaat", tarih);
            cmd.Parameters.AddWithValue("@SaatAraligi", txtSaat.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Sikayet", txtAcıklama.Text);

            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Randevu başarıyla kaydedildi.");

            txtTC.Clear();
            txtAD.Clear();
            listBrans.ClearSelected();
            listDoktorlar.ClearSelected();
            Tarih.Value=DateTime.Now;
            txtAcıklama.Clear();
            txtSaat.ClearSelected();
        }


        private bool HastaVarMi(string tc)
        {
            

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Hastalar WHERE TC = @TC", conn);
            cmd.Parameters.AddWithValue("@TC", tc);
            int count = (int)cmd.ExecuteScalar();    

            return count > 0;
        }

        private (string ad, string soyad) HastaBilgisiGetir(string tc)
        {
            
            SqlCommand cmd = new SqlCommand("SELECT Ad, Soyad FROM Hastalar WHERE TC = @TC", conn);
            cmd.Parameters.AddWithValue("@TC", tc);
            SqlDataReader dr = cmd.ExecuteReader();

            string ad = "", soyad = "";
            if (dr.Read())
            {
                ad = dr["Ad"].ToString();
                soyad = dr["Soyad"].ToString();
            }
            dr.Close();
            
            return (ad, soyad);
        }

    }
}
