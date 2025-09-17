using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Simpsons_6068
{
    public partial class UpdateBooking : Form
    {

        Connection cs = new Connection();
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        SqlDataAdapter daclient;
        DataSet dsDiveSchool = new DataSet();
        SqlCommandBuilder cmdBClient;
        DataRow drClient;
        string sqlClient;
        string bookingID, ClientID, OfficeID, Duration;
        DateTime Bstartdate, Benddate, DateofBooking, StartDate;
        int Bduration;

        private void btnUnselect_Click(object sender, EventArgs e)
        {
            NoClientSelected.BringToFront();
            btnUnselect.SendToBack();
            btnSelect.BringToFront();
            txtBookingID.Enabled = false;
            txtClientID.Enabled = false;
            dtDateoBookin.Enabled = false;
            txtDuration.Enabled = false;
            txtOfficeID.Enabled = false;
            dtStartdate.Enabled = false;
            CBcleaning.Enabled = false;
            CBbroadband.Enabled = false;
            CBmaintinance.Enabled = false;
            CBfood.Enabled = false;
            CBparking.Enabled = false;
            CBstorage.Enabled = false;

            txtClientID.Text = "";
            txtDuration.Text = "";
            txtOfficeID.Text = "";
            dtDateoBookin.Text = DateTime.Now.ToString();
            dtStartdate.Text = DateTime.Now.ToString();
            CBcleaning.Checked = false;
            CBbroadband.Checked = false;
            CBmaintinance.Checked = false;
            CBfood.Checked = false;
            CBparking.Checked = false;
            CBstorage.Checked = false;


        }

        private void NoClientSelected_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please select the booking you would like to cancel");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu goBack = new Menu();
            goBack.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Help HELP = new Help();
            HELP.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            bool validdate = true;
            bool validDuration = true;
            DataTable dt = new DataTable();
            using (SqlConnection yourConnection = new SqlConnection(cs.MyConnections))
            {
                using (SqlCommand cmd = new SqlCommand("select * from booking where officeid = " + txtOfficeID.Text + " and bookingID !="+ txtBookingID.Text, yourConnection))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                
            }
            
            DateTime startdate = dtStartdate.Value;
            DateTime endDate = startdate.AddMonths(Convert.ToInt32(txtDuration.Text));

            foreach (DataRow dr in dt.Rows)
            {
               
                Bstartdate = Convert.ToDateTime(dr["DateOfBooking"].ToString());
                Bduration = Convert.ToInt32(dr["Duration"].ToString());
                Benddate = Bstartdate.AddMonths(Bduration);

                //check if end date is in between   booking start and end
                if (Bstartdate <= endDate & endDate <= Benddate)
                {
                    validdate = false;
                }

                //check if start date is in between bookifn start and end
                if (Bstartdate <= startdate & startdate <= Benddate)
                {
                    validdate = false;
                }

                if (startdate < Bstartdate && endDate > Benddate)
                {
                    validdate = false;
                }

                

            }
            int maxOfficeDuration = 0;
            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("select MaxDuration from offices where OfficeID = " + txtOfficeID.Text, con))
                {


                    maxOfficeDuration = Convert.ToInt32(command.ExecuteScalar());
                }
                con.Close();
            }

            if (maxOfficeDuration < Convert.ToInt32(Duration))
            {
                validDuration = false;
            }
            

            if(validDuration == true && validDuration == true)
            {
                
                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("Update Booking set  BookingID = '" + txtBookingID.Text + "'  , clientID = '" + txtClientID.Text +
                     "' , DateOfBooking = '" + DateofBooking.ToString("MM-dd -yyyy") + "'  , officeID = '" + txtOfficeID.Text + "' , StartDate = '" + dtStartdate.Value.ToString("MM-dd-yyyy") + "'  , duration = '" +
                     txtDuration.Text + "'   where BookingID = " + txtBookingID.Text, con))
                    {

                        command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand("DELETE FROM serviceBK WHERE bookingID = " + bookingID +  " and serviceID != 1 and serviceID !=2", con))
                    {

                        command.ExecuteNonQuery();
                    }

                    con.Close();
                    Connection connectionStr = new Connection();
                    cnstr = connectionStr.MyConnections;
                    daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                    cmdBEmployee = new SqlCommandBuilder(daEmployee);
                    SqlConnection conn2 = new SqlConnection(cnstr);
                    
                    conn2.Open();
                    
                    if (CBfood.Checked == true)
                    {
                        cnstr = connectionStr.MyConnections;
                        sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 3 ','" + txtBookingID.Text + "');";

                        daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                        cmdBEmployee = new SqlCommandBuilder(daEmployee);


                        SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                        cmd3.ExecuteNonQuery();
                    }

                    if (CBbroadband.Checked == true)
                    {
                        cnstr = connectionStr.MyConnections;
                        sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 4 ','" + txtBookingID.Text + "');";

                        daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                        cmdBEmployee = new SqlCommandBuilder(daEmployee);


                        SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                        cmd3.ExecuteNonQuery();
                    }

                    if (CBparking.Checked == true)
                    {
                        cnstr = connectionStr.MyConnections;
                        sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 5 ','" + txtBookingID.Text + "');";

                        daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                        cmdBEmployee = new SqlCommandBuilder(daEmployee);


                        SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                        cmd3.ExecuteNonQuery();
                    }

                    if (CBstorage.Checked == true)
                    {

                        sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 6 ','" + txtBookingID.Text + "');";

                        daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                        cmdBEmployee = new SqlCommandBuilder(daEmployee);


                        SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                        cmd3.ExecuteNonQuery();
                    }
                }
            }

            //DELETE FROM serviceBK WHERE bookingID = 2 and serviceID != 1 and serviceID !=2

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if(bookingID != null)
            {
                
                NoClientSelected.SendToBack();
                btnSelect.SendToBack();
                btnUnselect.BringToFront();
                button2.BringToFront();
                //if there is no record service checker = 0
                int ServiceChecker = 0;

                CBcleaning.Enabled = false;
                CBbroadband.Enabled = false;
                CBmaintinance.Enabled = false;
                CBfood.Enabled = false;
                CBparking.Enabled = false;
                CBstorage.Enabled = false;

                txtOfficeID.Enabled = true;
                dtStartdate.Enabled = true;

                txtBookingID.Text = bookingID;
                txtClientID.Text = ClientID;
                dtDateoBookin.Text = DateofBooking.ToString();
                txtDuration.Text = Duration;
                txtOfficeID.Text = OfficeID;
                dtStartdate.Text = StartDate.ToString();
                CBcleaning.Checked = true;
                CBmaintinance.Checked = true;

                CBcleaning.Enabled = true;
                CBbroadband.Enabled = true;
                CBmaintinance.Enabled = true;
                CBfood.Enabled = true;
                CBparking.Enabled = true;
                CBstorage.Enabled = true;

                Connection cs = new Connection();


                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        SqlCommand command4 = new SqlCommand(@"select s.ServiceID from serve S
                inner join ServiceBK SB
                on SB.ServiceID = S.ServiceID
                inner join Booking B
                on B.BookingID = SB.BookingID
                where B.bookingID = " + bookingID + " and SB.ServiceID =" + 3, con);
                        con.Open();
                        ServiceChecker = Convert.ToInt32(command4.ExecuteScalar());
                    }
                    if (ServiceChecker != 0)
                    {
                        CBfood.Checked = true;
                    }
                    
                }
                catch
                {


                }

                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        SqlCommand command4 = new SqlCommand(@"select s.ServiceID from serve S
                inner join ServiceBK SB
                on SB.ServiceID = S.ServiceID
                inner join Booking B
                on B.BookingID = SB.BookingID
                where B.bookingID = " + bookingID + " and SB.ServiceID =" + 4, con);
                        con.Open();
                        ServiceChecker = Convert.ToInt32(command4.ExecuteScalar());
                    }
                    if (ServiceChecker != 0)
                    {
                        CBbroadband.Checked = true;
                    }
                }
                catch
                {


                }

                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        SqlCommand command4 = new SqlCommand(@"select s.ServiceID from serve S
                inner join ServiceBK SB
                on SB.ServiceID = S.ServiceID
                inner join Booking B
                on B.BookingID = SB.BookingID
                where B.bookingID = " + bookingID + " and SB.ServiceID =" + 5, con);
                        con.Open();
                        ServiceChecker = Convert.ToInt32(command4.ExecuteScalar());
                    }
                    if (ServiceChecker != 0)
                    {
                        CBparking.Checked = true;
                    }
                }
                catch
                {


                }

                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        SqlCommand command4 = new SqlCommand(@"select s.ServiceID from serve S
                inner join ServiceBK SB
                on SB.ServiceID = S.ServiceID
                inner join Booking B
                on B.BookingID = SB.BookingID
                where B.bookingID = " + bookingID + " and SB.ServiceID =" + 6, con);
                        con.Open();
                        ServiceChecker = Convert.ToInt32(command4.ExecuteScalar());
                    }
                    if (ServiceChecker != 0)
                    {
                        CBstorage.Checked = true;
                    }
                }
                catch
                {


                }
            }
            else
            {
                MessageBox.Show("please search for and select client from the data above");
            }
            
        }

        public UpdateBooking()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string clientSecondname = "";

            try
            {
                clientSecondname = txtSearchClient.ToString();
            }
            catch 
            {

                
            }
            string select = @"select b.bookingID, c.ClientID, c.ClientFN, c.ClientSn, o.officeID, b.duration, b.startdate
                        from booking b 
                        inner join client c 
                        on c.clientID = b.clientID
                        inner join offices o
                        on o.officeID = b.officeID

                        where c.clientSN like '%" + txtSearchClient.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                dataGridView1.DataSource = myTable;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string select = @"select b.bookingID, c.ClientID, c.ClientFN, c.ClientSn, o.officeID, b.duration, b.startdate
                        from booking b 
                        inner join client c 
                        on c.clientID = b.clientID
                        inner join offices o
                        on o.officeID = b.officeID

                        where b.bookingID like '%" + txtSearch.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                dataGridView1.DataSource = myTable;
            }
        }

        private void selectClient(object sender, DataGridViewCellMouseEventArgs e)
        {
            

            bookingID = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            ClientID = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            OfficeID = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            Duration = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            StartDate = Convert.ToDateTime( dataGridView1.Rows[e.RowIndex].Cells[6].Value);

            


            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("select DateOfBooking from booking where bookingID = " + bookingID, con))
                {


                    DateofBooking = Convert.ToDateTime(command.ExecuteScalar());
                }
                con.Close();

                
            }
            }
    }
}
