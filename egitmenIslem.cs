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
    public partial class egitmenForm : Form
    {
        public egitmenForm()
        {
            InitializeComponent();
        }

        //eğitmen işlemlerinden anasayfaya geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void egitmenAnaPictureBox_Click(object sender, EventArgs e)
        {

            anasayfaForm anaform = new anasayfaForm();
            anaform.Show();
            this.Hide();

        }

        //eğitmen işlemlerinden üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void egitmenUyeButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void egitmenEgitmenButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //egitmen işlemlerinden ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void egitmenDersButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //egitmen işlemlerinden salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void egitmenSalonButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //egitmen işlemlerinden program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void egitmenProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

        //eğitmen formu yüklenirken...
        private void egitmenForm_Load(object sender, EventArgs e)
        {
            //egitmenleri_listele();  
            dersleri_listele();
            cinsiyet_getir();    
        }

        
        void egitmenleri_listele()
        {

            string sql = "select * from egitmenler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            //egitmenListeleDataGridView.DataSource = tablo;

        }

        void dersleri_listele()
        {

            string sql = "select * from dersler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            egitmenListeleDataGridView.DataSource = tablo;

        }



        //eğitmen formu yüklenirken veritabanının eğitmenler tablosundan cinsiyet seçeneklerini comboBox a yükledim.
        //eğer tasarımda cinsiyet çeşitlerini eklersem bu aşağıdaki koda ve yukarda form load kısmındaki cinsiyet_getir(); metoduna ihtiyacım yok.
        void cinsiyet_getir()
        {
            string sql = "select distinct cinsiyet from egitmenler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            egitmenCinsiyetComboBox.DataSource = tablo;
            egitmenCinsiyetComboBox.DisplayMember = "cinsiyet";
        }

        private void egitmenKaydetButton_Click(object sender, EventArgs e)
        {
            if (egitmenAdTextBox.Text == "" || egitmenSoyadTextBox.Text == "" || egitmenDogumTarihiMaskedTextBox.Text == "" || egitmenTelNomaskedTextBox.Text == "" || egitmenEpostaTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {

                    bag.Open();
                    string sql = "insert into egitmenler values('" + egitmenAdTextBox.Text + "','" + egitmenSoyadTextBox.Text + "','" + egitmenDogumTarihiMaskedTextBox.Text + "','" + egitmenCinsiyetComboBox.Text + "','" + egitmenTelNomaskedTextBox.Text + "','" + egitmenEpostaTextBox.Text + "')";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Eğitmen Başarıyla Kaydedildi");
                    bag.Close();

                    //kayıttan sonra temizle
                    egitmenIdTextBox.Text = "";
                    egitmenAdTextBox.Text = "";
                    egitmenSoyadTextBox.Text = "";
                    egitmenDogumTarihiMaskedTextBox.Text = "";
                    egitmenCinsiyetComboBox.Text = "";
                    egitmenTelNomaskedTextBox.Text = "";
                    egitmenEpostaTextBox.Text = "";
                    

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                egitmenleri_listele(); //kayıttan sonra son durum 
            }
        }

        
        private void egitmenTemizleButton_Click(object sender, EventArgs e)
        {
            egitmenIdTextBox.Text = "";
            egitmenAdTextBox.Text = "";
            egitmenSoyadTextBox.Text = "";
            egitmenDogumTarihiMaskedTextBox.Text = "";
            egitmenCinsiyetComboBox.Text = "";
            egitmenTelNomaskedTextBox.Text = "";
            egitmenEpostaTextBox.Text = "";
        }

        int id = 0;

        private void egitmenListeleDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(egitmenIdTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[0].Value.ToString());
            egitmenAdTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[1].Value.ToString();
            egitmenSoyadTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[2].Value.ToString();
            egitmenDogumTarihiMaskedTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[3].Value.ToString();
            egitmenCinsiyetComboBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[4].Value.ToString();
            egitmenTelNomaskedTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[5].Value.ToString();
            egitmenEpostaTextBox.Text = egitmenListeleDataGridView.CurrentRow.Cells[6].Value.ToString();
        }

        private void egitmenSilButton_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Silinecek Eğitmeni Seçiniz");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "delete from egitmenler where egitmen_id='" + id + "'";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Eğitmen Başarıyla Silindi");
                    bag.Close();

                    //kayıttan sonra temizle
                    egitmenIdTextBox.Text = "";
                    egitmenAdTextBox.Text = "";
                    egitmenSoyadTextBox.Text = "";
                    egitmenDogumTarihiMaskedTextBox.Text = "";
                    egitmenCinsiyetComboBox.Text = "";
                    egitmenTelNomaskedTextBox.Text = "";
                    egitmenEpostaTextBox.Text = "";

                    egitmenleri_listele(); //kayıttan sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void egitmenGuncelleButton_Click(object sender, EventArgs e)
        {

            if (id == 0 || egitmenAdTextBox.Text == "" || egitmenSoyadTextBox.Text == "" || egitmenDogumTarihiMaskedTextBox.Text == "" || egitmenTelNomaskedTextBox.Text == "" || egitmenEpostaTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "update egitmenler set ad='" + egitmenAdTextBox.Text + "',soyad='" + egitmenSoyadTextBox.Text + "',dogum_tarihi='" + egitmenDogumTarihiMaskedTextBox.Text + "',cinsiyet='" + egitmenCinsiyetComboBox.Text + "',tel_no='" + egitmenTelNomaskedTextBox.Text + "',e_posta='" + egitmenEpostaTextBox.Text + "' where egitmen_id=" + id + ";";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Eğitmen Başarıyla Güncellendi");
                    bag.Close();

                    //kayıttan sonra temizle
                    egitmenIdTextBox.Text = "";
                    egitmenAdTextBox.Text = "";
                    egitmenSoyadTextBox.Text = "";
                    egitmenDogumTarihiMaskedTextBox.Text = "";
                    egitmenCinsiyetComboBox.Text = "";
                    egitmenTelNomaskedTextBox.Text = "";
                    egitmenEpostaTextBox.Text = "";

                    egitmenleri_listele(); //güncellendikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void egitmenIdAraButton_Click(object sender, EventArgs e)
        {

            bag.Open();
            string sql = "select * from egitmenler where egitmen_id like '%" + egitmenIdTextBox.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            egitmenListeleDataGridView.DataSource = dt;
            bag.Close();



        }

        //üye id aramadan sonra yenileme
        private void egitmenAraYenileButton_Click(object sender, EventArgs e)
        {
            egitmenleri_listele();

            //her işlemden sonra temizle
            egitmenIdTextBox.Text = "";
            egitmenAdTextBox.Text = "";
            egitmenSoyadTextBox.Text = "";
            egitmenDogumTarihiMaskedTextBox.Text = "";
            egitmenCinsiyetComboBox.Text = "";
            egitmenTelNomaskedTextBox.Text = "";
            egitmenEpostaTextBox.Text = "";
        }
    }
}
