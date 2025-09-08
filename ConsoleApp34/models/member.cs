using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.models
{
   public  class member
    {
        public int memberid { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        [InverseProperty("members")]
        public virtual ICollection<rent> rent { get; set; } = new HashSet<rent>();
    }
}
