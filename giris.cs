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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SporMerkeziProgrami2024
{
    public partial class girisForm : Form
    {
        public girisForm()
        {
            InitializeComponent();

            //Şifrenin girileceği textBox ın asterisk özelliğini ve max uzunluğunu belirttim.
                girisSifreTextBox.Text = "";
                girisSifreTextBox.PasswordChar = '*';
                girisSifreTextBox.MaxLength = 10;
            

        }

        //sql yani veritabanı bağlantısı yaptım.
        SqlConnection bag = new SqlConnection("Data Source=DESKTOP-3N9CN6H\\SQLEXPRESS;Initial Catalog=SporMerkeziProgrami;Integrated Security=True");

        //giriş butonuna çift tıklama ile click olayını çağırdım.
        private void girisGirisButton_Click(object sender, EventArgs e)
        {
            //kullanıcı adını ve şifresini veritabanından kontrol eden kodlar.
            //kullanıcı adı ve şifre bilgisi.
            string kullanici_ad = girisKullaniciAdTextBox.Text;
            string kullanici_sifre = girisSifreTextBox.Text;
            //sql sorgusu.
            string sql = "select * from kullanicilar where kullanici_ad='" + kullanici_ad + "' and kullanici_sifre = '" + kullanici_sifre + "'";

            SqlDataAdapter da = new SqlDataAdapter(sql, bag);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                anasayfaForm anaform = new anasayfaForm();
                anaform.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı Adı veya Şifre Hatalı.\n LÜTFEN TEKRAR DENEYİN", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Stop);

            }

          
        }

        
    }
}
    

