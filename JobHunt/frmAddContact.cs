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
    public partial class frmAddContact : Form
    {
        private Dl dl;
        private List<Contact> contacts;

        public frmAddContact(List<Contact> contacts)
        {
            InitializeComponent();
            this.contacts = contacts;
        }

        private void frmAddContact_Load(object sender, EventArgs e)
        {
            dl = new Dl();
            tbTS.Text = DateTime.Now.Date.ToString("d");
            tbDesc.Text = "Applied on line";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var newContact = dl.AddContact(tbContact.Text, tbJobTitle.Text, tbTS.Text, tbDesc.Text);
            contacts.Add(newContact);
            this.Close();
        }

    }
}
