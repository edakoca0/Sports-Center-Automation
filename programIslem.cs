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
    public partial class programForm : Form
    {
        public programForm()
        {
            InitializeComponent();
        }

        //program işlemlerinden anasayfaya geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void programAnaPictureBox_Click(object sender, EventArgs e)
        {

            anasayfaForm anaform = new anasayfaForm();
            anaform.Show();
            this.Hide();

        }

        //program işlemlerinden üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void programUyeButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //program işlemlerinden eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void programEgitmenButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //program işlemlerinden ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void programDersButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //program işlemlerinden salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void programSalonButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void programProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        //program işlemlerinden raporlama ve yazdır formuna geçmek için raporlama ve yazdir butonuna çift tıklama ile click olayını çağırdım.
        private void programRaporVeYazdirButton_Click(object sender, EventArgs e)
        {
            raporyazdirForm raporveyazdirform = new raporyazdirForm();
            raporveyazdirform.Show();
            
        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

        //program formu yüklenirken...
        private void programForm_Load(object sender, EventArgs e)
        {
            programlari_listele();  // dataGridView e programları bütün bilgilerini getiren metot.
        }

        //program formu yüklenirken veritabanının programlar tablosundaki bütün alanları dataGridView de listeledim.
        void programlari_listele()
        {

            string sql = "select * from programlar";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            programListeleDataGridView.DataSource = tablo;

        }

        private void programKaydetButton_Click(object sender, EventArgs e)
        {
            if (programAdTextBox.Text == "" || programUyeIdTextBox.Text == "" || programEgitmenIdTextBox.Text == "" || programDersIdTextBox.Text == "" || programSalonIdTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {

                    bag.Open();
                    string sql = "insert into programlar values('" + programAdTextBox.Text + "','" + programTarihDateTimePicker.Text + "','" + programBasSaatiDateTimePicker.Text + "','" + programBitSaatiDateTimePicker.Text + "','" + programUyeIdTextBox.Text + "','" + programEgitmenIdTextBox.Text + "','" + programDersIdTextBox.Text + "','"+ programSalonIdTextBox.Text + "')";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Program Başarıyla Kaydedildi");
                    bag.Close();

                    //kayıttan sonra temizle
                    programIdTextBox.Text = "";
                    programAdTextBox.Text = "";
                    programTarihDateTimePicker.Text = "";
                    programBasSaatiDateTimePicker.Text = "";
                    programBitSaatiDateTimePicker.Text = "";
                    programUyeIdTextBox.Text = "";
                    programEgitmenIdTextBox.Text = "";
                    programDersIdTextBox.Text = "";
                    programSalonIdTextBox.Text = "";

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                programlari_listele(); //kayıttan sonra son durum 
            }
        }

        private void programTemizleButton_Click(object sender, EventArgs e)
        {
            programIdTextBox.Text = "";
            programAdTextBox.Text = "";
            programTarihDateTimePicker.Text = "";
            programBasSaatiDateTimePicker.Text = "";
            programBitSaatiDateTimePicker.Text = "";
            programUyeIdTextBox.Text = "";
            programEgitmenIdTextBox.Text = "";
            programDersIdTextBox.Text = "";
            programSalonIdTextBox.Text = "";
        }

        int id = 0;

        private void programListeleDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(programIdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[0].Value.ToString());
            programAdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[1].Value.ToString();
            programTarihDateTimePicker.Text = programListeleDataGridView.CurrentRow.Cells[2].Value.ToString();
            programBasSaatiDateTimePicker.Text = programListeleDataGridView.CurrentRow.Cells[3].Value.ToString();
            programBitSaatiDateTimePicker.Text = programListeleDataGridView.CurrentRow.Cells[4].Value.ToString();
            programUyeIdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[5].Value.ToString();
            programEgitmenIdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[6].Value.ToString();
            programDersIdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[7].Value.ToString();
            programSalonIdTextBox.Text = programListeleDataGridView.CurrentRow.Cells[8].Value.ToString();
        }

        private void programSilButton_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Silinecek Programı Seçiniz");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "delete from programlar where program_id='" + id + "'";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Program Başarıyla Silindi");
                    bag.Close();

                    //her işlemden sonra temizle
                    programIdTextBox.Text = "";
                    programAdTextBox.Text = "";
                    programTarihDateTimePicker.Text = "";
                    programBasSaatiDateTimePicker.Text = "";
                    programBitSaatiDateTimePicker.Text = "";
                    programUyeIdTextBox.Text = "";
                    programEgitmenIdTextBox.Text = "";
                    programDersIdTextBox.Text = "";
                    programSalonIdTextBox.Text = "";

                    programlari_listele(); //silindikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void programGuncelleButton_Click(object sender, EventArgs e)
        {
            if (id == 0 || programAdTextBox.Text == "" || programUyeIdTextBox.Text == "" || programEgitmenIdTextBox.Text == "" || programDersIdTextBox.Text == "" || programSalonIdTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "update programlar set program_adi='" + programAdTextBox.Text + "',tarih='" + programTarihDateTimePicker.Text + "',baslangic_saati='" + programBasSaatiDateTimePicker.Text + "',bitis_saati='" + programBitSaatiDateTimePicker.Text + "',uye_id='" + programUyeIdTextBox.Text + "',egitmen_id='" + programEgitmenIdTextBox.Text + "',ders_id='" + programDersIdTextBox.Text + "',salon_id='" + programSalonIdTextBox.Text + "' where program_id=" + id + ";";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Program Başarıyla Güncellendi");
                    bag.Close();

                    //her işlemden sonra temizle
                    programIdTextBox.Text = "";
                    programAdTextBox.Text = "";
                    programTarihDateTimePicker.Text = "";
                    programBasSaatiDateTimePicker.Text = "";
                    programBitSaatiDateTimePicker.Text = "";
                    programUyeIdTextBox.Text = "";
                    programEgitmenIdTextBox.Text = "";
                    programDersIdTextBox.Text = "";
                    programSalonIdTextBox.Text = "";

                    programlari_listele(); //güncellendikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }
        }

        private void programIdAraButton_Click(object sender, EventArgs e)
        {
            bag.Open();
            string sql = "select * from programlar where program_id like '%" + programIdTextBox.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            programListeleDataGridView.DataSource = dt;
            bag.Close();
        }

        private void programAraYenileButton_Click(object sender, EventArgs e)
        {
            programlari_listele();

            //her işlemden sonra temizle
            programIdTextBox.Text = "";
            programAdTextBox.Text = "";
            programTarihDateTimePicker.Text = "";
            programBasSaatiDateTimePicker.Text = "";
            programBitSaatiDateTimePicker.Text = "";
            programUyeIdTextBox.Text = "";
            programEgitmenIdTextBox.Text = "";
            programDersIdTextBox.Text = "";
            programSalonIdTextBox.Text = "";

        }


    }
}
