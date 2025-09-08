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
    public class memberconf : IEntityTypeConfiguration<member>
    {
        public void Configure(EntityTypeBuilder<member> m)
        {
            m.HasKey(p => p.memberid);
            m.HasMany(p => p.rent).WithOne(p => p.members).HasForeignKey(p => p.memberid).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
