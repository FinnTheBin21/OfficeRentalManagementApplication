
namespace Simpsons_6068
{
    partial class Form1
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
            //Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.DataTable1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.SimpsonsDataSet = new Simpsons_6068.SimpsonsDataSet();
            //this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.DataTable1TableAdapter = new Simpsons_6068.SimpsonsDataSetTableAdapters.DataTable1TableAdapter();
            this.bookingTableAdapter1 = new Simpsons_6068.SimpsonsDataSetTableAdapters.BookingTableAdapter();
            this.bookingTableAdapter2 = new Simpsons_6068.SimpsonsDataSetTableAdapters.BookingTableAdapter();
            this.fillBy2ToolStrip = new System.Windows.Forms.ToolStrip();
            this.bookingIDToolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.bookingIDToolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.fillBy2ToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.button11 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataTable1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SimpsonsDataSet)).BeginInit();
            this.fillBy2ToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // DataTable1BindingSource
            // 
            this.DataTable1BindingSource.DataMember = "DataTable1";
            this.DataTable1BindingSource.DataSource = this.SimpsonsDataSet;
            // 
            // SimpsonsDataSet
            // 
            this.SimpsonsDataSet.DataSetName = "SimpsonsDataSet";
            this.SimpsonsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            //
            /*
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.DataTable1BindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Simpsons_6068.BookingReport.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 75);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(800, 382);
            this.reportViewer1.TabIndex = 0;
            */
            // 
            // DataTable1TableAdapter
            // 
            this.DataTable1TableAdapter.ClearBeforeFill = true;
            // 
            // bookingTableAdapter1
            // 
            this.bookingTableAdapter1.ClearBeforeFill = true;
            // 
            // bookingTableAdapter2
            // 
            this.bookingTableAdapter2.ClearBeforeFill = true;
            // 
            // fillBy2ToolStrip
            // 
            this.fillBy2ToolStrip.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.fillBy2ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bookingIDToolStripLabel1,
            this.bookingIDToolStripTextBox1,
            this.fillBy2ToolStripButton});
            this.fillBy2ToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillBy2ToolStrip.Name = "fillBy2ToolStrip";
            this.fillBy2ToolStrip.Size = new System.Drawing.Size(800, 25);
            this.fillBy2ToolStrip.TabIndex = 2;
            this.fillBy2ToolStrip.Text = "fillBy2ToolStrip";
            // 
            // bookingIDToolStripLabel1
            // 
            this.bookingIDToolStripLabel1.Name = "bookingIDToolStripLabel1";
            this.bookingIDToolStripLabel1.Size = new System.Drawing.Size(65, 22);
            this.bookingIDToolStripLabel1.Text = "BookingID:";
            // 
            // bookingIDToolStripTextBox1
            // 
            this.bookingIDToolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bookingIDToolStripTextBox1.Name = "bookingIDToolStripTextBox1";
            this.bookingIDToolStripTextBox1.Size = new System.Drawing.Size(100, 25);
            // 
            // fillBy2ToolStripButton
            // 
            this.fillBy2ToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillBy2ToolStripButton.Name = "fillBy2ToolStripButton";
            this.fillBy2ToolStripButton.Size = new System.Drawing.Size(46, 22);
            this.fillBy2ToolStripButton.Text = "Search";
            this.fillBy2ToolStripButton.Click += new System.EventHandler(this.fillBy2ToolStripButton_Click);
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.OliveDrab;
            this.button11.BackgroundImage = global::Simpsons_6068.Properties.Resources.go_back_arrow1;
            this.button11.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button11.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button11.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button11.Location = new System.Drawing.Point(732, 12);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(56, 56);
            this.button11.TabIndex = 62;
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button15
            // 
            this.button15.BackColor = System.Drawing.Color.Olive;
            this.button15.BackgroundImage = global::Simpsons_6068.Properties.Resources.question_mark1;
            this.button15.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button15.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button15.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button15.Location = new System.Drawing.Point(670, 12);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(56, 56);
            this.button15.TabIndex = 61;
            this.button15.UseVisualStyleBackColor = false;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 458);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button15);
            //this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.fillBy2ToolStrip);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataTable1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SimpsonsDataSet)).EndInit();
            this.fillBy2ToolStrip.ResumeLayout(false);
            this.fillBy2ToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        
        //private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        
        private System.Windows.Forms.BindingSource DataTable1BindingSource;
        private SimpsonsDataSet SimpsonsDataSet;
        private SimpsonsDataSetTableAdapters.DataTable1TableAdapter DataTable1TableAdapter;
        private SimpsonsDataSetTableAdapters.BookingTableAdapter bookingTableAdapter1;
        private SimpsonsDataSetTableAdapters.BookingTableAdapter bookingTableAdapter2;
        private System.Windows.Forms.ToolStrip fillBy2ToolStrip;
        private System.Windows.Forms.ToolStripLabel bookingIDToolStripLabel1;
        private System.Windows.Forms.ToolStripTextBox bookingIDToolStripTextBox1;
        private System.Windows.Forms.ToolStripButton fillBy2ToolStripButton;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button15;
    }
}