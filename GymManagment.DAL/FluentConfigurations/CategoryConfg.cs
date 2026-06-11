using GymManagment.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.FluentConfigurations
{
    internal class CategoryConfg : IEntityTypeConfiguration<Category>

    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.CategoryName).HasColumnType("varchar").HasMaxLength(30);

            builder.HasData(
                new Category { id = 1, CategoryName = "cardio" },
                new Category { id = 2, CategoryName = "Strength" },
                new Category { id = 3, CategoryName = "Yoga" },
                new Category { id = 4, CategoryName = "Boxing" }

                ); 
        }
    }
}
