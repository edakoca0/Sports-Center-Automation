using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; 
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporMerkeziProgrami2024
{
    public partial class raporyazdirForm : Form
    {
        public raporyazdirForm()
        {
            InitializeComponent();
        }

        //Bu kod satırı program raporlama tablosuna veri yükler.
        private void raporyazdirForm_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'sporMerkeziProgramiDataSet.programlar' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.programlarTableAdapter.Fill(this.sporMerkeziProgramiDataSet.programlar);

            this.reportViewer1.RefreshReport();

        }

        
    }
}
