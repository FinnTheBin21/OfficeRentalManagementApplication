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
    public partial class AddCompany : Form
    {
        public bool AddToTable = true;
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        int nextEmployeeNo;
        
        public AddCompany()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Help EnterC = new Help();
            EnterC.Show();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            AddToTable = true;
            Company c1 = new Company();

            c1.CompanyID = int.Parse(txtCompanyID.Text);
            epCompanyID.Dispose();

            epCompanyID.Icon = Properties.Resources.Correct;
            epCompanyID.SetError(txtCompanyID, "Correct");

            try
            {


                c1.CompanyName = txtCompanyName.Text;
                epCompanyName.Dispose();

                epCompanyName.Icon = Properties.Resources.Correct;
                epCompanyName.SetError(txtCompanyName, "Correct");


            }
            catch (Exception1 exc)
            {
                epCompanyName.Dispose();
                epCompanyName.Icon = Properties.Resources.Wrong;
                epCompanyName.SetError(txtCompanyName, exc.ErrorMessageM);
                

                AddToTable = false;



            }

            //------------------------------------------------------------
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
            //------------------------------------------------------------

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

            //---------------------------------------------------------------
            try
            {


                c1.Postcode = txtPostCode.Text;
                epPostcode.Dispose();

                epPostcode.Icon = Properties.Resources.Correct;
                epPostcode.SetError(txtPostCode, "Correct");


            }
            catch (Exception1 exc)
            {
                epPostcode.Dispose();
                epPostcode.Icon = Properties.Resources.Wrong;
                epPostcode.SetError(txtPostCode, exc.ErrorMessageM);


                AddToTable = false;



            }
            //-----------------------------------------------------------

            if (AddToTable == true)
            {
                Connection connectionStr = new Connection();
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO [Company] (CompanyID,CompanyName,Add1,Postcode,County) VALUES
                                ('" + c1.CompanyID + "','" + c1.CompanyName + "','" + c1.Add1 + "','" + c1.Postcode + "','" + c1.County + "');";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn = new SqlConnection(cnstr);
                SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            EnterClientDetails EnterCl = new EnterClientDetails();
            EnterCl.Show();
        }

        private void AddCompany_Load(object sender, EventArgs e)
        {
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;

            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Company";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Company");
            daEmployee.Fill(dsSampleDatabase, "Company");
            int norows = dsSampleDatabase.Tables["Company"].Rows.Count;
            if (norows == 0)
            {
                nextEmployeeNo = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["Company"].Rows[norows - 1];
                nextEmployeeNo = int.Parse(drEmployee["CompanyID"].ToString()) + 1;
            }
            txtCompanyID.Text = nextEmployeeNo.ToString();
        }


    }
}
