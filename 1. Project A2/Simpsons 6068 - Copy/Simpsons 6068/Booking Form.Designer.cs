
namespace Simpsons_6068
{
    partial class Booking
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
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.MonthSelect = new System.Windows.Forms.DateTimePicker();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Search = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtClientID = new System.Windows.Forms.TextBox();
            this.select = new System.Windows.Forms.Button();
            this.unselect = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.epDuration = new System.Windows.Forms.ErrorProvider(this.components);
            this.epStartMonth = new System.Windows.Forms.ErrorProvider(this.components);
            this.epClientID = new System.Windows.Forms.ErrorProvider(this.components);
            this.lsvOffice = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnBack = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.CBcleaning = new System.Windows.Forms.CheckBox();
            this.CBparking = new System.Windows.Forms.CheckBox();
            this.CBbroadband = new System.Windows.Forms.CheckBox();
            this.CBfood = new System.Windows.Forms.CheckBox();
            this.CBstorage = new System.Windows.Forms.CheckBox();
            this.CBmaintinance = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epStartMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.epClientID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.OliveDrab;
            this.label1.Font = new System.Drawing.Font("Copperplate Gothic Bold", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Location = new System.Drawing.Point(338, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "Book Now";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.OliveDrab;
            this.label4.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(585, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(179, 21);
            this.label4.TabIndex = 36;
            this.label4.Text = "Length (months)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.OliveDrab;
            this.label2.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(98, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 21);
            this.label2.TabIndex = 38;
            this.label2.Text = "Start month";
            // 
            // MonthSelect
            // 
            this.MonthSelect.Location = new System.Drawing.Point(102, 157);
            this.MonthSelect.MinDate = new System.DateTime(1944, 6, 1, 0, 0, 0, 0);
            this.MonthSelect.Name = "MonthSelect";
            this.MonthSelect.Size = new System.Drawing.Size(212, 20);
            this.MonthSelect.TabIndex = 39;
            this.MonthSelect.Value = new System.DateTime(2022, 1, 1, 0, 0, 0, 0);
            // 
            // txtDuration
            // 
            this.txtDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDuration.Location = new System.Drawing.Point(589, 155);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(180, 22);
            this.txtDuration.TabIndex = 40;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.OliveDrab;
            this.pictureBox1.Location = new System.Drawing.Point(65, 336);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(593, 178);
            this.pictureBox1.TabIndex = 56;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.OliveDrab;
            this.label3.Font = new System.Drawing.Font("Copperplate Gothic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(248, 297);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(236, 26);
            this.label3.TabIndex = 57;
            this.label3.Text = "available rooms";
            // 
            // Search
            // 
            this.Search.BackColor = System.Drawing.Color.OliveDrab;
            this.Search.Font = new System.Drawing.Font("Copperplate Gothic Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.Search.Location = new System.Drawing.Point(299, 199);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(281, 40);
            this.Search.TabIndex = 58;
            this.Search.Text = "Search";
            this.Search.UseVisualStyleBackColor = false;
            this.Search.Click += new System.EventHandler(this.Search_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.OliveDrab;
            this.label5.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(393, 129);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 21);
            this.label5.TabIndex = 59;
            this.label5.Text = "ClientID";
            // 
            // txtClientID
            // 
            this.txtClientID.Location = new System.Drawing.Point(390, 160);
            this.txtClientID.Name = "txtClientID";
            this.txtClientID.Size = new System.Drawing.Size(142, 20);
            this.txtClientID.TabIndex = 60;
            // 
            // select
            // 
            this.select.BackColor = System.Drawing.Color.OliveDrab;
            this.select.Font = new System.Drawing.Font("Copperplate Gothic Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.select.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.select.Location = new System.Drawing.Point(465, 530);
            this.select.Name = "select";
            this.select.Size = new System.Drawing.Size(132, 50);
            this.select.TabIndex = 61;
            this.select.Text = "select";
            this.select.UseVisualStyleBackColor = false;
            this.select.Click += new System.EventHandler(this.select_Click);
            // 
            // unselect
            // 
            this.unselect.BackColor = System.Drawing.Color.OliveDrab;
            this.unselect.Font = new System.Drawing.Font("Copperplate Gothic Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.unselect.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.unselect.Location = new System.Drawing.Point(465, 530);
            this.unselect.Name = "unselect";
            this.unselect.Size = new System.Drawing.Size(132, 50);
            this.unselect.TabIndex = 62;
            this.unselect.Text = "unselect";
            this.unselect.UseVisualStyleBackColor = false;
            this.unselect.Click += new System.EventHandler(this.unselect_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.OliveDrab;
            this.button1.Font = new System.Drawing.Font("Copperplate Gothic Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.button1.Location = new System.Drawing.Point(102, 532);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(271, 48);
            this.button1.TabIndex = 63;
            this.button1.Text = "Book";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // epDuration
            // 
            this.epDuration.ContainerControl = this;
            // 
            // epStartMonth
            // 
            this.epStartMonth.ContainerControl = this;
            // 
            // epClientID
            // 
            this.epClientID.ContainerControl = this;
            // 
            // lsvOffice
            // 
            this.lsvOffice.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lsvOffice.CausesValidation = false;
            this.lsvOffice.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lsvOffice.Font = new System.Drawing.Font("Copperplate Gothic Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsvOffice.HideSelection = false;
            this.lsvOffice.Location = new System.Drawing.Point(74, 344);
            this.lsvOffice.Name = "lsvOffice";
            this.lsvOffice.Size = new System.Drawing.Size(572, 162);
            this.lsvOffice.TabIndex = 65;
            this.lsvOffice.UseCompatibleStateImageBehavior = false;
            this.lsvOffice.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.lsvOffice_ItemCheck);
            this.lsvOffice.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lsvOffice_ItemChecked);
            this.lsvOffice.SelectedIndexChanged += new System.EventHandler(this.lsvOffice_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Office ID";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Description";
            this.columnHeader2.Width = 140;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Max Months";
            this.columnHeader3.Width = 140;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Price per day";
            this.columnHeader4.Width = 160;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.OliveDrab;
            this.btnBack.BackgroundImage = global::Simpsons_6068.Properties.Resources.go_back_arrow1;
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBack.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnBack.Location = new System.Drawing.Point(880, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(56, 56);
            this.btnBack.TabIndex = 69;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.Olive;
            this.btnHelp.BackgroundImage = global::Simpsons_6068.Properties.Resources.question_mark1;
            this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHelp.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelp.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnHelp.Location = new System.Drawing.Point(818, 12);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(56, 56);
            this.btnHelp.TabIndex = 68;
            this.btnHelp.UseVisualStyleBackColor = false;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::Simpsons_6068.Properties.Resources.finished_logo_medium_08_03_2022_;
            this.pictureBox4.Location = new System.Drawing.Point(0, -11);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(150, 151);
            this.pictureBox4.TabIndex = 70;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.OliveDrab;
            this.pictureBox2.Location = new System.Drawing.Point(684, 227);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(253, 288);
            this.pictureBox2.TabIndex = 71;
            this.pictureBox2.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.CadetBlue;
            this.label6.Font = new System.Drawing.Font("Copperplate Gothic Bold", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label6.Location = new System.Drawing.Point(709, 245);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(202, 41);
            this.label6.TabIndex = 72;
            this.label6.Text = "Services";
            // 
            // CBcleaning
            // 
            this.CBcleaning.AutoSize = true;
            this.CBcleaning.Checked = true;
            this.CBcleaning.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBcleaning.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBcleaning.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBcleaning.Location = new System.Drawing.Point(706, 303);
            this.CBcleaning.Name = "CBcleaning";
            this.CBcleaning.Size = new System.Drawing.Size(135, 26);
            this.CBcleaning.TabIndex = 73;
            this.CBcleaning.Text = "Cleaning";
            this.CBcleaning.UseVisualStyleBackColor = true;
            // 
            // CBparking
            // 
            this.CBparking.AutoSize = true;
            this.CBparking.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBparking.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBparking.Location = new System.Drawing.Point(706, 431);
            this.CBparking.Name = "CBparking";
            this.CBparking.Size = new System.Drawing.Size(118, 26);
            this.CBparking.TabIndex = 74;
            this.CBparking.Text = "Parking";
            this.CBparking.UseVisualStyleBackColor = true;
            // 
            // CBbroadband
            // 
            this.CBbroadband.AutoSize = true;
            this.CBbroadband.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBbroadband.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBbroadband.Location = new System.Drawing.Point(706, 399);
            this.CBbroadband.Name = "CBbroadband";
            this.CBbroadband.Size = new System.Drawing.Size(157, 26);
            this.CBbroadband.TabIndex = 76;
            this.CBbroadband.Text = "Broadband";
            this.CBbroadband.UseVisualStyleBackColor = true;
            // 
            // CBfood
            // 
            this.CBfood.AutoSize = true;
            this.CBfood.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBfood.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBfood.Location = new System.Drawing.Point(706, 367);
            this.CBfood.Name = "CBfood";
            this.CBfood.Size = new System.Drawing.Size(90, 26);
            this.CBfood.TabIndex = 75;
            this.CBfood.Text = "Food";
            this.CBfood.UseVisualStyleBackColor = true;
            // 
            // CBstorage
            // 
            this.CBstorage.AutoSize = true;
            this.CBstorage.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBstorage.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBstorage.Location = new System.Drawing.Point(706, 463);
            this.CBstorage.Name = "CBstorage";
            this.CBstorage.Size = new System.Drawing.Size(224, 26);
            this.CBstorage.TabIndex = 78;
            this.CBstorage.Text = "StorageLockers";
            this.CBstorage.UseVisualStyleBackColor = true;
            // 
            // CBmaintinance
            // 
            this.CBmaintinance.AutoSize = true;
            this.CBmaintinance.Checked = true;
            this.CBmaintinance.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBmaintinance.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBmaintinance.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBmaintinance.Location = new System.Drawing.Point(706, 335);
            this.CBmaintinance.Name = "CBmaintinance";
            this.CBmaintinance.Size = new System.Drawing.Size(169, 26);
            this.CBmaintinance.TabIndex = 77;
            this.CBmaintinance.Text = "Maintinance";
            this.CBmaintinance.UseVisualStyleBackColor = true;
            // 
            // Booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(948, 603);
            this.Controls.Add(this.CBstorage);
            this.Controls.Add(this.CBmaintinance);
            this.Controls.Add(this.CBbroadband);
            this.Controls.Add(this.CBfood);
            this.Controls.Add(this.CBparking);
            this.Controls.Add(this.CBcleaning);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.lsvOffice);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.select);
            this.Controls.Add(this.txtClientID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtDuration);
            this.Controls.Add(this.MonthSelect);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.unselect);
            this.Controls.Add(this.pictureBox4);
            this.Name = "Booking";
            this.Text = "Booking";
            this.Load += new System.EventHandler(this.Booking_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epStartMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.epClientID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker MonthSelect;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button Search;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtClientID;
        private System.Windows.Forms.Button select;
        private System.Windows.Forms.Button unselect;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ErrorProvider epDuration;
        private System.Windows.Forms.ErrorProvider epStartMonth;
        private System.Windows.Forms.ErrorProvider epClientID;
        private System.Windows.Forms.ListView lsvOffice;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.CheckBox CBcleaning;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.CheckBox CBstorage;
        private System.Windows.Forms.CheckBox CBmaintinance;
        private System.Windows.Forms.CheckBox CBbroadband;
        private System.Windows.Forms.CheckBox CBfood;
        private System.Windows.Forms.CheckBox CBparking;
    }
}