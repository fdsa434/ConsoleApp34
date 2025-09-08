using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.models
{
   public class rent
    {
        public int id { get; set; }
        public string rentdate { get; set; }
        public string returndate { get; set; }
        public int charge { get; set; }
        [ForeignKey(nameof(rent.members))]
        public int? memberid { get; set; }
        [ForeignKey(nameof(rent.taberent))]
        public int? copyid { get; set; }
        [InverseProperty(nameof(member.rent))]
        public virtual member members { get; set; }
        [InverseProperty(nameof(tapedvd.renttabe))]
        public virtual tapedvd taberent { get; set; }



    }
}
