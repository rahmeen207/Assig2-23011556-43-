using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program3
{
    public class Book
    { 
        
        public string Title { get; set; }
        public string Author { get; set; }
        public bool Available { get; set; } = true;
        public string BorrowedBy { get; set; } = "";
        public DateTime? BorrowedDate { get; set; } = null;
    }
}
    

