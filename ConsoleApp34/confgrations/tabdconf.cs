using ConsoleApp34.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.confgrations
{
    class tabdconf : IEntityTypeConfiguration<tapedvd>
    {
        public void Configure(EntityTypeBuilder<tapedvd> t)
        {
            t.HasOne(p => p.suppliers).WithMany(p => p.tapedvdsuppliers).HasForeignKey(p => p.subid).OnDelete(DeleteBehavior.NoAction);
            t.HasOne(p => p.movies).WithMany(p => p.tapedvds).HasForeignKey(p => p.movieid).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
