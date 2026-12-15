namespace Catalog.Domain.Exceptions
{

    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }
    }

    public class NotFoundException : DomainException
    {
        public NotFoundException(string entityName, object id)
            : base($"{entityName} {id} was not found.")
        { }
    }

    public class DuplicateReferenceException : DomainException
    {
        public DuplicateReferenceException(string reference)
            : base($"A product with reference '{reference}' already exists.")
        { }
    }

    public class InsufficientStockException : DomainException
    {
        public InsufficientStockException(int productId, int requested)
            : base($"Insufficient stock for product {productId}: {requested} units requested.")
        { }
    }

    public class ConcurrencyConflictException : DomainException
    {
        public ConcurrencyConflictException()
            : base("The product was modified by someone else. Reload it and try again.") { }
    }

    public class DomainValidationException : DomainException
    {
        public string Field { get; }

        public DomainValidationException(string field, string message) : base(message)
        { Field = field; }
    }
}
