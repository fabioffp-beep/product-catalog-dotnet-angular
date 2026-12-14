namespace Catalog.Domain.Products
{
    public class Product
    {
        public int Id { get; private set; }

        public string InternalReference { get; private set; } = null!;

        public string Name { get; private set; } = null!;

        public string? Description { get; private set; }

        public decimal Price { get; private set; }

        public int Stock { get; private set; }

        public Guid Version { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? UpdatedAt { get; private set; }

        private Product() { }


        public Product(string internalReference, string name, decimal price, DateTimeOffset createdAt, int stock = 0, string? description = null)
        {
            ValidateCore(internalReference, name, price);
            if (stock < 0) throw new ArgumentException("Stock must be at least 0.");

            InternalReference = internalReference.Trim();
            Name = name.Trim();
            Price = price;
            Stock = stock;
            CreatedAt = createdAt;
            Version = Guid.NewGuid();
            if (!string.IsNullOrWhiteSpace(description)) Description = description.Trim();

        }

        public void Update(string internalReference, string name, decimal price, DateTimeOffset updatedAt, string? description)
        {
            ValidateCore(internalReference, name, price);

            InternalReference = internalReference.Trim();
            Name = name.Trim();
            Price = price;
            Description = description?.Trim();
            Version = Guid.NewGuid();
            UpdatedAt = updatedAt;
        }


        private void ValidateCore(string internalReference, string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(internalReference)) throw new ArgumentException("InternalReference is required.");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
            if (price <= 0) throw new ArgumentException("Price must be greater than 0.");
        }

    }
}
