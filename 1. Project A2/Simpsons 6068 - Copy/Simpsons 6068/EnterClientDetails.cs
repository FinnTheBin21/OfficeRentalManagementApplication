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
    public partial class EnterClientDetails : Form
    {
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        int nextEmployeeNo;
        public bool AddToTable = true;
        public EnterClientDetails()
        {
            InitializeComponent();
        }

        private void EnterClientDetails_Load(object sender, EventArgs e)
        {
            // makes sure user dosnt manualy type into the combobox
            cmbCompany.DropDownStyle = ComboBoxStyle.DropDownList;



            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Client";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Client");
            daEmployee.Fill(dsSampleDatabase, "Client");


            //fill company combobox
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

            
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Client";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Client");
            daEmployee.Fill(dsSampleDatabase, "Client");
            int norows = dsSampleDatabase.Tables["Client"].Rows.Count;
            if (norows == 0)
            {
                nextEmployeeNo = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["Client"].Rows[norows - 1];
                nextEmployeeNo = int.Parse(drEmployee["Clientid"].ToString()) + 1;
            }
            txtClientID.Text = nextEmployeeNo.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu EnterC = new Menu();
            EnterC.Show();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu goBack = new Menu();
            goBack.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddCompany EnterC = new AddCompany();
            EnterC.Show();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            AddToTable = true;
            Client c1 = new Client();

            

            


            try
            {

                c1.ClientID = int.Parse(txtClientID.Text);
                errorClientID.Dispose();

                errorClientID.Icon = Properties.Resources.Correct;
                errorClientID.SetError(txtClientID, "Correct");


            }
            catch
            {
                errorClientID.Dispose();
                errorClientID.Icon = Properties.Resources.Wrong;
                errorClientID.SetError(txtClientID, "do not leave this feild blank");
                AddToTable = false;


            }

            try
            {


                c1.ClientFN = txtClientFN.Text;
                errorClientFN.Dispose();

                errorClientFN.Icon = Properties.Resources.Correct;
                errorClientFN.SetError(txtClientFN, "Correct");


            }
            catch (Exception1 exc)
            {
                errorClientFN.Dispose();
                errorClientFN.Icon = Properties.Resources.Wrong;
                errorClientFN.SetError(txtClientFN, exc.ErrorMessageM);
                if(exc.ErrorMessageM == "This name is inaproporate please change it or be terminated")
                {
                    this.BackgroundImage = Properties.Resources.moneky_with_gun;
                }

                AddToTable = false;
                


            }

            try
            {


                c1.ClientSN = txtClientSN.Text;
                errorClientSN.Dispose();

                errorClientSN.Icon = Properties.Resources.Correct;
                errorClientSN.SetError(txtClientSN, "Correct");


            }
            catch (Exception1 exc)
            {
                errorClientSN.Dispose();
                errorClientSN.Icon = Properties.Resources.Wrong;
                errorClientSN.SetError(txtClientSN, exc.ErrorMessageM);
                if (exc.ErrorMessageM == "This name is inaproporate please change it or be terminated")
                {
                    this.BackgroundImage = Properties.Resources.moneky_with_gun;
                    MessageBox.Show("you have attempted to enter inappropriate data onto system files prepare to be terminated", "Warning",
                                 MessageBoxButtons.AbortRetryIgnore,
                                 MessageBoxIcon.Warning);
                }

                AddToTable = false;



            }



            //






            if (cmbCompany.Text != "")
            {
                Connection connectionStr = new Connection();
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"select CompanyID from company where CompanyName = '" + cmbCompany.Text + "'";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn = new SqlConnection(cnstr);
                SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
                conn.Open();



                int companyid = Convert.ToInt32(cmd.ExecuteScalar());

                c1.CompanyID = companyid;
                errorCompanyID.Dispose();

                errorCompanyID.Icon = Properties.Resources.Correct;
                errorCompanyID.SetError(cmbCompany, "Correct");
            }
            else
            {
                errorCompanyID.Dispose();
                errorCompanyID.Icon = Properties.Resources.Wrong;
                errorCompanyID.SetError(cmbCompany, "do not leave this feild blank");
                AddToTable = false;
            }
            

            try
            {

                c1.Tell = txtTell.Text;
                errorTell.Dispose();

                errorTell.Icon = Properties.Resources.Correct;
                errorTell.SetError(txtTell, "Correct");


            }
            catch (Exception1 exc)
            {
                errorTell.Dispose();
                errorTell.Icon = Properties.Resources.Wrong;
                errorTell.SetError(txtTell, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                c1.Add1 = txtAdd1.Text;
                errorAdd1.Dispose();

                errorAdd1.Icon = Properties.Resources.Correct;
                errorAdd1.SetError(txtAdd1, "Correct");


            }
            catch (Exception1 exc)
            {
                errorAdd1.Dispose();
                errorAdd1.Icon = Properties.Resources.Wrong;
                errorAdd1.SetError(txtAdd1, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                c1.PostCode = txtPostCode.Text;
                errorPostcode.Dispose();

                errorPostcode.Icon = Properties.Resources.Correct;
                errorPostcode.SetError(txtPostCode, "Correct");


            }
            catch (Exception1 exc)
            {
                errorPostcode.Dispose();
                errorPostcode.Icon = Properties.Resources.Wrong;
                errorPostcode.SetError(txtPostCode, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                c1.County = txtCounty.Text;
                errorCounty.Dispose();

                errorCounty.Icon = Properties.Resources.Correct;
                errorCounty.SetError(txtCounty, "Correct");


            }
            catch (Exception1 exc)
            {
                errorCounty.Dispose();
                errorCounty.Icon = Properties.Resources.Wrong;
                errorCounty.SetError(txtCounty, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {


                c1.Email = txtEmail.Text;
                errorEmail.Dispose();

                errorEmail.Icon = Properties.Resources.Correct;
                errorEmail.SetError(txtEmail, "Correct");


            }
            catch (Exception1 exc)
            {
                errorEmail.Dispose();
                errorEmail.Icon = Properties.Resources.Wrong;
                errorEmail.SetError(txtEmail, exc.ErrorMessageM);
                if (exc.ErrorMessageM == "This name is inaproporate please change it or be terminated")
                {
                    this.BackgroundImage = Properties.Resources.moneky_with_gun;
                    MessageBox.Show("you have attempted to enter inappropriate data onto system files prepare to be terminated", "Warning",
                                 MessageBoxButtons.AbortRetryIgnore,
                                 MessageBoxIcon.Warning);
                }

                AddToTable = false;



            }

            try
            {

                c1.DateOfRegistration = dateTimePicker1.Value;
                errorProviderD.Dispose();

                errorProviderD.Icon = Properties.Resources.Correct;
                errorProviderD.SetError(dateTimePicker1, "Correct");


            }
            catch (Exception1 exc)
            {
                errorProviderD.Dispose();
                errorProviderD.Icon = Properties.Resources.Wrong;
                errorProviderD.SetError(dateTimePicker1, exc.ErrorMessageM);
                AddToTable = false;


            }

            if (AddToTable == true)
            {
                

                Connection connectionStr = new Connection();
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO [Client] (ClientFN,ClientSN,ClientID,CompanyID,Tell,Email,Add1,PostCode,County,Active,DateOfRegistration) VALUES
                                ('"+ c1.ClientFN + "','" + c1.ClientSN + "'," + c1.ClientID + "," + c1.CompanyID + ",'" + c1.Tell + "','"+ c1.Email + "','" + c1.Add1 + "','" + c1.PostCode + "','" + c1.County + "',1,'" + c1.DateOfRegistration.ToString("MM/dd/yyyy") + "');";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn = new SqlConnection(cnstr);
                SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
                conn.Open();
                cmd.ExecuteNonQuery();

                
                EnterClientDetails EnterC = new EnterClientDetails();
                EnterC.Show();
                this.Hide();



            }


            

        }
        

    }
}
