namespace Hast
{
    partial class Raporlar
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
            this.hastaneDataSet2 = new Hast.HastaneDataSet2();
            this.hastaneBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.hastaneTableAdapter = new Hast.HastaneDataSet2TableAdapters.HastaneTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.hastaneDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hastaneBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.hastaneBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Hast.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(733, 528);
            this.reportViewer1.TabIndex = 0;
            // 
            // hastaneDataSet2
            // 
            this.hastaneDataSet2.DataSetName = "HastaneDataSet2";
            this.hastaneDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // hastaneBindingSource
            // 
            this.hastaneBindingSource.DataMember = "Hastane";
            this.hastaneBindingSource.DataSource = this.hastaneDataSet2;
            // 
            // hastaneTableAdapter
            // 
            this.hastaneTableAdapter.ClearBeforeFill = true;
            // 
            // Raporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(733, 528);
            this.Controls.Add(this.reportViewer1);
            this.Name = "Raporlar";
            this.Text = "Raporlar";
            this.Load += new System.EventHandler(this.Raporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.hastaneDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hastaneBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private HastaneDataSet2 hastaneDataSet2;
        private System.Windows.Forms.BindingSource hastaneBindingSource;
        private HastaneDataSet2TableAdapters.HastaneTableAdapter hastaneTableAdapter;
    }
}