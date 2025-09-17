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
    public partial class InvoiceReportForm : Form
    {
        public InvoiceReportForm()
        {
            InitializeComponent();
        }

        private void InvoiceReportForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SimpsonsDataSet.DataTable3' table. You can move, or remove it, as needed.
            this.DataTable3TableAdapter.Fill(this.SimpsonsDataSet.DataTable3);

            //this.reportViewer1.RefreshReport();
        }
    }
}
