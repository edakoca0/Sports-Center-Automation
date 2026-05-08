using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; //veritabanı bağlantısı için namespace e sınıf kütüphanesi ekledim.
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SporMerkeziProgrami2024
{
    public partial class uyeForm : Form
    {
        public uyeForm()
        {
            InitializeComponent();
        }

        //üye işlemlerinden anasayfaya geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void uyeAnaPictureBox_Click(object sender, EventArgs e)
        {

            anasayfaForm anaform = new anasayfaForm();
            anaform.Show();
            this.Hide();

        }

        //üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void uyeUyeButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //üye işlemlerinden eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void uyeEgitmenButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //üye işlemlerinden ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void uyeDersButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //üye işlemlerinden salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void uyeSalonButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //üye işlemlerinden program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void uyeProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

        //üye formu yüklenirken...
        private void uyeForm_Load(object sender, EventArgs e)
        {
            uyeleri_listele();  // dataGridView e üyelerin bütün bilgilerini getiren metot.
            cinsiyet_getir();    //comboBox a cinsiyet getiren metot.
        }

        //üye formu yüklenirken veritabanının üyeler tablosundaki bütün alanları dataGridView de listeledim.
        void uyeleri_listele()
        {

            string sql = "select * from uyeler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            uyeListeleDataGridView.DataSource = tablo;

        }

        //üye formu yüklenirken veritabanının üyeler tablosundan cinsiyet seçeneklerini comboBox a yükledim.
        //eğer tasarımda cinsiyet çeşitlerini eklersem bu aşağıdaki koda ve yukarda form load kısmındaki cinsiyet_getir(); metoduna ihtiyacım yok.
        void cinsiyet_getir()
        {
            string sql = "select distinct cinsiyet from uyeler";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable tablo = new DataTable();
            da.Fill(tablo);
            uyeCinsiyetComboBox.DataSource = tablo;
            uyeCinsiyetComboBox.DisplayMember = "cinsiyet";
        }

        //üyelerin bilgileri girildikten sonra kaydet butonuna basınca veritabanındaki üyeler tablosuna kayıt olması ardından bu kaydın dataGridView de gözükcek.
        private void uyeKaydetButton_Click(object sender, EventArgs e)
        {

            if(uyeAdTextBox.Text==""|| uyeSoyadTextBox.Text==""|| uyeDogumTarihiMaskedTextBox.Text==""|| uyeTelNomaskedTextBox.Text==""|| uyeEpostaTextBox.Text==""|| uyeOlmaTarihMaskedTextBox.Text=="")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {

                    bag.Open();
                    string sql = "insert into uyeler values('" + uyeAdTextBox.Text + "','" + uyeSoyadTextBox.Text + "','" + uyeDogumTarihiMaskedTextBox.Text + "','" + uyeCinsiyetComboBox.Text + "','" + uyeTelNomaskedTextBox.Text + "','" + uyeEpostaTextBox.Text + "','" + uyeOlmaTarihMaskedTextBox.Text + "')";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Kaydedildi");
                    bag.Close();

                    //kayıttan sonra temizle
                    uyeIdTextBox.Text = "";
                    uyeAdTextBox.Text = "";
                    uyeSoyadTextBox.Text = "";
                    uyeDogumTarihiMaskedTextBox.Text = "";
                    uyeCinsiyetComboBox.Text = "";
                    uyeTelNomaskedTextBox.Text = "";
                    uyeEpostaTextBox.Text = "";
                    uyeOlmaTarihMaskedTextBox.Text = "";

                }
                catch(Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                uyeleri_listele(); //kayıttan sonra son durum 
            }

        }

        //bütün alanları temizle butonu
        private void uyeTemizleButton_Click(object sender, EventArgs e)
        {
            uyeIdTextBox.Text="";
            uyeAdTextBox.Text = "";
            uyeSoyadTextBox.Text = "";
            uyeDogumTarihiMaskedTextBox.Text = "";
            uyeCinsiyetComboBox.Text = "";
            uyeTelNomaskedTextBox.Text = "";
            uyeEpostaTextBox.Text = "";
            uyeOlmaTarihMaskedTextBox.Text = "";
            

        }

        int id = 0; // üye_id int olduğu için.

        //data grid view e çift tıkladım,data grid view e gelen bilgileri textboxa yazdırcaz, (buraya gelen bilgileri güncelle sil yaptım).
        private void uyeListeleDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            /*uyeListeleDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;*/ 
            //daha belirgin gözükmesini sağlıyor.

            id=Convert.ToInt32(uyeIdTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[0].Value.ToString());
            uyeAdTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[1].Value.ToString();
            uyeSoyadTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[2].Value.ToString();
            uyeDogumTarihiMaskedTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[3].Value.ToString();
            uyeCinsiyetComboBox.Text = uyeListeleDataGridView.CurrentRow.Cells[4].Value.ToString();
            uyeTelNomaskedTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[5].Value.ToString();
            uyeEpostaTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[6].Value.ToString();
            uyeOlmaTarihMaskedTextBox.Text = uyeListeleDataGridView.CurrentRow.Cells[7].Value.ToString();


        }

        //sil işlemi.
        private void uyeSilButton_Click(object sender, EventArgs e)
        {
            
            if(id==0)
            {
                MessageBox.Show("Silinecek Üyeyi Seçiniz");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "delete from uyeler where uye_id='" + id + "'";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Silindi");
                    bag.Close();

                    //her işlemden sonra temizle
                    uyeIdTextBox.Text = "";
                    uyeAdTextBox.Text = "";
                    uyeSoyadTextBox.Text = "";
                    uyeDogumTarihiMaskedTextBox.Text = "";
                    uyeCinsiyetComboBox.Text = "";
                    uyeTelNomaskedTextBox.Text = "";
                    uyeEpostaTextBox.Text = "";
                    uyeOlmaTarihMaskedTextBox.Text = "";

                    uyeleri_listele(); //silindikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                
            }
            

        }

        //güncelle işlemi.
        private void uyeGuncelleButton_Click(object sender, EventArgs e)
        {

            if (id == 0|| uyeAdTextBox.Text == "" || uyeSoyadTextBox.Text == "" || uyeDogumTarihiMaskedTextBox.Text == "" || uyeTelNomaskedTextBox.Text == "" || uyeEpostaTextBox.Text == "" || uyeOlmaTarihMaskedTextBox.Text == "")
            {
                MessageBox.Show("Eksik Bilgi");
            }
            else
            {
                try
                {
                    bag.Open();
                    string sql = "update uyeler set ad='" + uyeAdTextBox.Text + "',soyad='" + uyeSoyadTextBox.Text +"',dogum_tarihi='"+ uyeDogumTarihiMaskedTextBox.Text +"',cinsiyet='"+ uyeCinsiyetComboBox.Text +"',tel_no='"+ uyeTelNomaskedTextBox.Text + "',e_posta='"+ uyeEpostaTextBox.Text + "',uye_olma_tarihi='"+ uyeOlmaTarihMaskedTextBox.Text + "' where uye_id="+id+";";
                    SqlCommand komut = new SqlCommand(sql, bag);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Güncellendi");
                    bag.Close();

                    //her işlemden sonra temizle
                    uyeIdTextBox.Text = "";
                    uyeAdTextBox.Text = "";
                    uyeSoyadTextBox.Text = "";
                    uyeDogumTarihiMaskedTextBox.Text = "";
                    uyeCinsiyetComboBox.Text = "";
                    uyeTelNomaskedTextBox.Text = "";
                    uyeEpostaTextBox.Text = "";
                    uyeOlmaTarihMaskedTextBox.Text = "";

                    uyeleri_listele(); //güncellendikten sonra son durum 

                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }


            }



        }


     
        //üye id ile arama yapıp veri çekme
        private void uyeIdAraButton_Click(object sender, EventArgs e)
        {
            
            bag.Open();
            string sql = "select * from uyeler where uye_id like '%" + uyeIdTextBox.Text + "%'";
            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            uyeListeleDataGridView.DataSource = dt;
            bag.Close();
           


        }

        //üye id aramadan sonra yenileme
        private void uyeAraYenileButton_Click(object sender, EventArgs e)
        {
            uyeleri_listele();

            //her işlemden sonra temizle
            uyeIdTextBox.Text = "";
            uyeAdTextBox.Text = "";
            uyeSoyadTextBox.Text = "";
            uyeDogumTarihiMaskedTextBox.Text = "";
            uyeCinsiyetComboBox.Text = "";
            uyeTelNomaskedTextBox.Text = "";
            uyeEpostaTextBox.Text = "";
            uyeOlmaTarihMaskedTextBox.Text = "";
        }
    }
}
