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
    
    public partial class ClientSearch : Form
    {
        Connection cs = new Connection();
        string clientid;
        int numberchosen = 0;
        bool datechosen = false;
        bool datetimechecked = false;
        public ClientSearch()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ClientSearch_Load(object sender, EventArgs e)
        {
            cmbActive.DropDownStyle = ComboBoxStyle.DropDownList;

            Connection SQLConnectionString = new Connection();
            string SQLconnection = SQLConnectionString.MyConnections;
            SqlDataAdapter daCustomers;
            DataSet dsSampleDatabase = new DataSet();
            string sqlClients;
            SqlCommand cmdCustomerNames;
            DataRow drCustomer;

            
            

            

            using (SqlConnection connection1 = new SqlConnection(SQLconnection))
            {
                connection1.Open();
                string sql = "select * From CLIENT order by CLIENTID";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(sql, connection1);
                DataTable table = new DataTable();
                dataAdapter.Fill(table);
                DGRclient.DataSource = table;
                connection1.Close();
            }
        }

        private void lsvClient_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE ClientSN LIKE '%" + txtSN.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Connection cs = new Connection();
                string select = "SELECT * FROM CLIENT WHERE ClientID = '" + txtClient.Text + "'";

                using (var connection = new SqlConnection(cs.MyConnections))
                using (var command = new SqlCommand(select, connection))

                using (var adapter = new SqlDataAdapter(command))
                {
                    connection.Open();
                    var myTable = new DataTable();
                    adapter.Fill(myTable);
                    DGRclient.DataSource = myTable;
                }
            }
            catch
            {
                MessageBox.Show("Please enter an approperiate ClientID");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE ClientFN LIKE '%" + txtFN.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE CompanyID = '" + txtCompanyID.Text + "'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE Tell LIKE '%" + txtTell.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE Email LIKE '%" + txtEmail.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE Add1 LIKE '%" + txtAdd1.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE PostCode LIKE '%" + txtPostcode.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE County LIKE '%" + txtCounty.Text + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        

        private void button8_Click(object sender, EventArgs e)
        {
            string active = "";
            if (cmbActive.Text == "Active")
            {
                active = "1";
            }
            else if (cmbActive.Text == "Unactive")
            {
                active = "0";
            }
            else if(cmbActive.Text == "Undefined")
            {
                active = "";
            }
            
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT WHERE Active LIKE '%" + active + "%'";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }
        }

        

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(cbClientID.Checked == true)
            {
                numberchosen++;
                poo.Visible = true;
                txtClient.Visible = true;
                button2.Visible= true;
                
            }

            if (cbClientID.Checked == false)
            {
                numberchosen--;
                poo.Visible = false;
                txtClient.Visible = false;
                txtClient.Text = "";
                button2.Visible = false;

            }
        }

        private void checkBox1_CheckStateChanged(object sender, EventArgs e)
        {
            
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                numberchosen++;
                label2.Visible = true;
                txtSN.Visible = true;
                button1.Visible = true;
            }

            if (checkBox2.Checked == false)
            {
                numberchosen--;
                label2.Visible = false;
                txtSN.Visible = false;
                txtSN.Text = "";
                button1.Visible = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked == true)
            {
                numberchosen++;
                label3.Visible = true;
                txtFN.Visible = true;
                button3.Visible = true;
            }

            if (checkBox4.Checked == false)
            {
                numberchosen--;
                label3.Visible = false;
                txtFN.Visible = false;
                txtFN.Text = "";
                button3.Visible = false;
            }
        }

        private void CompanyID_CheckedChanged(object sender, EventArgs e)
        {
            if (CompanyID.Checked == true)
            {
                numberchosen++;
                label4.Visible = true;
                txtCompanyID.Visible = true;
                button4.Visible = true;
            }

            if (CompanyID.Checked == false)
            {
                numberchosen--;
                label4.Visible = false;
                txtCompanyID.Visible = false;
                txtCompanyID.Text = "";
                button4.Visible = false;
            }
        }

        private void cbTell_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTell.Checked == true)
            {
                numberchosen++;
                label5.Visible = true;
                txtTell.Visible = true;
                button5.Visible = true;
            }

            if (cbTell.Checked == false)
            {
                numberchosen--;
                label5.Visible = false;
                txtTell.Visible = false;
                txtTell.Text = "";
                button5.Visible = false;
            }
        }

        private void cbEmail_CheckedChanged(object sender, EventArgs e)
        {
            if (cbEmail.Checked == true)
            {
                numberchosen++;
                label6.Visible = true;
                txtEmail.Visible = true;
                button6.Visible = true;
            }

            if (cbEmail.Checked == false)
            {
                numberchosen--;
                label6.Visible = false;
                txtEmail.Visible = false;
                txtEmail.Text = "";
                button6.Visible = false;
            }
        }

        private void cbAdd1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAdd1.Checked == true)
            {
                numberchosen++;
                label9.Visible = true;
                txtAdd1.Visible = true;
                button9.Visible = true;
            }

            if (cbAdd1.Checked == false)
            {
                numberchosen--;
                label9.Visible = false;
                txtAdd1.Visible = false;
                txtAdd1.Text = "";
                button9.Visible = false;
            }
        }

        private void cbPostcode_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPostcode.Checked == true)
            {
                numberchosen++;
                label10.Visible = true;
                txtPostcode.Visible = true;
                button10.Visible = true;
            }

            if (cbPostcode.Checked == false)
            {
                numberchosen--;
                label10.Visible = false;
                txtPostcode.Visible = false;
                txtPostcode.Text = "";
                button10.Visible = false;
            }
        }

        private void cbCounty_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCounty.Checked == true)
            {
                numberchosen++;
                label7.Visible = true;
                txtCounty.Visible = true;
                button7.Visible = true;
            }

            if (cbCounty.Checked == false)
            {
                numberchosen--;
                label7.Visible = false;
                txtCounty.Visible = false;
                txtCounty.Text = "";
                button7.Visible = false;
            }
        }

        private void cbActive_CheckedChanged(object sender, EventArgs e)
        {
            if (cbActive.Checked == true)
            {
                numberchosen++;
                label8.Visible = true;
                cmbActive.Visible = true;
                button8.Visible = true;
            }

            if (cbActive.Checked == false)
            {
                numberchosen--;
                label8.Visible = false;
                cmbActive.Visible = false;
                cmbActive.Text = "";
                button8.Visible = false;
            }
        }

        

        private void button12_Click(object sender, EventArgs e)
        {
            if(numberchosen == 0)
            {
                MessageBox.Show("Please select feilds you want to search", "Alert",
                MessageBoxButtons.OK,
                                 MessageBoxIcon.Error);

            }

            else if(numberchosen >= 1)
            {
                string select = "";
                Connection cs = new Connection();
                MessageBox.Show(txtFN.Text + txtClient.Text);
                string active = "";

                if (cmbActive.Text == "Active")
                {
                    active = "1";
                }
                else if (cmbActive.Text == "Unactive")
                {
                    active = "0";
                }
                else if (cmbActive.Text == "Undefined")
                {
                    active = "";
                }

                select = "SELECT * FROM CLIENT WHERE clientid LIKE '%" + txtClient.Text + @"%' and clientfn LIKE '%" + txtFN.Text + @"%' and clientsn LIKE '%" + txtSN.Text + @"%' and companyid LIKE '%" + txtCompanyID.Text + @"%' and tell LIKE '%" + txtTell.Text + @"%' and email LIKE '%" + txtEmail.Text + @"%' and county like '%" +txtCounty.Text+ @"%' and active like '%" + active + @"%' and add1 like '%" + txtAdd1.Text + @"%'" ;
                // select = "SELECT * FROM CLIENT WHERE clientid LIKE '%" + txtClient.Text + @"%' and clientfn LIKE '%" + txtFN.Text + @"%' and clientsn LIKE '%" + txtSN.Text + @"%' and companyid LIKE '%" + txtCompanyID.Text + @"%'and tell LIKE '%" + txtTell.Text + @"%' and email LIKE '%" + txtEmail.Text + @"%' and add1 LIKE '%" + txtAdd1.Text + @"%' and postcode LIKE '%" + txtPostcode.Text + @"%' and county LIKE '%" + txtCounty + @"%'";





                using (var connection = new SqlConnection(cs.MyConnections))
                using (var command = new SqlCommand(select, connection))

                using (var adapter = new SqlDataAdapter(command))
                {
                    connection.Open();
                    var myTable = new DataTable();
                    adapter.Fill(myTable);
                    DGRclient.DataSource = myTable;
                    connection.Close();
                }
                
                
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu Menu = new Menu();
            Menu.Show();
        }

        public void deleteRow(string table, string columnName, string IDNumber)
        {
            Connection cs = new Connection();
            try
            {
                using (SqlConnection con = new SqlConnection(cs.MyConnections))
                {
                    con.Open();
                    using (SqlCommand command = new SqlCommand("DELETE FROM " + table + " WHERE " + columnName + " = '" + IDNumber + "'", con))
                    {
                        command.ExecuteNonQuery();
                    }
                    con.Close();
                }
            }
            catch (SystemException ex)
            {
                MessageBox.Show(string.Format("An error occurred: {0}", ex.Message));
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {

            DialogResult answer = MessageBox.Show("Are you sure you want to delete Client ID " + clientid, "delete Client", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Hand);
            try
            {
                if (answer == System.Windows.Forms.DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        con.Open();
                        using (SqlCommand command = new SqlCommand("Update client set  active = '" + "0"  + "'   where clientid = " + clientid, con))
                        {

                            command.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }

                else
                    MessageBox.Show("Client not deleted");
            }
            catch
            {
                    MessageBox.Show("Client not deleted please select client from data grid");
            }
            search1();

        }

        private void DGRclient_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            clientid = DGRclient.Rows[e.RowIndex].Cells[2].Value.ToString();
        }

        private void search1()
        {
            Connection cs = new Connection();
            string select = "SELECT * FROM CLIENT ";

            using (var connection = new SqlConnection(cs.MyConnections))
            using (var command = new SqlCommand(select, connection))

            using (var adapter = new SqlDataAdapter(command))
            {
                connection.Open();
                var myTable = new DataTable();
                adapter.Fill(myTable);
                DGRclient.DataSource = myTable;
            }




        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu Menu = new Menu();
            Menu.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            this.Hide();
            Help HelpPage = new Help();
            HelpPage.Show();
        }
    }
}
