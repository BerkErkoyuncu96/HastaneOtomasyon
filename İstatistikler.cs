using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Hast
{
    public partial class İstatistikler : Form
    {
        public İstatistikler()
        {
            InitializeComponent();
        }

        private void İstatistikler_Load(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection("\r\nData Source=DESKTOP-D1NE1FK\\SQLEXPRESS;Initial Catalog=Hastane;Integrated Security=True");

            // Toplam hasta sayısı:
            baglanti.Open();
            SqlCommand k1 = new SqlCommand("select count(*) from Hastane",baglanti);
            SqlDataReader c1 = k1.ExecuteReader();
            while (c1.Read())
            {
                lbltoplamhasta.Text = c1[0].ToString();
            }
            baglanti.Close();

            //Evli Hasta Sayısı:
            baglanti.Open();
            SqlCommand k2 = new SqlCommand("select count(*) from Hastane where HastaMedenihal=1", baglanti);
            SqlDataReader c2 = k2.ExecuteReader();
            while (c2.Read())
            {
                lblevlihasta.Text = c2[0].ToString();
            }
            baglanti.Close();


            // Bekar Hasta Sayısı:
            baglanti.Open();
            SqlCommand k3 = new SqlCommand("select count(*) from Hastane where HastaMedenihal=0", baglanti);
            SqlDataReader c3 = k3.ExecuteReader();
            while (c3.Read())
            {
                lblbekarhasta.Text = c3[0].ToString();
            }
            baglanti.Close();

            //Erkek Hasta Sayısı:
            baglanti.Open();
            SqlCommand k4 = new SqlCommand("select count(*) from Hastane where HastaCinsiyet=1", baglanti);
            SqlDataReader c4 = k4.ExecuteReader();
            while (c4.Read())
            {
                lblerkekhasta.Text = c4[0].ToString();
            }
            baglanti.Close();

            //Kadın Hasta Sayısı:
            baglanti.Open();
            SqlCommand k5 = new SqlCommand("select count(*) from Hastane where HastaCinsiyet=0",baglanti);
            SqlDataReader c5 = k5.ExecuteReader();
            while (c5.Read())
            {
                lblkadınhasta.Text = c5[0].ToString();
            }
            baglanti.Close();

            //Farklı Şehir Sayısı:
            baglanti.Open();
            SqlCommand k6 = new SqlCommand("select count(distinct(HastaSehir)) from Hastane",baglanti);
            SqlDataReader c6 = k6.ExecuteReader();
            while (c6.Read())
            {
                lblfarklısehir.Text = c6[0].ToString();
            }
            baglanti.Close();
        }
    }
}
