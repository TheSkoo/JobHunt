using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobHunt
{
    public class Contact
    {
        public int PkId { get; set; }
        public string Name { get; set; }
        public string JobTitle { get; set; }
        public string Status { get; set; }
        public List<Event> Events { get; set; } = new List<Event>();
    }
}
