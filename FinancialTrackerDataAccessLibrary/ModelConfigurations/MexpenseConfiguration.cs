using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FinancialTrackerDataAccessLibrary.ModelConfigurations
{
    internal class MexpenseConfiguration : IEntityTypeConfiguration<Mexpense>
    {
        public void Configure(EntityTypeBuilder<Mexpense> builder)
        {
            
                builder.HasKey(e => e.Id).HasName("PK__MExpense__3214EC0706661602");

                builder.ToTable("MExpense");

                builder.Property(e => e.Id).ValueGeneratedNever();
                builder.Property(e => e.Name).HasMaxLength(50);

        }
    }
}
