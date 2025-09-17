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
    public partial class ClientInvoice : Form
    {
        public ClientInvoice()
        {
            InitializeComponent();
        }

        private void ClientInvoice_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SimpsonsDataSet.Client' table. You can move, or remove it, as needed.
            this.ClientTableAdapter.Fill(this.SimpsonsDataSet.Client);

            //this.reportViewer1.RefreshReport();
            
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.ClientTableAdapter.FillBy(this.SimpsonsDataSet.Client, ((int)(System.Convert.ChangeType(clientIDToolStripTextBox.Text, typeof(int)))));
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            Menu menuform = new Menu();
            menuform.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Help helpfrm = new Help();
            helpfrm.Show();
        }
    }
}
