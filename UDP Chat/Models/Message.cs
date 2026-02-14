using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UDP_Chat.Models
{
    public class Message
    {
        public string Author { get; set; }
        public string Text { get; set; }
        public string Time { get; set; }
    }
}
