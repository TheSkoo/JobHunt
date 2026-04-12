using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobHunt
{
    public class ReportItem
    {
        public DateTime TimeStamp { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string Contact { get; set; }
        public string JobTitle { get; set; }
    }
}
