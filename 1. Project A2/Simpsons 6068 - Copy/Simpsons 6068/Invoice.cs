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
    public partial class Invoice : Form
    {
        public bool AddToTable = true;
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        int bookingID = 0;
        int officeID = 0;
        int price = 0;



        public Invoice()
        {
            InitializeComponent();
        }

        private void Invoice_Load(object sender, EventArgs e)
        {

            int c = 1;
            string todaysdate = DateTime.Now.ToString("dd-MM-yyyy");
            DateTime bookingdate;

            SqlDataAdapter daEmployee;
            DataSet dsSampleDatabase = new DataSet();
            SqlCommandBuilder cmdBEmployee;
            string cnstr, sqlEmployee;
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from   Booking";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Booking");
            daEmployee.Fill(dsSampleDatabase, "Booking");



            int noRowsB = dsSampleDatabase.Tables["Booking"].Rows.Count;

            for (int i = 1; i <= noRowsB; i++)
            {
                price = 0;

                bool validDate = false;
                int Duration = 0;

                Connection cs = new Connection();
                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    SqlCommand command4 = new SqlCommand("select duration from booking where bookingID = " + i, con);
                    con.Open();
                    Duration = Convert.ToInt32(command4.ExecuteScalar());
                }

                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    SqlCommand command4 = new SqlCommand("select DateofBooking from booking where bookingID = " + i, con);
                    con.Open();
                    bookingdate = Convert.ToDateTime(command4.ExecuteScalar());
                }

                for (int b = 1; b <= Duration; b++)
                {
                    string testdate = bookingdate.AddDays(28 * b).ToString("dd-MM-yyyy");
                    if (testdate == todaysdate)
                    {
                        validDate = true;
                    }
                }

                validDate = true;

                //find price 
                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    SqlCommand command4 = new SqlCommand(@"SELECT O.costpermonth
FROM booking B
INNER JOIN  offices O
ON B.officeID = O.officeID
group by O.costpermonth,B.bookingID
having B.bookingID = " + i + " order by O.costpermonth,B.bookingID", con);
                    con.Open();
                    price = Convert.ToInt32(command4.ExecuteScalar());
                }

                sqlEmployee = @"select * from   Serve";
                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);
                daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Serve");
                daEmployee.Fill(dsSampleDatabase, "Serve");



                int noRowsS = dsSampleDatabase.Tables["Serve"].Rows.Count;

                for (int s = 1; s <= noRowsS; s++)
                {
                    int serviceCost = 0;
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        SqlCommand command4 = new SqlCommand(@"SELECT serve.servicecost
FROM booking
INNER JOIN offices
ON booking.officeID = offices.officeID
INNER JOIN serviceBK
ON serviceBK.BookingID = Booking.BookingID
INNER JOIN serve
ON serve.ServiceID = ServiceBK.ServiceID
group by booking.bookingID, serve.servicecost, serviceBk.serviceID
having booking.bookingID = " + i + @" and serviceBk.serviceID = " + s + @"
order by booking.bookingID, serve.servicecost, serviceBk.serviceID", con);
                        con.Open();

                        try
                        {
                            serviceCost = Convert.ToInt32(command4.ExecuteScalar());
                            price = price + serviceCost;
                        }
                        catch (Exception)
                        {

                            
                        }
                        

                        
                    }
                }


                if (validDate == true)
                {
                    cnstr = connectionStr.MyConnections;
                    Connection SQLConnectionString = new Connection();
                    string SQLconnection = SQLConnectionString.MyConnections;
                    SqlDataAdapter daCustomers;
                    DataSet ds = new DataSet();

                    string sqlClients;
                    SqlCommand cmdCustomerNames;
                    DataRow drCustomer;
                    DataTable dt2 = ds.Tables["Booking"];
                    using (var connection = new SqlConnection(cs.MyConnections))
                    {

                        connection.Open();
                        SqlCommand cmd = new SqlCommand("select * from Booking where BookingID =" + i, connection);
                        daCustomers = new SqlDataAdapter(cmd);
                        ds = new DataSet();

                        daCustomers.Fill(ds, "Booking");
                        connection.Close();
                        dt2 = ds.Tables["Booking"];



                        LSVinvoice.Items.Add(dt2.Rows[0].ItemArray[0].ToString());


                        LSVinvoice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[1].ToString());
                        LSVinvoice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[2].ToString());
                        LSVinvoice.Items[c - 1].SubItems.Add(dt2.Rows[0].ItemArray[3].ToString());
                        LSVinvoice.Items[c - 1].SubItems.Add(price.ToString());





                        LSVinvoice.View = View.Details;
                        c++;
                    }

                }

            }



        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.SendToBack();
            button3.BringToFront();

            try
            {
                bookingID = int.Parse(LSVinvoice.SelectedItems[0].Text);
                MessageBox.Show(Convert.ToString(bookingID));
                button1.Enabled = true;
            }
            catch
            {

                MessageBox.Show("please click on the number of the office you would like");
            }




        }

        private void button3_Click(object sender, EventArgs e)
        {
            button3.SendToBack();
            button2.BringToFront();
            button1.Enabled = false;

        }

        private void button11_Click(object sender, EventArgs e)
        {

            Menu menuForm = new Menu();
            menuForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int invoiceID = 0;
            DateTime dateIssued = DateTime.Now;
            DateTime dateDue = dateIssued.AddDays(7);

            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;

            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Invoice";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Invoice");
            daEmployee.Fill(dsSampleDatabase, "Invoice");
            int norows = dsSampleDatabase.Tables["Invoice"].Rows.Count;
            if (norows == 0)
            {
                invoiceID = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["Invoice"].Rows[norows - 1];
                invoiceID = int.Parse(drEmployee["InvoiceID"].ToString()) + 1;
            }

            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"INSERT INTO [Invoice] (InvoiceID,BookingID,DateIssued,  DateDue,Paid, cost) VALUES
                                (" + invoiceID + "," + bookingID + ",'" + dateIssued.ToString("MM-dd-yyyy") + " ',' " + dateDue.ToString("MM-dd-yyyy") + "', 0, " +  price + "); ";

            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);

            SqlConnection conn = new SqlConnection(cnstr);
            SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
            conn.Open();
            cmd.ExecuteNonQuery();


            Invoice NewInvoice = new Invoice();

            NewInvoice.Show();
            this.Hide();

        }
    }
}
