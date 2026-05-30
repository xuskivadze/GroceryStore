using GroceryStore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroceryStore.Data.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasOne(x => x.Cart)
                   .WithMany(c => c.CartItems)
                   .HasForeignKey(x => x.CartId);

            builder.HasOne(x => x.Product)
                   .WithMany(p => p.CartItems)
                   .HasForeignKey(x => x.ProductId);
        }
    }
}
