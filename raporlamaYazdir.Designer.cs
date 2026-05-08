namespace SporMerkeziProgrami2024
{
    partial class raporyazdirForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.sporMerkeziProgramiDataSet = new SporMerkeziProgrami2024.SporMerkeziProgramiDataSet();
            this.sporMerkeziProgramiDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.programlarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.programlarTableAdapter = new SporMerkeziProgrami2024.SporMerkeziProgramiDataSetTableAdapters.programlarTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.sporMerkeziProgramiDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sporMerkeziProgramiDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.programlarBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.programlarBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "SporMerkeziProgrami2024.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(938, 621);
            this.reportViewer1.TabIndex = 38;
            // 
            // sporMerkeziProgramiDataSet
            // 
            this.sporMerkeziProgramiDataSet.DataSetName = "SporMerkeziProgramiDataSet";
            this.sporMerkeziProgramiDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sporMerkeziProgramiDataSetBindingSource
            // 
            this.sporMerkeziProgramiDataSetBindingSource.DataSource = this.sporMerkeziProgramiDataSet;
            this.sporMerkeziProgramiDataSetBindingSource.Position = 0;
            // 
            // programlarBindingSource
            // 
            this.programlarBindingSource.DataMember = "programlar";
            this.programlarBindingSource.DataSource = this.sporMerkeziProgramiDataSetBindingSource;
            // 
            // programlarTableAdapter
            // 
            this.programlarTableAdapter.ClearBeforeFill = true;
            // 
            // raporyazdirForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 621);
            this.Controls.Add(this.reportViewer1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "raporyazdirForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Raporlama & Yazdır";
            this.Load += new System.EventHandler(this.raporyazdirForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sporMerkeziProgramiDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sporMerkeziProgramiDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.programlarBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource sporMerkeziProgramiDataSetBindingSource;
        private SporMerkeziProgramiDataSet sporMerkeziProgramiDataSet;
        private System.Windows.Forms.BindingSource programlarBindingSource;
        private SporMerkeziProgramiDataSetTableAdapters.programlarTableAdapter programlarTableAdapter;
    }
}