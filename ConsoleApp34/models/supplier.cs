using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.models
{
    public class supplier
    {
        public int id { get; set; }
        public string name { get; set; }
        public string adress { get; set; }
        [InverseProperty(nameof(tapedvd.suppliers))]
        public virtual ICollection<tapedvd> tapedvdsuppliers { get; set; } = new HashSet<tapedvd>();


    }
}
