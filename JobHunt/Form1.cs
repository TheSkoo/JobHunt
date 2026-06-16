using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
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
            BindingList<Contact> bl = new BindingList<Contact>(contacts);
            dgvContacts.DataSource = bl;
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
            var events = dl.GetEvents(currentContactId);
            BindingList<Event> ev = new BindingList<Event>(events);
            dgvEvents.DataSource = ev;
            dgvEvents.Columns[0].Visible = false;
            dgvEvents.Columns[1].Visible = false;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            rtbContact.Text = contacts.Where(c => c.PkId == currentContactId).First().Name;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvContacts.ClearSelection();
            var crit = tbSearch.Text;
            var subset = contacts
                .Where(s =>
                    (s.Name?.IndexOf(crit, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (s.Events != null && s.Events.Any(ev => ev.Description?.IndexOf(crit, StringComparison.OrdinalIgnoreCase) >= 0))
                )
                .ToList();

            BindingList<Contact> bl = new BindingList<Contact>(subset);
            dgvContacts.DataSource = bl;
            if (subset.Count > 0)
            {
                var events = dl.GetEvents(subset.First().PkId);
                BindingList<Event> ev = new BindingList<Event>(events);
                dgvEvents.DataSource = ev;
                dgvEvents.Columns[0].Visible = false;
                dgvEvents.Columns[1].Visible = false;
                dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                rtbContact.Text = contacts.Where(c => c.PkId == currentContactId).First().Name;
            }
            else
            {
                dgvEvents.DataSource = null;
                rtbContact.Text = string.Empty;
            }
        }

        private void btnSearchClear_Click(object sender, EventArgs e)
        {
            tbSearch.Text = string.Empty;
            BindingList<Contact> bl = new BindingList<Contact>(contacts);
            dgvContacts.DataSource = bl;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var ae = new frnReport();
            ae.ShowDialog();
        }

        private void tbSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Execute your search logic
                btnSearch_Click(this, EventArgs.Empty);

                // Optional: Suppress the default Windows "ding" alert sound
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
