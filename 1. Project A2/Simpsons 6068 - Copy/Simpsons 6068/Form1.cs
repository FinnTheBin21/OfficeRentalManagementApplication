using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simpsons_6068
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SimpsonsDataSet.DataTable1' table. You can move, or remove it, as needed.
            this.DataTable1TableAdapter.Fill(this.SimpsonsDataSet.DataTable1);

            //this.reportViewer1.RefreshReport();




        }

        

        

        private void fillBy2ToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.DataTable1TableAdapter.FillBy2(this.SimpsonsDataSet.DataTable1, ((int)(System.Convert.ChangeType(bookingIDToolStripTextBox1.Text, typeof(int)))));

            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);


            }
            MessageBox.Show("bookingID peramater loaded");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Menu menuform = new Menu();
            menuform.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Help helppg = new Help();
            helppg.Show();
        }
    }
}
