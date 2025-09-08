using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.models
{
    public class tapedvd
    {
       public int id { get; set; }
        public double price { get; set; }
        public string date { get; set; }
        [ForeignKey(nameof(tapedvd.movies))]
        public int ?movieid {get; set;}
        [ForeignKey(nameof(tapedvd.suppliers))]
        public int ?subid { get; set; }
        [InverseProperty(nameof(movie.tapedvds))]
        public virtual movie movies { get; set; }
        [InverseProperty(nameof(supplier.tapedvdsuppliers))]
        public virtual supplier suppliers { get; set; }
        [InverseProperty(nameof(rent.taberent))]
        public virtual ICollection<rent> renttabe { get; set; } = new HashSet<rent>();




    }
}
