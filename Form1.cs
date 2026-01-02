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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-D1NE1FK\\SQLEXPRESS;Initial Catalog=Hastane;Integrated Security=True");

        public void temizle()
        {
            txtad.Clear();
            txtsoyad.Clear();
            mskdtc.Clear();
            cmbsehir.Text = "";
            txthastalık.Clear();
            txtid.Clear();

            if (radioButton1.Checked == true)
            {
                radioButton1.Checked = false;
            }
            if (radioButton2.Checked == true)
            {
                radioButton2.Checked = false;
            }
            if (radioButton3.Checked == true)
            {
                radioButton3.Checked = false;
            }
            if (radioButton4.Checked == true)
            {
                radioButton4.Checked = false;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {


        }
        private void hastaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'hastaneDataSet1.Hastane' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.hastaneTableAdapter.Fill(this.hastaneDataSet1.Hastane);
        }

        private void hakkımızdaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bu Proje Muhammed Berk Erkoyuncu Tarafından 25/09/2022 Tarihinde Tasarlamıştır", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            temizle();
        }

        private void btnkaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand kaydet = new SqlCommand(" insert into Hastane (HastaAd,HastaSoyad,HastaTc,HastaSehir,HastaCinsiyet,HastaMedeniHal,HastaHastalık) values (@v2,@v3,@v4,@v5,@v6,@v7,@v8)", baglanti);
            kaydet.Parameters.AddWithValue("@v2", txtad.Text);
            kaydet.Parameters.AddWithValue("@v3", txtsoyad.Text);
            kaydet.Parameters.AddWithValue("@v4", mskdtc.Text);
            kaydet.Parameters.AddWithValue("@v5", cmbsehir.Text);
            kaydet.Parameters.AddWithValue("@v6", lblcinsiyet.Text);
            kaydet.Parameters.AddWithValue("@v7", lblmedeni.Text);
            kaydet.Parameters.AddWithValue("@v8", txthastalık.Text);
            kaydet.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Hasta Eklendi...");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton1.Checked == true)
            {
                lblcinsiyet.Text = "True";
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton2.Checked == true)
            {
                lblcinsiyet.Text = "False";
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked == true)
            {
                lblmedeni.Text = "True";
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

            if (radioButton3.Checked == true)
            {
                lblmedeni.Text = "False";
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            int sec = dataGridView1.SelectedCells[0].RowIndex;
            txtid.Text = dataGridView1.Rows[sec].Cells[0].Value.ToString();
            txtad.Text = dataGridView1.Rows[sec].Cells[1].Value.ToString();
            txtsoyad.Text = dataGridView1.Rows[sec].Cells[2].Value.ToString();
            mskdtc.Text = dataGridView1.Rows[sec].Cells[3].Value.ToString();
            cmbsehir.Text = dataGridView1.Rows[sec].Cells[4].Value.ToString();
            lblcinsiyet.Text = dataGridView1.Rows[sec].Cells[5].Value.ToString();
            lblmedeni.Text = dataGridView1.Rows[sec].Cells[6].Value.ToString();
            txthastalık.Text = dataGridView1.Rows[sec].Cells[7].Value.ToString();

        }

        private void lblcinsiyet_Click(object sender, EventArgs e)
        {
            if (lblcinsiyet.Text == "True")
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;
            }

            if (lblcinsiyet.Text == "False")
            {
                radioButton1.Checked = false;
                radioButton2.Checked = true;
            }
        }

        private void lblmedeni_Click(object sender, EventArgs e)
        {
            if (lblmedeni.Text == "True")
            {
                radioButton3.Checked = false;
                radioButton4.Checked = true;
            }
            if (lblmedeni.Text == "False")
            {
                radioButton4.Checked = false;
                radioButton3.Checked = true;
            }
        }

        private void hastaSilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sil = new SqlCommand("Delete from Hastane where Hastaİd=@s1",baglanti);
            sil.Parameters.AddWithValue("@s1", txtid.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Hasta Kaydı Silinmiştir...");
        }

        private void hastaGüncelleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand guncelle = new SqlCommand("Update Hastane set  HastaAd=@a1,HastaSoyad=@a2,HastaTc=@a3,HastaSehir=@a4,HastaCinsiyet=@a5,HastaMedenihal=@a6,HastaHastalık=@a7 where Hastaİd=@a8",baglanti);
            guncelle.Parameters.AddWithValue("@a1", txtad.Text);
            guncelle.Parameters.AddWithValue("@a2", txtsoyad.Text);
            guncelle.Parameters.AddWithValue("@a3", mskdtc.Text);
            guncelle.Parameters.AddWithValue("@a4", cmbsehir.Text);
            guncelle.Parameters.AddWithValue("@a5", lblcinsiyet.Text);
            guncelle.Parameters.AddWithValue("@a6", lblmedeni.Text);
            guncelle.Parameters.AddWithValue("@a7", txthastalık.Text);
            guncelle.Parameters.AddWithValue("@a8", txtid.Text);
            guncelle.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Hasta Güncellendi");
        }

        private void raporlarıGörüntüleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Raporlar fr = new Raporlar();
            fr.Show();
        }

        private void grafiklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Grafikler frm = new Grafikler();
            frm.Show();
        }

        private void istatisliklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            İstatistikler frm = new İstatistikler();
            frm.Show();
        }
    }
}
