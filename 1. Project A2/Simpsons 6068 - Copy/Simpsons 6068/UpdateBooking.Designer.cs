
namespace Simpsons_6068
{
    partial class UpdateBooking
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
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Edit = new System.Windows.Forms.TabPage();
            this.CBstorage = new System.Windows.Forms.CheckBox();
            this.CBmaintinance = new System.Windows.Forms.CheckBox();
            this.CBbroadband = new System.Windows.Forms.CheckBox();
            this.CBfood = new System.Windows.Forms.CheckBox();
            this.CBparking = new System.Windows.Forms.CheckBox();
            this.CBcleaning = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtDateoBookin = new System.Windows.Forms.DateTimePicker();
            this.dtStartdate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.NoClientSelected = new System.Windows.Forms.Button();
            this.txtOfficeID = new System.Windows.Forms.TextBox();
            this.txtClientID = new System.Windows.Forms.TextBox();
            this.txtBookingID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.txtSearchClient = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnUnselect = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.bookingTableAdapter1 = new Simpsons_6068.SimpsonsDataSetTableAdapters.BookingTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.Edit.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.OliveDrab;
            this.label2.Font = new System.Drawing.Font("Copperplate Gothic Bold", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(172, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(525, 41);
            this.label2.TabIndex = 1;
            this.label2.Text = "Search/update booking";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.OliveDrab;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(33, 148);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(551, 308);
            this.dataGridView1.TabIndex = 64;
            this.dataGridView1.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.selectClient);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pictureBox1.Location = new System.Drawing.Point(22, 139);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(570, 331);
            this.pictureBox1.TabIndex = 65;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::Simpsons_6068.Properties.Resources.finished_logo_medium_08_03_2022_;
            this.pictureBox4.Location = new System.Drawing.Point(3, -9);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(150, 151);
            this.pictureBox4.TabIndex = 66;
            this.pictureBox4.TabStop = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Edit);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(598, 104);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(672, 409);
            this.tabControl1.TabIndex = 67;
            // 
            // Edit
            // 
            this.Edit.BackColor = System.Drawing.Color.OliveDrab;
            this.Edit.Controls.Add(this.CBstorage);
            this.Edit.Controls.Add(this.CBmaintinance);
            this.Edit.Controls.Add(this.CBbroadband);
            this.Edit.Controls.Add(this.CBfood);
            this.Edit.Controls.Add(this.CBparking);
            this.Edit.Controls.Add(this.CBcleaning);
            this.Edit.Controls.Add(this.label5);
            this.Edit.Controls.Add(this.dtDateoBookin);
            this.Edit.Controls.Add(this.dtStartdate);
            this.Edit.Controls.Add(this.label17);
            this.Edit.Controls.Add(this.button2);
            this.Edit.Controls.Add(this.txtDuration);
            this.Edit.Controls.Add(this.NoClientSelected);
            this.Edit.Controls.Add(this.txtOfficeID);
            this.Edit.Controls.Add(this.txtClientID);
            this.Edit.Controls.Add(this.txtBookingID);
            this.Edit.Controls.Add(this.label8);
            this.Edit.Controls.Add(this.label7);
            this.Edit.Controls.Add(this.label4);
            this.Edit.Controls.Add(this.label3);
            this.Edit.Controls.Add(this.label1);
            this.Edit.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Edit.Location = new System.Drawing.Point(4, 31);
            this.Edit.Name = "Edit";
            this.Edit.Padding = new System.Windows.Forms.Padding(3);
            this.Edit.Size = new System.Drawing.Size(664, 374);
            this.Edit.TabIndex = 0;
            this.Edit.Text = "3";
            // 
            // CBstorage
            // 
            this.CBstorage.AutoSize = true;
            this.CBstorage.BackColor = System.Drawing.Color.CadetBlue;
            this.CBstorage.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBstorage.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBstorage.Location = new System.Drawing.Point(439, 244);
            this.CBstorage.Name = "CBstorage";
            this.CBstorage.Size = new System.Drawing.Size(224, 26);
            this.CBstorage.TabIndex = 84;
            this.CBstorage.Text = "StorageLockers";
            this.CBstorage.UseVisualStyleBackColor = false;
            // 
            // CBmaintinance
            // 
            this.CBmaintinance.AutoSize = true;
            this.CBmaintinance.BackColor = System.Drawing.Color.CadetBlue;
            this.CBmaintinance.Checked = true;
            this.CBmaintinance.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBmaintinance.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBmaintinance.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBmaintinance.Location = new System.Drawing.Point(439, 116);
            this.CBmaintinance.Name = "CBmaintinance";
            this.CBmaintinance.Size = new System.Drawing.Size(169, 26);
            this.CBmaintinance.TabIndex = 83;
            this.CBmaintinance.Text = "Maintinance";
            this.CBmaintinance.UseVisualStyleBackColor = false;
            // 
            // CBbroadband
            // 
            this.CBbroadband.AutoSize = true;
            this.CBbroadband.BackColor = System.Drawing.Color.CadetBlue;
            this.CBbroadband.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBbroadband.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBbroadband.Location = new System.Drawing.Point(439, 180);
            this.CBbroadband.Name = "CBbroadband";
            this.CBbroadband.Size = new System.Drawing.Size(157, 26);
            this.CBbroadband.TabIndex = 82;
            this.CBbroadband.Text = "Broadband";
            this.CBbroadband.UseVisualStyleBackColor = false;
            // 
            // CBfood
            // 
            this.CBfood.AutoSize = true;
            this.CBfood.BackColor = System.Drawing.Color.CadetBlue;
            this.CBfood.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBfood.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBfood.Location = new System.Drawing.Point(439, 148);
            this.CBfood.Name = "CBfood";
            this.CBfood.Size = new System.Drawing.Size(90, 26);
            this.CBfood.TabIndex = 81;
            this.CBfood.Text = "Food";
            this.CBfood.UseVisualStyleBackColor = false;
            // 
            // CBparking
            // 
            this.CBparking.AutoSize = true;
            this.CBparking.BackColor = System.Drawing.Color.CadetBlue;
            this.CBparking.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBparking.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBparking.Location = new System.Drawing.Point(439, 212);
            this.CBparking.Name = "CBparking";
            this.CBparking.Size = new System.Drawing.Size(118, 26);
            this.CBparking.TabIndex = 80;
            this.CBparking.Text = "Parking";
            this.CBparking.UseVisualStyleBackColor = false;
            // 
            // CBcleaning
            // 
            this.CBcleaning.AutoSize = true;
            this.CBcleaning.BackColor = System.Drawing.Color.CadetBlue;
            this.CBcleaning.Checked = true;
            this.CBcleaning.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBcleaning.Font = new System.Drawing.Font("Copperplate Gothic Light", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBcleaning.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.CBcleaning.Location = new System.Drawing.Point(439, 84);
            this.CBcleaning.Name = "CBcleaning";
            this.CBcleaning.Size = new System.Drawing.Size(135, 26);
            this.CBcleaning.TabIndex = 79;
            this.CBcleaning.Text = "Cleaning";
            this.CBcleaning.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.CadetBlue;
            this.label5.Font = new System.Drawing.Font("Copperplate Gothic Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(434, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(147, 30);
            this.label5.TabIndex = 73;
            this.label5.Text = "Services";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // dtDateoBookin
            // 
            this.dtDateoBookin.Enabled = false;
            this.dtDateoBookin.Location = new System.Drawing.Point(70, 168);
            this.dtDateoBookin.Name = "dtDateoBookin";
            this.dtDateoBookin.Size = new System.Drawing.Size(221, 28);
            this.dtDateoBookin.TabIndex = 32;
            // 
            // dtStartdate
            // 
            this.dtStartdate.Enabled = false;
            this.dtStartdate.Location = new System.Drawing.Point(70, 249);
            this.dtStartdate.Name = "dtStartdate";
            this.dtStartdate.Size = new System.Drawing.Size(221, 28);
            this.dtStartdate.TabIndex = 31;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label17.Location = new System.Drawing.Point(151, 228);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 18);
            this.label17.TabIndex = 20;
            this.label17.Text = "Start Date";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.OliveDrab;
            this.button2.Font = new System.Drawing.Font("Copperplate Gothic Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button2.Location = new System.Drawing.Point(296, 318);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(181, 38);
            this.button2.TabIndex = 18;
            this.button2.Text = "Update";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtDuration
            // 
            this.txtDuration.Enabled = false;
            this.txtDuration.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDuration.Location = new System.Drawing.Point(12, 84);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(155, 23);
            this.txtDuration.TabIndex = 13;
            // 
            // NoClientSelected
            // 
            this.NoClientSelected.BackColor = System.Drawing.Color.OliveDrab;
            this.NoClientSelected.Font = new System.Drawing.Font("Copperplate Gothic Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NoClientSelected.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.NoClientSelected.Location = new System.Drawing.Point(94, 318);
            this.NoClientSelected.Name = "NoClientSelected";
            this.NoClientSelected.Size = new System.Drawing.Size(181, 38);
            this.NoClientSelected.TabIndex = 19;
            this.NoClientSelected.Text = "Update";
            this.NoClientSelected.UseVisualStyleBackColor = false;
            this.NoClientSelected.Click += new System.EventHandler(this.NoClientSelected_Click);
            // 
            // txtOfficeID
            // 
            this.txtOfficeID.Enabled = false;
            this.txtOfficeID.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOfficeID.Location = new System.Drawing.Point(197, 84);
            this.txtOfficeID.Name = "txtOfficeID";
            this.txtOfficeID.Size = new System.Drawing.Size(155, 23);
            this.txtOfficeID.TabIndex = 12;
            // 
            // txtClientID
            // 
            this.txtClientID.Enabled = false;
            this.txtClientID.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClientID.Location = new System.Drawing.Point(197, 34);
            this.txtClientID.Name = "txtClientID";
            this.txtClientID.Size = new System.Drawing.Size(155, 23);
            this.txtClientID.TabIndex = 11;
            // 
            // txtBookingID
            // 
            this.txtBookingID.Enabled = false;
            this.txtBookingID.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookingID.Location = new System.Drawing.Point(12, 34);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(155, 23);
            this.txtBookingID.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(194, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 18);
            this.label8.TabIndex = 6;
            this.label8.Text = "OfficeID";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(133, 142);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 18);
            this.label7.TabIndex = 5;
            this.label7.Text = "DateOfBooking";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(9, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 18);
            this.label4.TabIndex = 2;
            this.label4.Text = "Duration";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(194, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "ClientID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Corbel", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(9, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "BookingID";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.txtSearchClient);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.button3);
            this.tabPage2.Controls.Add(this.txtSearch);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 31);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(664, 374);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Search";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(117, 226);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(113, 30);
            this.button1.TabIndex = 5;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtSearchClient
            // 
            this.txtSearchClient.Location = new System.Drawing.Point(6, 192);
            this.txtSearchClient.Name = "txtSearchClient";
            this.txtSearchClient.Size = new System.Drawing.Size(323, 28);
            this.txtSearchClient.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 168);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(282, 21);
            this.label12.TabIndex = 3;
            this.label12.Text = "Enter Client Second name";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(117, 86);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(113, 30);
            this.button3.TabIndex = 2;
            this.button3.Text = "Search";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(6, 52);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(323, 28);
            this.txtSearch.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(6, 28);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(183, 21);
            this.label11.TabIndex = 0;
            this.label11.Text = "Enter BookingID";
            // 
            // btnUnselect
            // 
            this.btnUnselect.BackColor = System.Drawing.Color.OliveDrab;
            this.btnUnselect.Font = new System.Drawing.Font("Copperplate Gothic Light", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnselect.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnUnselect.Location = new System.Drawing.Point(105, 493);
            this.btnUnselect.Name = "btnUnselect";
            this.btnUnselect.Size = new System.Drawing.Size(377, 41);
            this.btnUnselect.TabIndex = 69;
            this.btnUnselect.Text = "UnSelect";
            this.btnUnselect.UseVisualStyleBackColor = false;
            this.btnUnselect.Click += new System.EventHandler(this.btnUnselect_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.OliveDrab;
            this.btnSelect.Font = new System.Drawing.Font("Copperplate Gothic Light", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSelect.Location = new System.Drawing.Point(153, 493);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(377, 41);
            this.btnSelect.TabIndex = 68;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.OliveDrab;
            this.button4.BackgroundImage = global::Simpsons_6068.Properties.Resources.go_back_arrow1;
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button4.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button4.Location = new System.Drawing.Point(898, 22);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(56, 56);
            this.button4.TabIndex = 71;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Olive;
            this.button5.BackgroundImage = global::Simpsons_6068.Properties.Resources.question_mark1;
            this.button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button5.Font = new System.Drawing.Font("Copperplate Gothic Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button5.Location = new System.Drawing.Point(836, 22);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(56, 56);
            this.button5.TabIndex = 70;
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // bookingTableAdapter1
            // 
            this.bookingTableAdapter1.ClearBeforeFill = true;
            // 
            // UpdateBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CadetBlue;
            this.ClientSize = new System.Drawing.Size(1295, 589);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnUnselect);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.label2);
            this.Name = "UpdateBooking";
            this.Text = "UpdateBooking";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.Edit.ResumeLayout(false);
            this.Edit.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Edit;
        private System.Windows.Forms.DateTimePicker dtStartdate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button NoClientSelected;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.TextBox txtOfficeID;
        private System.Windows.Forms.TextBox txtClientID;
        private System.Windows.Forms.TextBox txtBookingID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtSearchClient;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnUnselect;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.DateTimePicker dtDateoBookin;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox CBstorage;
        private System.Windows.Forms.CheckBox CBmaintinance;
        private System.Windows.Forms.CheckBox CBbroadband;
        private System.Windows.Forms.CheckBox CBfood;
        private System.Windows.Forms.CheckBox CBparking;
        private System.Windows.Forms.CheckBox CBcleaning;
        private SimpsonsDataSetTableAdapters.BookingTableAdapter bookingTableAdapter1;
    }
}