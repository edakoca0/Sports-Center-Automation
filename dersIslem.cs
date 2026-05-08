using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;  //veritabanı bağlantısı için namespace e sınıf kütüphanesi ekledim.
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporMerkeziProgrami2024
{
    public partial class dersForm : Form
    {
        public dersForm()
        {
            InitializeComponent();
        }

        //ders işlemlerinden anasayfaya geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void dersAnaPictureBox_Click(object sender, EventArgs e)
        {

            anasayfaForm anaform = new anasayfaForm();
            anaform.Show();
            this.Hide();

        }

        //ders işlemlerinden üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void dersUyeButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //ders işlemlerinden eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void dersEgitmenButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void dersDersButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //ders işlemlerinden salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void dersSalonButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //ders işlemlerinden program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void dersProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

      
        private void dersForm_Load(object sender, EventArgs e)
        {
            //dersleri_listele();  
            egitmenleri_listele();
        }

        
        void dersleri_listele()
        {

            string sql = "select * from dersler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            //dersListeleDataGridView.DataSource = tablo;

        }

        void egitmenleri_listele()
        {

            string sql = "select * from egitmenler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            dersListeleDataGridView.DataSource = tablo;

        }

        private void dersKaydetButton_Click(object sender, EventArgs e)
        {
            if (dersAdTextBox.Text == "" || dersUcretTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {

                    bag.Open();
                    string sql = "insert into dersler values('" + dersAdTextBox.Text + "','" + dersUcretTextBox.Text + "')";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Ders Başarıyla Kaydedildi");
                    bag.Close();

                    //kayıttan sonra temizle
                    dersIdTextBox.Text = "";
                    dersAdTextBox.Text = "";
                    dersUcretTextBox.Text = "";
                    

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                 dersleri_listele(); //kayıttan sonra son durum 
            }


        }

        private void dersTemizleButton_Click(object sender, EventArgs e)
        {
            dersIdTextBox.Text = "";
            dersAdTextBox.Text = "";
            dersUcretTextBox.Text = "";
        }

        int id = 0;

        private void dersListeleDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(dersIdTextBox.Text = dersListeleDataGridView.CurrentRow.Cells[0].Value.ToString());
            dersAdTextBox.Text = dersListeleDataGridView.CurrentRow.Cells[1].Value.ToString();
            dersUcretTextBox.Text = dersListeleDataGridView.CurrentRow.Cells[2].Value.ToString();
        }

        private void dersSilButton_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Silinecek Dersi Seçiniz");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "delete from dersler where ders_id='" + id + "'";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Ders Başarıyla Silindi");
                    bag.Close();

                    //her işlemden sonra temizle
                    dersIdTextBox.Text = "";
                    dersAdTextBox.Text = "";
                    dersUcretTextBox.Text = "";

                    dersleri_listele(); //silindikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void dersGuncelleButton_Click(object sender, EventArgs e)
        {
            if (id == 0 || dersAdTextBox.Text == "" || dersUcretTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "update dersler set ders_adi='" + dersAdTextBox.Text + "',ucret='" + dersUcretTextBox.Text + "' where ders_id=" + id + ";";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Ders Başarıyla Güncellendi");
                    bag.Close();

                    //her işlemden sonra temizle
                    dersIdTextBox.Text = "";
                    dersAdTextBox.Text = "";
                    dersUcretTextBox.Text = "";

                    dersleri_listele(); //güncellendikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void dersIdAraButton_Click(object sender, EventArgs e)
        {
            bag.Open();
            string sql = "select * from dersler where ders_id like '%" + dersIdTextBox.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dersListeleDataGridView.DataSource = dt;
            bag.Close();
        }

        private void dersAraYenileButton_Click(object sender, EventArgs e)
        {
            dersleri_listele();

            dersIdTextBox.Text = "";
            dersAdTextBox.Text = "";
            dersUcretTextBox.Text = "";
        }


    }
}
