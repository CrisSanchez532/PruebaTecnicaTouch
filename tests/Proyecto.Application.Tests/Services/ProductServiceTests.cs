using Moq;
using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;
using Proyecto.Application.Services;

namespace Proyecto.Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _sut = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CallsInsertAndReturnsNewId()
    {
        var request = new CreateProductRequest("Producto A", "Desc", 99.99m, 10, 2);
        _repository
            .Setup(r => r.InsertAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(100);

        var id = await _sut.CreateAsync(request);

        Assert.Equal(100, id);
        _repository.Verify(
            r => r.InsertAsync(request, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithNegativeQuantity_ThrowsArgumentException_AndDoesNotCallInsert()
    {
        var request = new CreateProductRequest("Producto", null, 10m, -1, 1);

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(request));

        Assert.Contains("cantidad", ex.Message, StringComparison.OrdinalIgnoreCase);
        _repository.Verify(
            r => r.InsertAsync(It.IsAny<CreateProductRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WithEmptyName_ThrowsArgumentException(string nombre)
    {
        var request = new CreateProductRequest(nombre, null, 1m, 1, 1);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(request));

        _repository.Verify(
            r => r.InsertAsync(It.IsAny<CreateProductRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithNegativePrice_ThrowsArgumentException()
    {
        var request = new CreateProductRequest("X", null, -0.01m, 0, 1);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(request));

        _repository.Verify(
            r => r.InsertAsync(It.IsAny<CreateProductRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidCategoryId_ThrowsArgumentException()
    {
        var request = new CreateProductRequest("X", null, 1m, 0, 0);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(request));

        _repository.Verify(
            r => r.InsertAsync(It.IsAny<CreateProductRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
