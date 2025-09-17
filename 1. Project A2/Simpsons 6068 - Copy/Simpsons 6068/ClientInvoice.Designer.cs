
namespace Simpsons_6068
{
    partial class ClientInvoice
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
            //Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.ClientBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.SimpsonsDataSet = new Simpsons_6068.SimpsonsDataSet();
            //this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ClientTableAdapter = new Simpsons_6068.SimpsonsDataSetTableAdapters.ClientTableAdapter();
            this.fillByToolStrip = new System.Windows.Forms.ToolStrip();
            this.clientIDToolStripLabel = new System.Windows.Forms.ToolStripLabel();
            this.clientIDToolStripTextBox = new System.Windows.Forms.ToolStripTextBox();
            this.fillByToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.button11 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ClientBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SimpsonsDataSet)).BeginInit();
            this.fillByToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ClientBindingSource
            // 
            this.ClientBindingSource.DataMember = "Client";
            this.ClientBindingSource.DataSource = this.SimpsonsDataSet;
            // 
            // SimpsonsDataSet
            // 
            this.SimpsonsDataSet.DataSetName = "SimpsonsDataSet";
            this.SimpsonsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            /*
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ClientBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Simpsons_6068.Client.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 74);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(800, 375);
            this.reportViewer1.TabIndex = 0;
            */
            // 
            // ClientTableAdapter
            // 
            this.ClientTableAdapter.ClearBeforeFill = true;
            // 
            // fillByToolStrip
            // 
            this.fillByToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientIDToolStripLabel,
            this.clientIDToolStripTextBox,
            this.fillByToolStripButton});
            this.fillByToolStrip.Location = new System.Drawing.Point(0, 0);
            this.fillByToolStrip.Name = "fillByToolStrip";
            this.fillByToolStrip.Size = new System.Drawing.Size(800, 25);
            this.fillByToolStrip.TabIndex = 2;
            this.fillByToolStrip.Text = "fillByToolStrip";
            // 
            // clientIDToolStripLabel
            // 
            this.clientIDToolStripLabel.Name = "clientIDToolStripLabel";
            this.clientIDToolStripLabel.Size = new System.Drawing.Size(50, 22);
            this.clientIDToolStripLabel.Text = "clientID:";
            // 
            // clientIDToolStripTextBox
            // 
            this.clientIDToolStripTextBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.clientIDToolStripTextBox.Name = "clientIDToolStripTextBox";
            this.clientIDToolStripTextBox.Size = new System.Drawing.Size(100, 25);
            // 
            // fillByToolStripButton
            // 
            this.fillByToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.fillByToolStripButton.Name = "fillByToolStripButton";
            this.fillByToolStripButton.Size = new System.Drawing.Size(46, 22);
            this.fillByToolStripButton.Text = "Search";
            this.fillByToolStripButton.Click += new System.EventHandler(this.fillByToolStripButton_Click);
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
            // ClientInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button11);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.fillByToolStrip);
            //this.Controls.Add(this.reportViewer1);
            this.Name = "ClientInvoice";
            this.Text = "ClientInvoice";
            this.Load += new System.EventHandler(this.ClientInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClientBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SimpsonsDataSet)).EndInit();
            this.fillByToolStrip.ResumeLayout(false);
            this.fillByToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource ClientBindingSource;
        private SimpsonsDataSet SimpsonsDataSet;
        private SimpsonsDataSetTableAdapters.ClientTableAdapter ClientTableAdapter;
        private System.Windows.Forms.ToolStrip fillByToolStrip;
        private System.Windows.Forms.ToolStripLabel clientIDToolStripLabel;
        private System.Windows.Forms.ToolStripTextBox clientIDToolStripTextBox;
        private System.Windows.Forms.ToolStripButton fillByToolStripButton;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button15;
    }
}