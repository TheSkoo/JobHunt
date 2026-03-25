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
    public partial class frmAddEvent : Form
    {
        private int contactId;
        public frmAddEvent(int contactId)
        {
            InitializeComponent();
            this.contactId = contactId;
        }

        private void frmAddEvent_Load(object sender, EventArgs e)
        {
            tbDate.Text = DateTime.Now.Date.ToString("d");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var dl = new Dl();
            dl.InsertEvent(
                contactId, 
                DateTime.Parse(tbDate.Text), 
                tbDescription.Text, 
                cbDeclined.Checked);
            this.Close();
        }
    }
}
