using Catalog.Application.Enums;
using Catalog.Application.Interfaces;
using Catalog.Application.Models;
using Catalog.Application.Services;
using Catalog.Domain.Exceptions;
using Catalog.Domain.Products;
using NSubstitute;
using NSubstitute.ExceptionExtensions;


namespace Catalog.UnitTests
{
    public class ProductServiceTests
    {
        private readonly IProductRepository _rep = Substitute.For<IProductRepository>();
        private readonly ProductService _sut;

        public ProductServiceTests() => _sut = new ProductService(_rep, TimeProvider.System);


        private static Product NewProduct() =>
            new("LNS-001", "Test lens", 10m, DateTimeOffset.UtcNow);


        [Fact]
        public async Task DeleteAsync_WhenProductMissing_ThrowsNotFound()
        {
            // Arrange: the fake repo says "nothing was deleted"
            _rep.DeleteAsync(1, Arg.Any<CancellationToken>()).Returns(false);

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(1, CancellationToken.None));
        }


        [Fact]
        public async Task CreateAsync_DuplicateReference_ThrowsDuplicateReference()
        {
            var request = new CreateProductRequest("LNS-001", "Test lens", 10m, null);

            _rep.ExistsByReferenceAsync("LNS-001", null, Arg.Any<CancellationToken>()).Returns(true);

            // Act + Assert
            await Assert.ThrowsAsync<DuplicateReferenceException>(() => _sut.CreateAsync(request, CancellationToken.None));
            await _rep.DidNotReceive().AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_ValidRequest_TrimsReferenceAndSaves()
        {
            _rep.ExistsByReferenceAsync("LNS-001", null, Arg.Any<CancellationToken>()).Returns(false);
            _rep.AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<Product>());

            var result = await _sut.CreateAsync(
                new CreateProductRequest("  LNS-001  ", "Test lens", 10m, null), CancellationToken.None);

            Assert.Equal("LNS-001", result.InternalReference);
            await _rep.Received(1).AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DecrementStockAsync_ProductNotFound_ThrowsNotFound()
        {
            _rep.DecrementStockAsync(1, 5, Arg.Any<CancellationToken>())
                .Returns(StockDecrementResult.NotFound);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _sut.DecrementStockAsync(1, 5, CancellationToken.None));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public async Task DecrementStockAsync_InvalidQuantity_ThrowsValidationAndSkipsRepo(int quantity)
        {
            await Assert.ThrowsAsync<DomainValidationException>(
                () => _sut.DecrementStockAsync(1, quantity, CancellationToken.None));

            await _rep.DidNotReceive().DecrementStockAsync(
                Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AddToStockAsync_ProductMissing_ThrowsNotFound()
        {
            _rep.AddToStockAsync(1, 5, Arg.Any<CancellationToken>()).Returns(false);
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((Product?)null);

            await Assert.ThrowsAsync<NotFoundException>(
                () => _sut.AddToStockAsync(1, 5, CancellationToken.None));
        }

        [Fact]
        public async Task AddToStockAsync_WouldOverflow_ThrowsValidation()
        {
            _rep.AddToStockAsync(1, 5, Arg.Any<CancellationToken>()).Returns(false);
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(NewProduct());

            await Assert.ThrowsAsync<DomainValidationException>(
                () => _sut.AddToStockAsync(1, 5, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_ProductMissing_ThrowsNotFound()
        {
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns((Product?)null);
            var request = new UpdateProductRequest("LNS-001", "Name", 10m, null, Guid.NewGuid());

            await Assert.ThrowsAsync<NotFoundException>(
                () => _sut.UpdateAsync(1, request, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_ReferenceUsedByAnotherProduct_ThrowsDuplicate()
        {
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(NewProduct());
            _rep.ExistsByReferenceAsync("TAKEN-1", 1, Arg.Any<CancellationToken>()).Returns(true);
            var request = new UpdateProductRequest("TAKEN-1", "Name", 10m, null, Guid.NewGuid());

            await Assert.ThrowsAsync<DuplicateReferenceException>(
                () => _sut.UpdateAsync(1, request, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateAsync_PassesClientVersionToRepository()
        {
            var version = Guid.NewGuid();
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(NewProduct());
            var request = new UpdateProductRequest("LNS-001", "New name", 12m, null, version);

            await _sut.UpdateAsync(1, request, CancellationToken.None);

            await _rep.Received(1).UpdateAsync(Arg.Any<Product>(), version, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_StaleVersion_PropagatesConflict()
        {
            _rep.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(NewProduct());
            _rep.UpdateAsync(Arg.Any<Product>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>())
                .ThrowsAsync(new ConcurrencyConflictException());
            var request = new UpdateProductRequest("LNS-001", "Name", 10m, null, Guid.NewGuid());

            await Assert.ThrowsAsync<ConcurrencyConflictException>(
                () => _sut.UpdateAsync(1, request, CancellationToken.None));
        }

        [Fact]
        public async Task GetListAsync_OversizedPaging_IsClamped()
        {
            _rep.GetListAsync(1, 100, null, false, Arg.Any<CancellationToken>())
                .Returns(((IReadOnlyList<Product>)Array.Empty<Product>(), 0));

            var result = await _sut.GetListAsync(0, 1000, null, false, CancellationToken.None);

            Assert.Equal(1, result.Page);
            Assert.Equal(100, result.PageSize);
        }

        [Theory]
        [InlineData(-1, 5)]
        [InlineData(10, 5)]
        public async Task GetByStockLevelAsync_InvalidRange_ThrowsValidation(int min, int max)
        {
            await Assert.ThrowsAsync<DomainValidationException>(
                () => _sut.GetByStockLevelAsync(min, max, CancellationToken.None));
        }
    }
}
