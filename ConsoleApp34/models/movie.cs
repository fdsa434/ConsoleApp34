using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.models
{
    public class movie
    {
        public int id { get; set; }
        public string title { get; set; }
        public double rating { get; set; }
        [InverseProperty(nameof(tapedvd.movies))]
        public virtual ICollection<tapedvd> tapedvds { get; set; } = new HashSet<tapedvd>();

    }
}
