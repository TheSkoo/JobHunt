using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobHunt
{
    public partial class frmPrintableReport : Form
    {
        private List<ReportItem> history;
        public frmPrintableReport(List<ReportItem> history)
        {
            InitializeComponent();
            this.history = history;
        }

        private void frmPrintableReport_Load(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            var currentDate = history.Min(i => i.TimeStamp).Date;
            sb.Append(currentDate.ToString("d"));
            sb.Append(Environment.NewLine);

            foreach (ReportItem item in history)
            {
                if( item.TimeStamp.Date != currentDate)
                {
                    currentDate = item.TimeStamp.Date;
                    sb.Append(Environment.NewLine);
                    sb.Append(currentDate.ToString("d"));
                    sb.Append(Environment.NewLine);
                }

                sb.Append(item.Status + ", " + item.Description + ", " + item.Contact + ", " + item.JobTitle);
                sb.Append(Environment.NewLine);
            }

            rtb.Text = sb.ToString();
        }

        private void btnIDES_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();

            DateTime StartOfWeek = new DateTime(2026, 2, 8);
            DateTime EndOfWeek = StartOfWeek.AddDays(14);
            while (StartOfWeek <= DateTime.Now.Date)
            {
                sb.Append(StartOfWeek.ToString("M") + " to " + EndOfWeek.ToString("M"));
                sb.Append(Environment.NewLine);

                var items = history.Where(i => i.TimeStamp.Date >= StartOfWeek && i.TimeStamp.Date < EndOfWeek);
                foreach (ReportItem item in items)
                {
                    sb.Append(item.Status + ", " + item.Description + ", " + item.Contact + ", " + item.JobTitle);
                    sb.Append(Environment.NewLine);
                }
                sb.Append(Environment.NewLine);
                StartOfWeek = StartOfWeek.AddDays(14);
                EndOfWeek = StartOfWeek.AddDays(14);
            }
            rtb.Text = sb.ToString();

        }
    }
}
