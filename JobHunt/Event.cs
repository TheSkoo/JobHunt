using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobHunt
{
    public class Event
    {
        public int PkID {  get; set; }
        public int ContactId { get; set; }
        public DateTime TimeStamp { get; set; }
        public string Description { get; set; }
    }
}
