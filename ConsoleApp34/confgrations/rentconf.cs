using ConsoleApp34.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp34.confgrations
{
    class rentconf : IEntityTypeConfiguration<rent>
    {
        public void Configure(EntityTypeBuilder<rent> s)
        {
            s.HasOne(p => p.members).WithMany(p => p.rent).HasForeignKey(p => p.memberid).OnDelete(DeleteBehavior.NoAction);
            s.HasOne(p => p.taberent).WithMany(o => o.renttabe).HasForeignKey(p => p.copyid).OnDelete(DeleteBehavior.NoAction);

        }
    }
}
