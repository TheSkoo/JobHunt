using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobHunt
{
    public partial class frnReport : Form
    {
        private List<ReportItem> history;
        public frnReport()
        {
            InitializeComponent();
        }

        private void frnReport_Load(object sender, EventArgs e)
        {
            var dl = new Dl();
            history = dl.GetHistory();
            BindingList<ReportItem> bl = new BindingList<ReportItem>(history);
            dgvReport.DataSource = bl;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var pr = new frmPrintableReport(history);
            pr.ShowDialog();
        }
    }
}
