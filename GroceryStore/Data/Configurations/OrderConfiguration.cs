using GroceryStore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroceryStore.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.TotalPrice)
                   .HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(x => x.UserId);
        }
    }
}
