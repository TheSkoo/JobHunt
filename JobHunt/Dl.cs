using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace JobHunt
{
    public class Dl
    {
        string connectionString = "Server=localhost;Database=JobHunt;Trusted_Connection=True;TrustServerCertificate=True";

        public List<Contact> GetContacts()
        {
            List<Contact> result = new List<Contact>();
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =
                "SELECT C.[PkID], [Contact], [JobTitle], [Status], E.[PkID], [TimeStamp], [Description] "
                + "FROM [Contacts] C INNER JOIN [Events] E ON C.[PkID] = E.[ContactId] "
                + "ORDER BY c.[PkID], E.[TimeStamp]";
            using (SqlDataReader rdr = cmd.ExecuteReader())
            {
                // Read data row by row
                while (rdr.Read())
                {
                    var pkID = rdr.GetInt32(0);
                    if (!result.Any(c => c.PkId == pkID))
                    {
                        result.Add(new Contact()
                        {
                            PkId = pkID,
                            Name = rdr.GetString(1),
                            JobTitle = rdr.GetString(2),
                            Status = rdr.GetString(3)
                        });
                    }
                    var contact = result.Where(c => c.PkId == pkID).First();
                    contact.Events.Add(new Event()
                    {
                        PkID = rdr.GetInt32(4),
                        TimeStamp = rdr.GetDateTime(5),
                        Description = rdr.GetString(6)
                    });
                }
            }
            conn.Close();
            return result;
        }

        public Contact AddContact(string contact, string jobTitle, string timeStamp, string description)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =
                "INSERT INTO [Contacts] ([Contact], [JobTitle], [Status]) "
                + "VALUES('" + EscapeSinleQuote(contact) + "', '" + EscapeSinleQuote(jobTitle) + "', 'Waiting'); "
                + "SELECT SCOPE_IDENTITY();";
            var contactId = cmd.ExecuteScalar();

            cmd.CommandText =
                "INSERT INTO [Events] "
                + "(ContactId, TimeStamp, Description) "
                + "VALUES(" + contactId.ToString() + ", '" + timeStamp + "', '" + EscapeSinleQuote(description) + "'); "
                + "SELECT SCOPE_IDENTITY();";
            var eventId = cmd.ExecuteScalar();
            conn.Close();

            var contactObj = new Contact() { 
                PkId = Int32.Parse(contactId.ToString()), 
                Name = contact, 
                JobTitle = jobTitle,
                Status = "Waiting"};
            contactObj.Events.Add(new Event() { 
                PkID = Int32.Parse(eventId.ToString()), 
                ContactId = Int32.Parse(contactId.ToString()), 
                TimeStamp = DateTime.Parse(timeStamp), 
                Description = description });
            return contactObj;
        }

        public List<Event> GetEvents(int contactId)
        {
            var result = new List<Event>();
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =
                "SELECT [PkID], [TimeStamp], [Description], [ContactId] "
                + "FROM [Events] "
                + " WHERE [ContactId] = " + contactId.ToString() + " ORDER BY [PkID]";
            using (SqlDataReader rdr = cmd.ExecuteReader())
            {
                // Read data row by row
                while (rdr.Read())
                {
                    result.Add(new Event()
                    {
                        PkID = rdr.GetInt32(0),
                        ContactId = contactId,
                        TimeStamp = rdr.GetDateTime(1).Date,
                        Description = rdr.GetString(2)
                    });
                }
            }
            conn.Close();
            return result;
        }

        public List<ReportItem> GetHistory()
        {
            var result = new List<ReportItem>();
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =
                "select [TimeStamp], [Status], [Description], [Contact], [JobTitle] "
                + "from[Events] E inner join[Contacts] C ON E.ContactId = C.[PkID] "
                + "order by[TimeStamp], [Contact]";
            using (SqlDataReader rdr = cmd.ExecuteReader())
            {
                while (rdr.Read())
                {
                    result.Add(new ReportItem()
                    {
                        TimeStamp = rdr.GetDateTime(0),
                        Status = rdr.GetString(1),
                        Description = rdr.GetString(2),
                        Contact = rdr.GetString(3),
                        JobTitle = rdr.GetString(4)
                    });
                }
            }
            conn.Close();
            return result;
        }

        public void InsertEvent(int contactId, DateTime timeStamp, string description, bool declined)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText =
                "INSERT INTO [Events] ([ContactId], [TimeStamp], [Description]) "
                + "VALUES("
                + contactId.ToString() + ", "
                + "'" + timeStamp.ToString("d") + "', "
                + "'" + EscapeSinleQuote(description) + "')";
            cmd.ExecuteNonQuery();

            if (declined)
            {
                cmd.CommandText =
                    "UPDATE [Contacts] SET [Status] = 'Declined' "
                    + "WHERE [PkID] = " + contactId.ToString();
                cmd.ExecuteNonQuery();
            }
            conn.Close();
        }
        private string EscapeSinleQuote(string s)
        {
            return s.Replace("'", "''");
        }
    }
}
