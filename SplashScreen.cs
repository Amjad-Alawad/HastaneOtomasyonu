using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HastaneOtomasyonu
{
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void HastaBox_Click(object sender, EventArgs e)
        {
            RandevuForm form=new RandevuForm();
            form.Show();
            this.Hide();
        }

        private void DoktorBox_Click(object sender, EventArgs e)
        {
            DoktorForm form = new DoktorForm();
            form.Show();
            this.Hide();
        }

        private void SekreterBox_Click(object sender, EventArgs e)
        {
            SekreterForm form = new SekreterForm(); 
            form.Show();
            this.Hide();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {

        }
    }
}
