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
    public partial class EnterStaffDetails : Form
    {
        SqlDataAdapter daEmployee;
        DataSet dsSampleDatabase = new DataSet();
        SqlCommandBuilder cmdBEmployee;
        DataRow drEmployee;
        string cnstr, sqlEmployee;
        int nextstaffNo;
        public bool AddToTable = true;
        public EnterStaffDetails()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //opens help page
            Help helpform = new Help();
            helpform.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //returns to menu
            Menu menuform = new Menu();
            menuform.Show();
            this.Close();
        }

        private void EnterStaffDetails_Load(object sender, EventArgs e)
        {
            DateTime simpsonsOpeningDate =  new DateTime(2019, 05, 09, 0, 0, 0);

            //deletes button bodres
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderColor = System.Drawing.Color.Green ;

            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderColor = System.Drawing.Color.Green;

            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderColor = System.Drawing.Color.Green;

            //get the next staffID
            Connection connectionStr = new Connection();
            cnstr = connectionStr.MyConnections;
            sqlEmployee = @"select * from Staff";
            daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
            cmdBEmployee = new SqlCommandBuilder(daEmployee);
            daEmployee.FillSchema(dsSampleDatabase, SchemaType.Source, "Staff");
            daEmployee.Fill(dsSampleDatabase, "Staff");
            int norows = dsSampleDatabase.Tables["Staff"].Rows.Count;
            if (norows == 0)
            {
                nextstaffNo = 1;
            }

            else
            {
                drEmployee = dsSampleDatabase.Tables["Staff"].Rows[norows - 1];
                nextstaffNo = int.Parse(drEmployee["StaffID"].ToString()) + 1;
            }
            txtStaffID.Text = nextstaffNo.ToString();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            AddToTable = true;
            Staff s1 = new Staff();

            try
            {

                s1.StaffID = int.Parse(txtStaffID.Text);
                epStaffID.Dispose();

                epStaffID.Icon = Properties.Resources.Correct;
                epStaffID.SetError(txtStaffID, "Correct");


            }
            catch 
            {
                epStaffID.Dispose();
                epStaffID.Icon = Properties.Resources.Wrong;
                epStaffID.SetError(txtStaffID, "do not leave this feild blank");
                AddToTable = false;


            }

            try
            {

                s1.StaffFN = (txtFirstname.Text);
                epStaffFN.Dispose();

                epStaffFN.Icon = Properties.Resources.Correct;
                epStaffFN.SetError(txtFirstname, "Correct");


            }
            catch (Exception1 exc)
            {
                epStaffFN.Dispose();
                epStaffFN.Icon = Properties.Resources.Wrong;
                epStaffFN.SetError(txtFirstname, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                s1.StaffSN = (txtSecondName.Text);
                epStaffSN.Dispose();

                epStaffSN.Icon = Properties.Resources.Correct;
                epStaffSN.SetError(txtSecondName, "Correct");


            }
            catch (Exception1 exc)
            {
                epStaffSN.Dispose();
                epStaffSN.Icon = Properties.Resources.Wrong;
                epStaffSN.SetError(txtSecondName, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                s1.StaffNIN = (txtNIN.Text);
                epNIN.Dispose();

                epNIN.Icon = Properties.Resources.Correct;
                epNIN.SetError(txtNIN, "Correct");


            }
            catch (Exception1 exc)
            {
                epNIN.Dispose();
                epNIN.Icon = Properties.Resources.Wrong;
                epNIN.SetError(txtNIN, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                s1.Tell = (txtTell.Text);
                epTell.Dispose();

                epTell.Icon = Properties.Resources.Correct;
                epTell.SetError(txtTell, "Correct");


            }
            catch (Exception1 exc)
            {
                epTell.Dispose();
                epTell.Icon = Properties.Resources.Wrong;
                epTell.SetError(txtTell, exc.ErrorMessageM);
                AddToTable = false;


            }

            try
            {

                s1.Add1 = (txtAdd1.Text);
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

                s1.County = (txtCounty.Text);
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

                s1.Postcode = (txtPostcode.Text);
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

            if (AddToTable == true)
            {

                DateTime dateofReg = DateTime.Now;
                Connection connectionStr = new Connection();
                cnstr = connectionStr.MyConnections;
                sqlEmployee = @"INSERT INTO [Staff] (StaffID,StaffFN,StaffSN,StaffNIN,Tell,Postcode,Add1,county,dateOHire, active) 
                VALUES ('" + s1.StaffID + "','" + s1.StaffFN + "','" + s1.StaffSN + "','" + s1.StaffNIN + "','" + s1.Tell + "','" + s1.Postcode + "','" + s1.Add1 + "','" + s1.County + "','"  + dateofReg.ToString("MM/dd/yyyy") + "',1);";

                daEmployee = new SqlDataAdapter(sqlEmployee, cnstr);
                cmdBEmployee = new SqlCommandBuilder(daEmployee);

                SqlConnection conn = new SqlConnection(cnstr);
                SqlCommand cmd = new SqlCommand(sqlEmployee, conn);
                conn.Open();
                cmd.ExecuteNonQuery();


                EnterStaffDetails EnterS = new EnterStaffDetails();
                EnterS.Show();
                this.Hide();



            }

        }
    }
}
