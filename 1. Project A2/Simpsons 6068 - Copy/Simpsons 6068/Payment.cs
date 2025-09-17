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
    public partial class Payment : Form
    {
        Connection cs = new Connection();
        public bool AddToTable = true;
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        int bookingID = 0;
        int officeID = 0;
        int price = 0;
        string invoiceID ;
        int paymentID;
        public Payment()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            sqlEmployee = @"select * from Staff";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Staff");
            daEmployee.Fill(dsSampleDatabase, "Staff");
            int norowsS = dsSampleDatabase.Tables["Staff"].Rows.Count;

           
            
            //change this
            int staffid = 1;
            staffid =  rnd.Next(1, norowsS);

            Connection connectionStr = new Connection();
            
            
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from payment";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "payment");
            daEmployee.Fill(dsSampleDatabase, "payment");
            int norows = dsSampleDatabase.Tables["payment"].Rows.Count;
            if (norows == 0)
            {
                paymentID = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["payment"].Rows[norows - 1];
                paymentID = int.Parse(drEmployee["paymentID"].ToString()) + 1; ;
            }

            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"INSERT INTO [Payment] (PaymentID,InvoiceID,StaffID,  AmmountPaid,totalcost) VALUES
                                (" + paymentID + "," + invoiceID + ",'" + staffid + " ',' " + price + "', " + price + "); ";

            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);

            SqlConnection conn = new SqlConnection(cnstr);
            SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
            conn.Open();
            cmd.ExecuteNonQuery();


            Invoice NewInvoice = new Invoice();

            NewInvoice.Show();
            this.Hide();

            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("Update Invoice set  active = '" + "0" + "'   where Invoice = " + invoiceID, con))
                {

                    command.ExecuteNonQuery();
                }
                con.Close();
            }

        }

        private void button3_Click(object sender, EventArgs e)// 
        {

        }

        private void button2_Click(object sender, EventArgs e)// Select the Invoice you want to pay
        {

        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                invoiceID = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                price = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString());
            }
            catch 
            {
                MessageBox.Show("Please select valid invoice to pay");
              
            }
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Menu menuForm = new Menu();
            menuForm.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Help HelpForm = new Help();
            HelpForm.Show();
            this.Hide();
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            string select = "SELECT * FROM INvoice where invoice.paid = 0 or invoice.paid = 2 ";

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

    }
}
