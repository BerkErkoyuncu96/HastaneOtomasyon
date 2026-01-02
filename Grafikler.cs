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
    public partial class Grafikler : Form
    {
        public Grafikler()
        {
            InitializeComponent();
        }

        private void Grafikler_Load(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-D1NE1FK\\SQLEXPRESS;Initial Catalog=Hastane;Integrated Security=True");


            //grafik 1:
            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("select HastaSehir , count(*) from Hastane group by HastaSehir",baglanti);
            SqlDataReader calıstır1 = komut1.ExecuteReader();
            while (calıstır1.Read())
            {
                chart1.Series["Şehirlere Oranla Hastalar"].Points.AddXY(calıstır1[0], calıstır1[1]);
            }

            baglanti.Close();

            //grafik 2:
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("select Hastahastalık ,count(*) from Hastane group by HastaHastalık", baglanti);
            SqlDataReader calistir2 = komut2.ExecuteReader();
            while (calistir2.Read())
            {
                chart2.Series["Hastalık Oranına Göre Hastalar"].Points.AddXY(calistir2[0], calistir2[1]);
            }
            baglanti.Close();

            //grafik 3:
            baglanti.Open();
            SqlCommand komut3 = new SqlCommand("select HastaCinsiyet ,count(*) from Hastane group by HastaCinsiyet", baglanti);
            SqlDataReader calistir3 = komut3.ExecuteReader();
            while (calistir3.Read())
            {
                chart3.Series["Cinsiyete Oranla Hastalar"].Points.AddXY(calistir3[0], calistir3[1]);
            }
            baglanti.Close();

            //grafik 4:
            baglanti.Open();
            SqlCommand komut4 = new SqlCommand("select HastaMedenihal ,count(*) from Hastane group by HastaMedenihal", baglanti);
            SqlDataReader calistir4 = komut4.ExecuteReader();
            while (calistir4.Read())
            {
                chart4.Series["Medeni Hal Oranıyla Hastalar"].Points.AddXY(calistir4[0], calistir4[1]);
            }
            baglanti.Close();
        }
    }
}
