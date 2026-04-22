using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Tests.Common;

public sealed class MoneyTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var money = Money.Create(99.99m, "USD");

        Assert.Equal(99.99m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Create_NormalizesLowercaseCurrency()
    {
        var money = Money.Create(10m, "usd");

        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Create_NegativeAmount_Throws()
    {
        Assert.Throws<ArgumentException>(() => Money.Create(-1m, "USD"));
    }

    [Fact]
    public void Create_EmptyCurrency_Throws()
    {
        Assert.Throws<ArgumentException>(() => Money.Create(10m, ""));
    }

    [Fact]
    public void Create_CurrencyNotThreeLetters_Throws()
    {
        Assert.Throws<ArgumentException>(() => Money.Create(10m, "US"));
    }

    [Fact]
    public void Add_SameCurrency_SumsAmounts()
    {
        var a = Money.Create(10m, "USD");
        var b = Money.Create(20m, "USD");

        var result = a + b;

        Assert.Equal(30m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Add_DifferentCurrencies_Throws()
    {
        var usd = Money.Create(10m, "USD");
        var eur = Money.Create(10m, "EUR");

        Assert.Throws<InvalidOperationException>(() => _ = usd + eur);
    }

    [Fact]
    public void Equality_SameAmountAndCurrency_AreEqual()
    {
        var a = Money.Create(50m, "USD");
        var b = Money.Create(50m, "USD");

        Assert.Equal(a, b);
    }

    [Fact]
    public void Equality_DifferentAmount_AreNotEqual()
    {
        var a = Money.Create(50m, "USD");
        var b = Money.Create(51m, "USD");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Equality_DifferentCurrency_AreNotEqual()
    {
        var a = Money.Create(50m, "USD");
        var b = Money.Create(50m, "EUR");

        Assert.NotEqual(a, b);
    }
}
