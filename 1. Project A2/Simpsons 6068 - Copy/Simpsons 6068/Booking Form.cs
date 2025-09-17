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
    public partial class Booking : Form
    {
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        string OfficeNo = "";
        public bool AddToTable = true;
        DateTime endDate;
        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {

            CBcleaning.Enabled = false;
            CBmaintinance.Enabled = false;








        }




        private void Search_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            lsvOffice.Items.Clear();
            int c = 1;
            // c is used to iterate though all the available bookings
            bool valid = true;

            // i wil impliment a program which uses the start and end dates of the booking and cross references this with the booking table to find out if any dates overlap
            SqlDataAdapter daEmployee;
            DataSet dsSampleDatabase = new DataSet();
            SqlCommandBuilder cmdBEmployee;
            string cnstr, sqlEmployee;
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from   Offices";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Offices");
            daEmployee.Fill(dsSampleDatabase, "Offices");
            DateTime Bstartdate, Benddate;
            int Bduration = 0;
            bool overlapingdate = false;

            int noRowsO = dsSampleDatabase.Tables["Offices"].Rows.Count;

            
            for (int i = 1; i < noRowsO; i++)
            {
                
                int noMonths = int.Parse(txtDuration.Text);
                int MaxDuration = 0;
                valid = true;
                int NoRowsB = 0;
                Connection cs = new Connection();
                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    SqlCommand command4 = new SqlCommand("select count(*) from booking where officeID = " + i, con);
                    con.Open();
                    NoRowsB = Convert.ToInt32(command4.ExecuteScalar());
                }

                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    SqlCommand command4 = new SqlCommand("select MaxDuration from Offices where officeID = " + i, con);
                    con.Open();
                    MaxDuration = Convert.ToInt32(command4.ExecuteScalar());
                }

                if (MaxDuration < noMonths)
                {
                    valid = false;
                }










                DateTime StartDate = MonthSelect.Value;
               

                endDate = MonthSelect.Value.AddMonths(Convert.ToInt32(txtDuration.Text));

                DataTable dt = new DataTable();
                using (SqlConnection yourConnection = new SqlConnection(cs.MyConnections))
                {
                    using (SqlCommand cmd = new SqlCommand("select * from booking where officeid =" + i, yourConnection))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }


                
                    foreach (DataRow dr in dt.Rows)
                    {
                        Bstartdate = Convert.ToDateTime(dr["DateOfBooking"].ToString());
                        Bduration = Convert.ToInt32(dr["Duration"].ToString());
                        Benddate = Bstartdate.AddMonths(Bduration);

                    //check if end date is in between   booking start and end
                    if (Bstartdate <= endDate & endDate <= Benddate)
                    {
                        valid = false;
                    }

                    //check if start date is in between bookifn start and end
                    if (Bstartdate <= StartDate & StartDate <= Benddate)
                    {
                        valid = false;
                    }

                    if (StartDate < Bstartdate && endDate > Benddate)
                    {
                        valid = false;
                    }



                }



                // Iterate through the result set and add each id & name to the combobox
                
                
                if (valid == true)
                {
                    
                    
                   

                    cnstr = connectionStr.MyConnections;
                    Connection SQLConnectionString = new Connection();
                    string SQLconnection = SQLConnectionString.MyConnections;
                    SqlDataAdapter daCustomers;
                    DataSet ds = new DataSet();

                    string sqlClients;
                    SqlCommand cmdCustomerNames;
                    DataRow drCustomer;
                    DataTable dt2 = ds.Tables["Offices"];
                    using (var connection = new SqlConnection(cs.MyConnections))
                    {

                        connection.Open();
                        SqlCommand cmd = new SqlCommand("select * from Offices where officeID =" + i , connection);
                        daCustomers = new SqlDataAdapter(cmd);
                        ds = new DataSet();
                        //  daClients.FillSchema(ds, SchemaType.Source, "CLIENT");
                        //allows Find action on selection
                        daCustomers.Fill(ds, "Offices");
                        connection.Close();
                        dt2 = ds.Tables["Offices"];



                        lsvOffice.Items.Add(dt2.Rows[0].ItemArray[0].ToString());
                        
                        lsvOffice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[1].ToString());
                        lsvOffice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[2].ToString());
                        lsvOffice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[3].ToString());

                        lsvOffice.View = View.Details;
                        c++;
                    }
                }




            }
            

        }

        private void select_Click(object sender, EventArgs e)
        {
            
            try
            {
                OfficeNo = lsvOffice.SelectedItems[0].Text.ToString();
            }
            catch 
            {

                MessageBox.Show("please click on the number of the office you would like");
            }

            button1.Enabled = true;
            MessageBox.Show(OfficeNo);
           
            
            
            
            select.SendToBack();
            unselect.BringToFront();
        }

        private void unselect_Click(object sender, EventArgs e)
        {
            select.BringToFront();
            unselect.SendToBack();
            OfficeNo = null;
            button1.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Connection connectionStr = new Connection();
            DataSet dsSampleDatabase = new DataSet();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Company";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Company");
            daEmployee.Fill(dsSampleDatabase, "Company");
            int noRows = dsSampleDatabase.Tables["Company"].Rows.Count;
            string noRowsS = Convert.ToString(noRows);
            MessageBox.Show(noRowsS);
            
        }

        private void lsvOffice_ItemChecked(object sender, ItemCheckedEventArgs e)
        {

        }

        private void lsvOffice_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            
        }

        private void lsvOffice_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //back to menu button
            this.Hide();
            Menu EnterC = new Menu();
            EnterC.Show();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            this.Hide();
            Help Helppage = new Help();
            Helppage.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string clientfirstname = "";

            Bookings c1 = new Bookings();
            AddToTable = true;

            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Booking";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Booking");
            daEmployee.Fill(dsSampleDatabase, "Booking");
            int norows = dsSampleDatabase.Tables["Booking"].Rows.Count;
            if (norows == 0)
            {
                c1.BookingID = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["Booking"].Rows[norows - 1];
                c1.BookingID = int.Parse(drEmployee["BookingID"].ToString()) + 1;
            }
            MessageBox.Show(Convert.ToString(c1.BookingID));

            try
            {
                c1.OfficeID = int.Parse(OfficeNo);
            }
            catch 
            {

                AddToTable = false;
            }
            c1.OfficeID = int.Parse(OfficeNo);
            c1.DateOfBooking = DateTime.Now;
            

            try
            {


                try
                {

                    c1.Duration = txtDuration.Text;
                    epDuration.Dispose();

                    epDuration.Icon = Properties.Resources.Correct;
                    epDuration.SetError(txtDuration, "Correct");


                }
                catch (Exception1 exc)
                {
                    epDuration.Dispose();
                    epDuration.Icon = Properties.Resources.Wrong;
                    epDuration.SetError(txtDuration, exc.ErrorMessageM);
                    AddToTable = false;


                }
            }
            catch
            {
                epDuration.Dispose();
                epDuration.Icon = Properties.Resources.Wrong;
                epDuration.SetError(txtDuration, "do not leave this feild blank");
            }

            try
            {


                try
                {

                    c1.ClientID = txtClientID.Text;
                    epClientID.Dispose();

                    epClientID.Icon = Properties.Resources.Correct;
                    epClientID.SetError(txtClientID, "Correct");


                }
                catch (Exception1 exc)
                {
                    epClientID.Dispose();
                    epClientID.Icon = Properties.Resources.Wrong;
                    epClientID.SetError(txtClientID, exc.ErrorMessageM);
                    AddToTable = false;


                }
            }
            catch
            {
                epClientID.Dispose();
                epClientID.Icon = Properties.Resources.Wrong;
                epClientID.SetError(txtClientID, "do not leave this feild blank");
            }

            try
            {

                c1.StartDate = MonthSelect.Value;
                epStartMonth.Dispose();

                epStartMonth.Icon = Properties.Resources.Correct;
                epStartMonth.SetError(MonthSelect, "Correct");


            }
            catch (Exception1 exc)
            {
                epStartMonth.Dispose();
                epStartMonth.Icon = Properties.Resources.Wrong;
                epStartMonth.SetError(MonthSelect, exc.ErrorMessageM);
                AddToTable = false;


            }
            int totalcost;
            string deposit;
            Connection cs = new Connection();
            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                SqlCommand command5 = new SqlCommand(@"select o.costpermonth from offices o where o.officeID = " + c1.OfficeID, con);
                con.Open();
                totalcost = (Convert.ToInt32(command5.ExecuteScalar())* int.Parse(c1.Duration));
                deposit = (totalcost * 0.2).ToString();
            }

            
            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                SqlCommand command5 = new SqlCommand("select ClientFN from client where Clientid =" + c1.ClientID, con);
                con.Open();
                clientfirstname = Convert.ToString( command5.ExecuteScalar());
            }

            

            DialogResult result =  MessageBox.Show(@"
Client ID: " + c1.ClientID + @"
Client FirstName: " + clientfirstname + @"
Office NO = " + c1.OfficeID + @"
Start date = " + c1.StartDate + @"
End date = " + endDate +@"
total cost =  " + totalcost  , "Confirm Booking" , MessageBoxButtons.YesNo, MessageBoxIcon.Question); ;


            if (AddToTable == true && result == DialogResult.Yes)
            {


                
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO [Booking] (BookingID,ClientID,DateOfBooking,OfficeID,StartDate,Duration) VALUES
                                ('" + c1.BookingID + "','" + c1.ClientID + "', '" + c1.DateOfBooking.ToString("MM-dd-yyyy") + "'," + c1.OfficeID + ",'" + c1.StartDate.ToString("MM-dd-yyyy") + "','" + c1.Duration + "');";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn = new SqlConnection(cnstr);
                SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
                conn.Open();
                cmd.ExecuteNonQuery();


                Booking BookingForm = new Booking();

                BookingForm.Show();
                this.Hide();

                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 1 ','" + c1.BookingID + "'), (' 2 ', '" + c1.BookingID + "');";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn2 = new SqlConnection(cnstr);
                SqlCommand cmd2 = new SqlCommand(sqlEmployee, conn2);
                conn2.Open();
                cmd2.ExecuteNonQuery();

                if (CBfood.Checked == true)
                {
                    cnstr = connectionStr.MyConnections;
                    sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 3 ','" + c1.BookingID + "');";

                    daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                    cmdBEmployee = new SqlCommandBuilder(daEmployee);

                    
                    SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                    cmd3.ExecuteNonQuery();
                }

                if (CBbroadband.Checked == true)
                {
                    cnstr = connectionStr.MyConnections;
                    sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 4 ','" + c1.BookingID + "');";

                    daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                    cmdBEmployee = new SqlCommandBuilder(daEmployee);

                    
                    SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                    cmd3.ExecuteNonQuery();
                }

                if (CBparking.Checked == true)
                {
                    cnstr = connectionStr.MyConnections;
                    sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 5 ','" + c1.BookingID + "');";

                    daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                    cmdBEmployee = new SqlCommandBuilder(daEmployee);

                    
                    SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                    cmd3.ExecuteNonQuery();
                }

                if (CBstorage.Checked == true)
                {
                    
                    sqlEmployee = @"INSERT INTO [ServiceBK] (ServiceID,BookingID) VALUES
                                (' 6 ','" + c1.BookingID + "');";

                    daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                    cmdBEmployee = new SqlCommandBuilder(daEmployee);

                    
                    SqlCommand cmd3 = new SqlCommand(sqlEmployee, conn2);

                    cmd3.ExecuteNonQuery();
                }

                int paymentID = 0;
                int invoiceID = 0;

                //find the next paymentID
                
                sqlEmployee = @"select * from Payment";
                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);
                daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Payment");
                daEmployee.Fill(dsSampleDatabase, "Payment");
                int norowsP = dsSampleDatabase.Tables["Payment"].Rows.Count;
                if (norowsP == 0)
                {
                    paymentID = 1;
                }

                else
                {
                    drEmployee = dsSampleDatabase.Tables["Payment"].Rows[norowsP - 1];
                    paymentID = int.Parse(drEmployee["PaymentID"].ToString()) + 1;
                }
                

                //find the next invoiceID
                
                sqlEmployee = @"select * from Invoice";
                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);
                daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Invoice");
                daEmployee.Fill(dsSampleDatabase, "Invoice");
                int norowsI = dsSampleDatabase.Tables["Invoice"].Rows.Count;
                if (norowsI == 0)
                {
                    invoiceID = 1;
                }
                
                else
                {
                    drEmployee = dsSampleDatabase.Tables["Invoice"].Rows[norowsI - 1];
                    invoiceID = int.Parse(drEmployee["InvoiceID"].ToString()) + 1;
                }

                //assign a random staff member
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"select * from Staff";
                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);
                daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Staff");
                daEmployee.Fill(dsSampleDatabase, "Staff");
                int norowsS = dsSampleDatabase.Tables["Staff"].Rows.Count;

                Random rd = new Random();
                int staffID = rd.Next(1, norowsS);

                
                sqlEmployee = @"INSERT INTO Invoice (InvoiceID ,BookingID ,DateIssued ,datedue ,paid,cost) VALUES
                                ('" + invoiceID + " ','" + c1.BookingID + "',' " + DateTime.Now.ToString("MM-dd-yyyy") + "','" + DateTime.Now.AddDays(7).ToString("MM-dd-yyyy") + "'," + 1 + "," + deposit + ");";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);


                SqlCommand cmd5 = new SqlCommand(sqlEmployee, conn2);

                cmd5.ExecuteNonQuery();

                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO Payment (PaymentID,InvoiceID,StaffID,AmmountPaid,TotalCost) VALUES
                                ('" + paymentID +" ','" + invoiceID + "', " + staffID + ", " + deposit + "," + deposit + ");";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);


                SqlCommand cmd4 = new SqlCommand(sqlEmployee, conn2);

                cmd4.ExecuteNonQuery();

            }

           

        }
    }
}
