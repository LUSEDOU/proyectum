using Proyectum.Core;

namespace Proyectum.Tests;

public class ProductValidationTests
{
    [Fact]
    public void ValidateProduct_ValidProduct_ReturnsOk()
    {
        var product = new Product
        {
            Id = "1",
            Name = "Test Product",
            Price = 100.50m,
            Stock = 10
        };

        var result = ProductValidation.validateProduct(product);

        Assert.True(result.IsOk);
        Assert.Equal(product, result.ResultValue);
    }

    [Fact]
    public void ValidateProduct_NegativeStock_ReturnsError()
    {
        var product = new Product
        {
            Id = "1",
            Name = "Test Product",
            Price = 100.50m,
            Stock = -1
        };

        var result = ProductValidation.validateProduct(product);

        Assert.True(result.IsError);
        Assert.Contains("Stock cannot be negative", result.ErrorValue);
    }
}
