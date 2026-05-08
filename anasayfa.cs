using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporMerkeziProgrami2024
{
    public partial class anasayfaForm : Form
    {
        public anasayfaForm()
        {
            InitializeComponent();
        }

        //anasayfadan girişe geçmek için logonun bulunduğu pictureBox a çift tıklama ile click olayını çağırdım.
        private void anasayfaAnaPictureBox_Click(object sender, EventArgs e)
        {

            girisForm girisislemform = new girisForm();
            girisislemform.Show();
            this.Hide();

        }

        //anasayfadan üye işlemleri formuna geçmek için üye işlemleri butonuna çift tıklama ile click olayını çağırdım.
        private void anasayfaUyeIslemButton_Click(object sender, EventArgs e)
        {
            uyeForm uyeislemform = new uyeForm();
            uyeislemform.Show();
            this.Hide();

        }

        //anasayfadan eğitmen işlemleri formuna geçmek için eğitmenler butonuna çift tıklama ile click olayını çağırdım.
        private void anasayfaEgitmenlerButton_Click(object sender, EventArgs e)
        {
            egitmenForm egitmenislemform = new egitmenForm();
            egitmenislemform.Show();
            this.Hide();

        }

        //anasayfadan ders işlemleri formuna geçmek için dersler butonuna çift tıklama ile click olayını çağırdım.
        private void anasayfaDerslerButton_Click(object sender, EventArgs e)
        {
            dersForm dersislemform = new dersForm();
            dersislemform.Show();
            this.Hide();
        }

        //anasayfadan salon işlemleri formuna geçmek için salonlar butonuna çift tıklama ile click olayını çağırdım.
        private void anasayfaSalonlarButton_Click(object sender, EventArgs e)
        {
            salonForm salonislemform = new salonForm();
            salonislemform.Show();
            this.Hide();
        }

        //anasayfadan program işlemleri formuna geçmek için program butonuna çift tıklama ile click olayını çağırdım.
        private void anasayfaProgramButton_Click(object sender, EventArgs e)
        {
            programForm programislemform = new programForm();
            programislemform.Show();
            this.Hide();
        }

        
    }
}
