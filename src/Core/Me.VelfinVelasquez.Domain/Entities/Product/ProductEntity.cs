namespace Me.VelfinVelasquez.Domain.Entities.Product
{
    public class ProductEntity
    {
        public Guid Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SupplierProduct.SupplierProductEntity> SupplierProducts { get; set; } = new List<SupplierProduct.SupplierProductEntity>();
        public ICollection<Wishlist.WishlistEntity> Wishlists { get; set; } = new List<Wishlist.WishlistEntity>();
    }
}
