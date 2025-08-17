namespace Me.VelfinVelasquez.Domain.Entities.Supplier
{
    public class SupplierEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? TaxId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<SupplierProduct.SupplierProductEntity> SupplierProducts { get; set; } = new List<SupplierProduct.SupplierProductEntity>();
    }
}
