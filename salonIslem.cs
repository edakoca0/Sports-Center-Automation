using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; //veritabanı bağlantısı için namespace e sınıf kütüphanesi ekledim.
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporMerkeziProgrami2024
{
    public partial class salonForm : Form
    {
        public salonForm()
        {
            InitializeComponent();
        }

        //salon işlemlerinden anasayfaya geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void salonAnaPictureBox_Click(object sender, EventArgs e)
        {

            anasayfaForm anaform = new anasayfaForm();
            anaform.Show();
            this.Hide();

        }

        //salon işlemlerinden üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void salonUyeButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //salon işlemlerinden eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void salonEgitmenButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //salon işlemlerinden ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void salonDersButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void salonSalonButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //salon işlemlerinden program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void salonProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

        //salon formu yüklenirken...
        private void salonForm_Load(object sender, EventArgs e)
        {
            salonlari_listele();  // dataGridView e salonların bütün bilgilerini getiren metot.
            salonkonumlari_getir();    //comboBox a salonların konumlarını getiren metot.
        }

        //salon formu yüklenirken veritabanının salonlar tablosundaki bütün alanları dataGridView de listeledim.
        void salonlari_listele()
        {

            string sql = "select * from salonlar";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            salonListeleDataGridView.DataSource = tablo;

        }

        //salon formu yüklenirken veritabanının salonlar tablosundan salon konum seçeneklerini comboBox a yükledim.
        //eğer tasarımda salon çeşitlerini eklersem bu aşağıdaki koda ve yukarda form load kısmındaki salonkonumlari_getir(); metoduna ihtiyacım yok.
        void salonkonumlari_getir()
        {
            string sql = "select distinct salon_konum from salonlar";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            salonKonumComboBox.DataSource = tablo;
            salonKonumComboBox.DisplayMember = "salon_konum";
        }

        private void salonKaydetButton_Click(object sender, EventArgs e)
        {
            if (salonAdTextBox.Text == "" || salonKapasiteTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {

                    bag.Open();
                    string sql = "insert into salonlar values('" + salonAdTextBox.Text + "','" + salonKapasiteTextBox.Text + "','" + salonKonumComboBox.Text + "')";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Salon Başarıyla Kaydedildi");
                    bag.Close();

                    //kayıttan sonra temizle
                    salonIdTextBox.Text = "";
                    salonAdTextBox.Text = "";
                    salonKapasiteTextBox.Text = "";
                    salonKonumComboBox.Text = "";
                    

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                salonlari_listele(); //kayıttan sonra son durum 
            }
        }

        private void salonTemizleButton_Click(object sender, EventArgs e)
        {
            salonIdTextBox.Text = "";
            salonAdTextBox.Text = "";
            salonKapasiteTextBox.Text = "";
            salonKonumComboBox.Text = "";
        }

        int id = 0;

        private void salonListeleDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(salonIdTextBox.Text = salonListeleDataGridView.CurrentRow.Cells[0].Value.ToString());
            salonAdTextBox.Text = salonListeleDataGridView.CurrentRow.Cells[1].Value.ToString();
            salonKapasiteTextBox.Text = salonListeleDataGridView.CurrentRow.Cells[2].Value.ToString();
            salonKonumComboBox.Text = salonListeleDataGridView.CurrentRow.Cells[3].Value.ToString();
        }

        private void salonSilButton_Click(object sender, EventArgs e)
        {

            if (id == 0)
            {
                MessageBox.Show("Silinecek Salonu Seçiniz");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "delete from salonlar where salon_id='" + id + "'";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Salon Başarıyla Silindi");
                    bag.Close();

                    //her işlemden sonra temizle
                    salonIdTextBox.Text = "";
                    salonAdTextBox.Text = "";
                    salonKapasiteTextBox.Text = "";
                    salonKonumComboBox.Text = "";

                    salonlari_listele(); //silindikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void salonGuncelleButton_Click(object sender, EventArgs e)
        {
            if (id == 0 || salonAdTextBox.Text == "" || salonKapasiteTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "update salonlar set salon_adi='" + salonAdTextBox.Text + "',kapasite='"+ salonKapasiteTextBox.Text + "',salon_konum='" + salonKonumComboBox.Text + "' where salon_id=" + id + ";";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Salon Başarıyla Güncellendi");
                    bag.Close();

                    //her işlemden sonra temizle
                    salonIdTextBox.Text = "";
                    salonAdTextBox.Text = "";
                    salonKapasiteTextBox.Text = "";
                    salonKonumComboBox.Text = "";

                    salonlari_listele(); //güncellendikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void salonIdAraButton_Click(object sender, EventArgs e)
        {
            bag.Open();
            string sql = "select * from salonlar where salon_id like '%" + salonIdTextBox.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            salonListeleDataGridView.DataSource = dt;
            bag.Close();
        }

        private void salonAraYenileButton_Click(object sender, EventArgs e)
        {
            salonlari_listele();

            //her işlemden sonra temizle
            salonIdTextBox.Text = "";
            salonAdTextBox.Text = "";
            salonKapasiteTextBox.Text = "";
            salonKonumComboBox.Text = "";

        }


    }
}

