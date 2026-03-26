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
    public partial class Form1 : Form
    {
        private Dl dl;
        private List<Contact> contacts;
        private bool initializing = true;
        private int currentContactId;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dl = new Dl();
            contacts = dl.GetContacts();
            BindingList<Contact> bl = new BindingList<Contact>(contacts);
            dgvContacts.DataSource = bl;
            dgvContacts.Columns[0].Visible = false;
            dgvContacts.Columns[2].Visible = false;
            dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvContacts.Columns[1].SortMode = DataGridViewColumnSortMode.Automatic;
            initializing = false;
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            var addContact = new frmAddContact(contacts);
            addContact.ShowDialog();
        }

        private void dgvContatcs_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (!initializing)
            {
                var dgvr = dgvContacts.Rows[e.RowIndex];
                currentContactId = Int32.Parse(dgvr.Cells[0].Value.ToString());
                var events = dl.GetEvents(currentContactId);
                BindingList<Event> ev = new BindingList<Event>(events);
                dgvEvents.DataSource = ev;
                dgvEvents.Columns[0].Visible = false;
                dgvEvents.Columns[1].Visible = false;
                dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                rtbContact.Text = contacts.Where(c => c.PkId == currentContactId).First().Name;
            }
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            var ae = new frmAddEvent(currentContactId);
            ae.ShowDialog();
        }
    }
}
