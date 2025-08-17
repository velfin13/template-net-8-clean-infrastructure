using Me.VelfinVelasquez.Domain.Entities.Product;
using Me.VelfinVelasquez.Domain.Entities.Supplier;

namespace Me.VelfinVelasquez.Domain.Entities.SupplierProduct
{
    public class SupplierProductEntity
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid SupplierId { get; set; }
        public decimal? BasePrice { get; set; }

        public ProductEntity Product { get; set; } = default!;
        public SupplierEntity Supplier { get; set; } = default!;
        public ICollection<Batch.BatchEntity> Batches { get; set; } = new List<Batch.BatchEntity>();
    }
}
