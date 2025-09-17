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
    public partial class UpdateClient : Form
    {
        Connection cs = new Connection();
        SqlDataAdapter daclient;
        DataSet dsDiveSchool = new DataSet();
        SqlCommandBuilder cmdBClient;
        DataRow drClient;
        string sqlClient;
        string clientid, clientFN, clientSN, companyID, email, add1, postcode, county, active, DOR, tell, companyName;
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;


        bool selected;

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            

            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                
                using (SqlCommand command = new SqlCommand("select tell from client where clientid = " + clientid, con))
                {


                    tell = (string)command.ExecuteScalar();
                }
                


                con.Open();
                using (SqlCommand command = new SqlCommand("select email from client where clientid = " + clientid, con))
                {


                    email = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select postcode from client where clientid = " + clientid, con))
                {


                    postcode = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select country from client where clientid = " + clientid, con))
                {


                    postcode = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select dateofregistration from client where clientid = " + clientid, con))
                {


                    companyName = (string)command.ExecuteScalar();
                }
                con.Close();








            }
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            clientid = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            clientFN = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            clientSN = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            companyID = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            active = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

            using (SqlConnection con = new SqlConnection(cs.MyConnections))
            {
                con.Open();
                using (SqlCommand command = new SqlCommand("select Tell from client where clientid = " + clientid, con))
                {


                    tell = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select add1 from client where clientid = " + clientid, con))
                {


                    add1 = (string)command.ExecuteScalar();
                }
                con.Close();


                con.Open();
                using (SqlCommand command = new SqlCommand("select email from client where clientid = " + clientid, con))
                {


                    email = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select postcode from client where clientid = " + clientid, con))
                {


                    postcode = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select county from client where clientid = " + clientid, con))
                {


                    county = (string)command.ExecuteScalar();
                }
                con.Close();

                con.Open();
                using (SqlCommand command = new SqlCommand("select dateofregistration from client where clientid = " + clientid, con))
                {


                    DOR = (string)command.ExecuteScalar();
                }
                con.Close();
                con.Open();
                using (SqlCommand command = new SqlCommand("select CompanyName from company where companyID = " + companyID, con))
                {


                    companyName = (string)command.ExecuteScalar();
                }
                con.Close();







            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu EnterC = new Menu();
            EnterC.Show();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            search1();
        }

        private void dataGriView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void txtCompanyID_TextChanged(object sender, EventArgs e)
        {
            sqlEmployee = @"select companyName from company where companyID = '" + txtCompanyID.Text + "'";

            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);

            SqlConnection conn = new SqlConnection(cnstr);
            SqlCommand cmd = new SqlCommand(sqlEmployee, conn);


            conn.Open();
            String CompanyName = Convert.ToString(cmd.ExecuteScalar());
            cmbCompany.Text = CompanyName;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            


            sqlEmployee = @"select CompanyID from company where CompanyName = '" + cmbCompany.Text + "'";

            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);

            SqlConnection conn = new SqlConnection(cnstr);
            SqlCommand cmd = new SqlCommand(sqlEmployee, conn);


            conn.Open();
            int companyid = Convert.ToInt32(cmd.ExecuteScalar());
            txtCompanyID.Text = companyid.ToString();

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //select button
            cbActive.Checked = false;
            button2.BringToFront();
            button4.BringToFront();
            button1.SendToBack();
            dataGridView1.Enabled = false;
            selected = true;

            
            txtClientSN.Enabled = true;
            txtFirstName.Enabled = true;
            txtCompanyID.Enabled = true;
            txtTell.Enabled = true;
            txtEmail.Enabled = true;
            txtAdd1.Enabled = true;
            txtPostcode.Enabled = true;
            txtCounty.Enabled = true;
            cbActive.Enabled = true;
            dtDOR.Enabled = true;
            cmbCompany.Enabled = true;

            TxtClientID.Text = clientid;
            txtClientSN.Text = clientSN;
            txtFirstName.Text = clientFN;
            txtTell.Text = tell;
            txtCompanyID.Text = companyID;
            txtEmail.Text = email;
            txtAdd1.Text = add1;
            txtPostcode.Text = postcode;
            txtCounty.Text = county;
            cmbCompany.Text = companyName;


            if (active == "1")
            {
                cbActive.Checked = true;
            }
            
            dtDOR.Text = DOR;
            dataGridView1.Enabled = false;
        }

        private void DataGridSelect(object sender, DataGridViewCellMouseEventArgs e)
        {
            

            
            

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //unselect button
            button4.SendToBack();
            button1.BringToFront();

            TxtClientID.Enabled = false;
            txtClientSN.Enabled = false;
            txtFirstName.Enabled = false;
            txtCompanyID.Enabled = false;
            txtEmail.Enabled = false;
            txtAdd1.Enabled = false;
            txtPostcode.Enabled = false;
            txtCounty.Enabled = false;
            cbActive.Enabled = false;
            dtDOR.Enabled = false;
            cmbCompany.Enabled = false;

            cmbCompany.Text = "";
            TxtClientID.Text = "";
            txtClientSN.Text = "";
            txtFirstName.Text = "";
            txtCompanyID.Text = "";
            txtEmail.Text = "";
            txtAdd1.Text = "";
            txtTell.Text = "";
            txtPostcode.Text = "";
            txtCounty.Text = "";
            cbActive.Checked = false;
            dtDOR.Text = "13/01/2022";
            dataGridView1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Uactive = "0";

            if (cbActive.Checked == true)
            {
                Uactive = "1";
            }

            
            string Uclientid = TxtClientID.Text;
            string UclientSN = txtClientSN.Text;
            string UclientFN = txtFirstName.Text;
            string UcompanyID = txtCompanyID.Text;
            string UTell = txtTell.Text;
            string UEmail = txtEmail.Text;
            string UAdd1 = txtAdd1.Text;
            string UPostcode = txtPostcode.Text;
            string UCounty = txtCounty.Text;
            string UActive = cbActive.Text;
            DateTime DOR = dtDOR.Value;
            string UDOR = DOR.ToString("MM/dd/yyyy");

            bool AddToTable = true;
            Client c1 = new Client();

            try
            {

                c1.ClientID = int.Parse(TxtClientID.Text);
                epClientID.Dispose();

                epClientID.Icon = Properties.Resources.Correct;
                epClientID.SetError(TxtClientID, "Correct");


            }
            catch
            {
                epClientID.Dispose();
                epClientID.Icon = Properties.Resources.Wrong;
                epClientID.SetError(TxtClientID, "do not leave this feild blank");
                AddToTable = false;


            }

            try
            {

                c1.CompanyID = int.Parse(txtCompanyID.Text);
                epCompanyID.Dispose();

                epCompanyID.Icon = Properties.Resources.Correct;
                epCompanyID.SetError(txtCompanyID, "Correct");


            }
            catch
            {
                epCompanyID.Dispose();
                epCompanyID.Icon = Properties.Resources.Wrong;
                epCompanyID.SetError(txtCompanyID, "do not leave this feild blank");
                AddToTable = false;


            }

            try
            {

                c1.ClientFN = txtFirstName.Text;
                epFN.Dispose();

                epFN.Icon = Properties.Resources.Correct;
                epFN.SetError(txtFirstName, "Correct");


            }
            catch (Exception1 exc)
            {
                epFN.Dispose();
                epFN.Icon = Properties.Resources.Wrong;
                epFN.SetError(txtFirstName, exc.ErrorMessageM);

                AddToTable = false;

            }

            try
            {

                c1.ClientSN = txtClientSN.Text;
                epSN.Dispose();

                epSN.Icon = Properties.Resources.Correct;
                epSN.SetError(txtClientSN, "Correct");


            }
            catch (Exception1 exc)
            {
                epSN.Dispose();
                epSN.Icon = Properties.Resources.Wrong;
                epSN.SetError(txtClientSN, exc.ErrorMessageM);

                AddToTable = false;

            }

            try
            {

                c1.County = txtCounty.Text;
                epCounty.Dispose();

                epCounty.Icon = Properties.Resources.Correct;
                epCounty.SetError(txtCounty, "Correct");


            }
            catch (Exception1 exc)
            {
                epCounty.Dispose();
                epCounty.Icon = Properties.Resources.Wrong;
                epCounty.SetError(txtCounty, exc.ErrorMessageM);
                AddToTable = false;

            }

            try
            {

                c1.Tell = txtTell.Text;
                epPhoneNo.Dispose();

                epPhoneNo.Icon = Properties.Resources.Correct;
                epPhoneNo.SetError(txtTell, "Correct");


            }
            catch (Exception1 exc)
            {
                epPhoneNo.Dispose();
                epPhoneNo.Icon = Properties.Resources.Wrong;
                epPhoneNo.SetError(txtTell, exc.ErrorMessageM);
                AddToTable = false;

            }

            try
            {

                c1.Add1 = txtAdd1.Text;
                epAdd1.Dispose();

                epAdd1.Icon = Properties.Resources.Correct;
                epAdd1.SetError(txtAdd1, "Correct");


            }
            catch (Exception1 exc)
            {
                epAdd1.Dispose();
                epAdd1.Icon = Properties.Resources.Wrong;
                epAdd1.SetError(txtAdd1, exc.ErrorMessageM);
                AddToTable = false;

            }

            try
            {

                c1.Email = txtEmail.Text;
                epEmail.Dispose();

                epEmail.Icon = Properties.Resources.Correct;
                epEmail.SetError(txtEmail, "Correct");


            }
            catch (Exception1 exc)
            {
                epEmail.Dispose();
                epEmail.Icon = Properties.Resources.Wrong;
                epEmail.SetError(txtEmail, exc.ErrorMessageM);
                AddToTable = false;

            }

            try
            {

                c1.PostCode = txtPostcode.Text;
                epPostcode.Dispose();

                epPostcode.Icon = Properties.Resources.Correct;
                epPostcode.SetError(txtPostcode, "Correct");


            }
            catch (Exception1 exc)
            {
                epPostcode.Dispose();
                epPostcode.Icon = Properties.Resources.Wrong;
                epPostcode.SetError(txtPostcode, exc.ErrorMessageM);
                AddToTable = false;

            }


            epActive.Icon = Properties.Resources.Correct;
                epActive.SetError(cbActive, "Correct");

            try
            {

                c1.DateOfRegistration = dtDOR.Value;
                epDOR.Dispose();

                epDOR.Icon = Properties.Resources.Correct;
                epDOR.SetError(dtDOR, "Correct");


            }
            catch (Exception1 exc)
            {
                epDOR.Dispose();
                epDOR.Icon = Properties.Resources.Wrong;
                epDOR.SetError(dtDOR, exc.ErrorMessageM);
                AddToTable = false;


            }


            if(AddToTable == true) 
            
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        con.Open();
                        using (SqlCommand command = new SqlCommand("Update client set  Clientid = '" + Uclientid + "'  , clientsn = '" + UclientSN +
                         "' , clientfn = '" + UclientFN + "'  , companyid = '" + UcompanyID + "' , Tell = '" + UTell + "'  , Email = '" +
                         UEmail + "' , Add1 = '" + UAdd1 + "' , postcode = '" + UPostcode + "', county = '" + UCounty + "', active = '" + Uactive + "', DateOfRegistration = '" + UDOR + "'   where clientid = " + Uclientid, con))
                        {

                            command.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                catch
                {
                    MessageBox.Show("Please select a client you want to Update");



                }

                search1();
                NoClientSelected.BringToFront();

            }
            
        }

        private void NoClientSelected_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please select a client to update");
        }

        private void txtPostcode_TextChanged(object sender, EventArgs e)
        {

        }

        SqlConnection con;
        public UpdateClient()
        {
            InitializeComponent();
        }

        private void UpdateClient_Load(object sender, EventArgs e)
        {
            cmbCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select distinct [CompanyName] from Company";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Company");
            daEmployee.Fill(dsSampleDatabase, "Company");
            int noRows = dsSampleDatabase.Tables["Company"].Rows.Count;
            // Iterate through the result set and add each id & name to the combobox
            foreach (DataRow dr in dsSampleDatabase.Tables["Company"].Rows)
            {
                var item = new ComboBoxItems();
                item.Text = dr["CompanyName"].ToString();
                cmbCompany.Items.Add(item);
            }

            NoClientSelected.BringToFront();
            button4.SendToBack();
            button1.BringToFront();

            TxtClientID.Enabled = false;
            txtClientSN.Enabled = false;
            txtFirstName.Enabled = false;
            txtCompanyID.Enabled = false;
            txtTell.Enabled = false;
            txtEmail.Enabled = false;
            txtAdd1.Enabled = false;
            txtPostcode.Enabled = false;
            txtCounty.Enabled = false;
            cbActive.Enabled = false;
            dtDOR.Enabled = false;
            cmbCompany.Enabled = false;
        }

        private void search1()
        {
            string select = "SELECT clientid, clientFN, clientSN, companyID, active FROM CLIENT WHERE Clientsn LIKE '%" + txtSearch.Text + "%'";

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
