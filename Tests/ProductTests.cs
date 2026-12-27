using NUnit.Framework;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite.Tests;

public class ProductTests
{
    [TestCase(10, 0, 10)]
    [TestCase(10, 25, 7.5)]
    [TestCase(19.99, 15, 16.99)]
    [TestCase(9.99, 10, 8.99)]
    [TestCase(10, 100, 0)]
    public void FinalPrice_ApplyDiscount_ReturnsRoundedPrice(double price, int discount, double expected)
    {
        var product = new Product { Price = price, Discount = discount };

        Assert.That(product.FinalPrice, Is.EqualTo(expected).Within(0.001));
    }

    [TestCase(5, 10, true)]
    [TestCase(9, 10, true)]
    [TestCase(10, 10, false)]
    [TestCase(11, 10, false)]
    [TestCase(0, 0, false)]
    [TestCase(0, 1, true)]
    public void IsLowStock_QuantityVsMinimum_ReturnsExpected(int quantity, int minQuantity, bool expected)
    {
        var product = new Product { Quantity = quantity, MinQuantity = minQuantity };

        Assert.That(product.IsLowStock, Is.EqualTo(expected));
    }
    private static Product CreateValidProduct() => new Product
    {
        Name = "Piens",
        CategoryId = 1,
        SupplierId = 1,
        PurchasePrice = 1.0,
        Price = 1.5,
        Quantity = 10,
        MinQuantity = 2,
        Discount = 0
    };

    [Test]
    public void Validate_ValidProduct_ReturnsNull()
    {
        Assert.That(CreateValidProduct().Validate(), Is.Null);
    }

    [TestCase("", false)]
    [TestCase("   ", false)]
    [TestCase("A", true)]
    public void Validate_Name_RequiredField(string name, bool isValid)
    {
        var product = CreateValidProduct();
        product.Name = name;

        Assert.That(product.Validate() == null, Is.EqualTo(isValid));
    }

    [TestCase(50, true)]
    [TestCase(51, false)]
    public void Validate_NameLength_Boundary(int length, bool isValid)
    {
        var product = CreateValidProduct();
        product.Name = new string('A', length);

        Assert.That(product.Validate() == null, Is.EqualTo(isValid));
    }

    [TestCase(-1, false)]
    [TestCase(0, true)]
    [TestCase(100, true)]
    [TestCase(101, false)]
    public void Validate_Discount_Boundary(int discount, bool isValid)
    {
        var product = CreateValidProduct();
        product.Discount = discount;

        Assert.That(product.Validate() == null, Is.EqualTo(isValid));
    }

    [TestCase(-1, false)]
    [TestCase(0, true)]
    [TestCase(1, true)]
    public void Validate_Quantity_CannotBeNegative(int quantity, bool isValid)
    {
        var product = CreateValidProduct();
        product.Quantity = quantity;

        Assert.That(product.Validate() == null, Is.EqualTo(isValid));
    }
}