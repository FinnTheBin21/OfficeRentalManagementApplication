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
    public partial class VeiwAllPayments : Form
    {
        public VeiwAllPayments()
        {
            InitializeComponent();
        }

        private void VeiwAllPayments_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string select = "SELECT * FROM Payment ";
            Connection cs = new Connection();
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

        private void button4_Click(object sender, EventArgs e)
        {
            Menu menufrm = new Menu();
            menufrm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Help helpFrm = new Help();
            helpFrm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string select = @"select P.PaymentID, C.ClientID, C.ClientFN + ' ' + C.ClientSN as 'Client Full Name', B.BookingID, P.AmmountPaid, P.StaffID
from payment p 
inner join invoice I
on I.InvoiceID = P.InvoiceID
inner join booking B
on B.BookingID = I.BookingID
inner join client C 
on C.clientID = B.ClientID
where C.ClientSN like '%" + txtClientSN.Text + "%'";
            Connection cs = new Connection();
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
