using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simpsons_6068
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        
        private void btnEnter_Click(object sender, EventArgs e)
        {
            this.Hide();
            EnterClientDetails EnterC = new EnterClientDetails();
            EnterC.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ClientSearch EnterC = new ClientSearch();
            EnterC.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateClient EnterC = new UpdateClient();
            EnterC.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Booking EnterC = new Booking();
            EnterC.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Invoice Invoicefrm = new Invoice();
            Invoicefrm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Payment Paymentfrm = new Payment();
            Paymentfrm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateBooking updatebckfm = new UpdateBooking();
            updatebckfm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateStaff staffUpdateFrm = new UpdateStaff();
            staffUpdateFrm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            EnterStaffDetails staffFrm = new EnterStaffDetails();
            staffFrm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            VeiwAllPayments viewpaymentsfrm = new VeiwAllPayments();
            viewpaymentsfrm.Show();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            menuBtn.FlatStyle = FlatStyle.Flat;
            menuBtn.FlatAppearance.BorderSize = 0;
            menuBtn.FlatAppearance.BorderColor = Color.FromArgb(0, 255, 255, 255);
            menuBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 255, 255, 255);
            menuBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 255, 255, 255);
            silverBtn.FlatStyle = FlatStyle.Flat;
            silverBtn.FlatAppearance.BorderSize = 0;
            silverBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateGray;
            silverBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkSlateGray;
        }

        private void menuBtn_Click(object sender, EventArgs e)
        {
            menuBtn.SendToBack();
            silverBtn.BringToFront();
            
            pictureBox1.Visible = true;
            
            BookingBtn1.Visible = true;
            btnClient1.Visible = true;
            btnInvoice1.Visible = true;
            btnStaff1.Visible = true;
            Brp1.Visible = true;
            

        }

        private void silverBtn_Click(object sender, EventArgs e)
        {
            silverBtn.SendToBack();
            menuBtn.BringToFront();
            
            pictureBox1.Visible = false;
            BookingBtn1.Visible = false;
            btnClient1.Visible = false;
            btnInvoice1.Visible = false;
            btnStaff1.Visible = false;
            Brp1.Visible = false;


        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void BookingBtn1_Click(object sender, EventArgs e)
        {
            if(BookingBtn2.Visible == true)
            {
                BookingBtn2.Visible = false;
                BookingBtn3.Visible = false;
                BookingBtn4.Visible = false;
            }
            else if (BookingBtn2.Visible == false)
            {
                BookingBtn2.Visible = true;
                BookingBtn3.Visible = true;
                BookingBtn4.Visible = true;
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void btnClient1_Click(object sender, EventArgs e)
        {
            if (btnClient2.Visible == true)
            {
                btnClient2.Visible = false;
                btnClient3.Visible = false;
                btnClient4.Visible = false;
            }
            else if (btnClient2.Visible == false)
            {
                btnClient2.Visible = true;
                btnClient3.Visible = true;
                btnClient4.Visible = true;
            }
        }

        private void btnStaff1_Click(object sender, EventArgs e)
        {
            if (btnStaff2.Visible == true)
            {
                btnStaff2.Visible = false;
                btnStaff3.Visible = false;
                btnStaff4.Visible = false;
            }
            else if (btnClient2.Visible == false)
            {
                btnStaff2.Visible = true;
                btnStaff3.Visible = true;
                btnStaff4.Visible = true;
            }
        }

        private void btnInvoice1_Click(object sender, EventArgs e)
        {
            if (btnInvoice2.Visible == true)
            {
                btnInvoice2.Visible = false;
                btnInvoice3.Visible = false;
                btnInvoice4.Visible = false;
                btnInvoice5.Visible = false;
            }
            else if (btnClient2.Visible == false)
            {
                btnInvoice2.Visible = true;
                btnInvoice3.Visible = true;
                btnInvoice4.Visible = true;
                btnInvoice5.Visible = true;
                
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (Brp2.Visible == true)
            {
                Brp2.Visible = false;
                Brp3.Visible = false;
                Brp4.Visible = false;
                Brp5.Visible = false;

            }
            else if (Brp2.Visible == false)
            {
                Brp2.Visible = true;
                Brp3.Visible = true;
                Brp4.Visible = true;
                Brp5.Visible = true;

            }
        }

        private void Brp2_Click(object sender, EventArgs e)
        {
            Form1 servicerpt = new Form1();
            servicerpt.Show();
            
        }

        private void Brp4_Click(object sender, EventArgs e)
        {
            ClientInvoice clientrpt = new ClientInvoice();
            clientrpt.Show();
        }
    }
}
