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
    public partial class UpdateStaff : Form
    {
        Connection cs = new Connection();
        string StaffID, StaffFN, StaffSN, StaffNIN, Add1, County, DateOfHire, Postcode, Tell, DOH;

        private void button15_Click(object sender, EventArgs e)
        {
            this.Hide();
            Help HelpPage = new Help();
            HelpPage.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button4.SendToBack();
            button1.BringToFront();
            NoClientSelected.SendToBack();

            txtStaffID.Enabled = false;
            txtStaffSN.Enabled = false;
            txtStaffFN.Enabled = false;
            txtNIN.Enabled = false;
            txtTell.Enabled = false;
            txtAdd1.Enabled = false;
            txtPostcode.Enabled = false;
            txtCounty.Enabled = false;
            
            dtDOH.Enabled = false;

            txtStaffID.Text = "";
            txtStaffSN.Text = "";
            txtStaffFN.Text = "";
            txtNIN.Text = "";
            txtTell.Text = "";
            txtAdd1.Text = "";
            txtPostcode.Text = "";
            txtCounty.Text = "";
            
            dtDOH.Text = "13/01/2022";
            dataGridView1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //select button
            
            button2.BringToFront();
            button4.BringToFront();
            button1.SendToBack();
            dataGridView1.Enabled = false;
            


            txtStaffSN.Enabled = true;
            txtStaffFN.Enabled = true;
            txtNIN.Enabled = true;
            txtTell.Enabled = true;
            
            txtAdd1.Enabled = true;
            txtPostcode.Enabled = true;
            txtCounty.Enabled = true;
            
           

            txtStaffID.Text = StaffID;
            txtStaffSN.Text = StaffSN;
            txtStaffFN.Text = StaffSN;
            txtTell.Text = Tell;
            txtNIN.Text = StaffNIN;
            
            txtAdd1.Text = Add1;
            txtPostcode.Text = Postcode;
            txtCounty.Text = County;


           

            dtDOH.Text = DOH;
            dataGridView1.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool AddToTable = true;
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

                s1.StaffFN = (txtStaffFN.Text);
                epStaffFN.Dispose();

                epStaffFN.Icon = Properties.Resources.Correct;
                epStaffFN.SetError(txtStaffFN, "Correct");


            }
            catch (Exception1 exc)
            {
                epStaffFN.Dispose();
                epStaffFN.Icon = Properties.Resources.Wrong;
                epStaffFN.SetError(txtStaffFN, exc.ErrorMessageM);
                AddToTable = false;


            }
            try
            {

                s1.StaffSN = (txtStaffSN.Text);
                epStaffSN.Dispose();

                epStaffSN.Icon = Properties.Resources.Correct;
                epStaffSN.SetError(txtStaffSN, "Correct");


            }
            catch (Exception1 exc)
            {
                epStaffSN.Dispose();
                epStaffSN.Icon = Properties.Resources.Wrong;
                epStaffSN.SetError(txtStaffSN, exc.ErrorMessageM);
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

            epDOH.Dispose();
            epDOH.Icon = Properties.Resources.Correct;
            epDOH.SetError(dtDOH, "Correct");

            if (AddToTable == true)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        con.Open();
                        using (SqlCommand command = new SqlCommand("Update Staff set  StaffID = '" + txtStaffID.Text + "'  , StaffSN = '" + txtStaffSN.Text +
                         "' , StaffFN = '" + txtStaffFN.Text + "'  , StaffNIN  = '" + txtNIN.Text + "'  , Tell = '" + txtTell.Text + "'  , Add1 = '" + txtAdd1.Text + "' , postcode = '" + txtPostcode.Text + "', county = '" + txtCounty.Text + "', DateOHire = '" + dtDOH.Value.ToString("MM/dd/yyyy") + "'   where StaffID = " + txtStaffID.Text, con))
                        {

                            command.ExecuteNonQuery();
                        }
                        con.Close();
                        
                    }
                    search1();
                }
                catch (Exception)
                {
                    MessageBox.Show("Please select a valid Staff Member");
                    
                }
                
            }

            
        }

        private void NoClientSelected_Click(object sender, EventArgs e)
        {
            MessageBox.Show("please search for and select a client");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to delete Staff member with staff id " + StaffID, "delete Client", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Hand);
            try
            {
                if (answer == System.Windows.Forms.DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(cs.MyConnections))
                    {
                        con.Open();
                        using (SqlCommand command = new SqlCommand("Update Staff set  active = '" + "0" + "'   where Staff = " + StaffID, con))
                        {

                            command.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                
            }
            catch 
            {

                MessageBox.Show("Please select the Staff Member you want to delete");
            }
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu Menu = new Menu();
            Menu.Show();
        }

        private void datagridselect(object sender, DataGridViewCellMouseEventArgs e)
        {
            StaffID = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            StaffSN = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            StaffFN = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            StaffNIN = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            Add1 = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            Postcode = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
            County = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            DOH = dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString();
            Tell = dataGridView1.Rows[e.RowIndex].Cells[8].Value.ToString();
            
            
        }

        private void txtTell_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCounty_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        public UpdateStaff()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            search1();
        }

        private void search1()
        {
            string select = "SELECT * FROM Staff WHERE StaffID LIKE '%" + txtSearch.Text + "%'";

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
