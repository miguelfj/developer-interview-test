using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Rebates.Calculators;

public class FixedCashAmountCalculatorTests
{
    private readonly FixedCashAmountCalculator _calculator = new();

    [Fact]
    public void CanCalculate_ReturnsTrue_WhenProductSupportsIncentiveAndAmountIsPositive()
    {
        var rebate = new Rebate { Amount = 25m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        Assert.True(_calculator.CanCalculate(rebate, product, new CalculateRebateRequest()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CanCalculate_ReturnsFalse_WhenAmountIsNotPositive(decimal amount)
    {
        var rebate = new Rebate { Amount = amount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        Assert.False(_calculator.CanCalculate(rebate, product, new CalculateRebateRequest()));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenRebateIsNull()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        Assert.False(_calculator.CanCalculate(null!, product, new CalculateRebateRequest()));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductIsNull()
    {
        var rebate = new Rebate { Amount = 25m };

        Assert.False(_calculator.CanCalculate(rebate, null!, new CalculateRebateRequest()));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductDoesNotSupportIncentive()
    {
        var rebate = new Rebate { Amount = 25m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        Assert.False(_calculator.CanCalculate(rebate, product, new CalculateRebateRequest()));
    }

    [Fact]
    public void Calculate_ReturnsRebateAmount()
    {
        var rebate = new Rebate { Amount = 25m };

        var result = _calculator.Calculate(rebate, new Product(), new CalculateRebateRequest());

        Assert.Equal(25m, result);
    }
}

public class FixedRateRebateCalculatorTests
{
    private readonly FixedRateRebateCalculator _calculator = new();

    [Fact]
    public void CanCalculate_ReturnsTrue_WhenAllInputsAreValid()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product
        {
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.True(_calculator.CanCalculate(rebate, product, request));
    }

    [Theory]
    [InlineData(0, 100, 5)]
    [InlineData(0.1, 0, 5)]
    [InlineData(0.1, 100, 0)]
    public void CanCalculate_ReturnsFalse_WhenPercentagePriceOrVolumeIsZero(
        decimal percentage, decimal price, decimal volume)
    {
        var rebate = new Rebate { Percentage = percentage };
        var product = new Product
        {
            Price = price,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = volume };

        Assert.False(_calculator.CanCalculate(rebate, product, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenRebateIsNull()
    {
        var product = new Product
        {
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_calculator.CanCalculate(null!, product, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductIsNull()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_calculator.CanCalculate(rebate, null!, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductDoesNotSupportIncentive()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product
        {
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };
        var request = new CalculateRebateRequest { Volume = 5m };

        Assert.False(_calculator.CanCalculate(rebate, product, request));
    }

    [Fact]
    public void Calculate_ReturnsPriceTimesPercentageTimesVolume()
    {
        var rebate = new Rebate { Percentage = 0.1m };
        var product = new Product { Price = 100m };
        var request = new CalculateRebateRequest { Volume = 5m };

        var result = _calculator.Calculate(rebate, product, request);

        Assert.Equal(50m, result);
    }
}

public class AmountPerUomCalculatorTests
{
    private readonly AmountPerUomCalculator _calculator = new();

    [Fact]
    public void CanCalculate_ReturnsTrue_WhenAllInputsAreValid()
    {
        var rebate = new Rebate { Amount = 5m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.True(_calculator.CanCalculate(rebate, product, request));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(5, 0)]
    public void CanCalculate_ReturnsFalse_WhenAmountOrVolumeIsZero(decimal amount, decimal volume)
    {
        var rebate = new Rebate { Amount = amount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = volume };

        Assert.False(_calculator.CanCalculate(rebate, product, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenRebateIsNull()
    {
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.False(_calculator.CanCalculate(null!, product, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductIsNull()
    {
        var rebate = new Rebate { Amount = 5m };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.False(_calculator.CanCalculate(rebate, null!, request));
    }

    [Fact]
    public void CanCalculate_ReturnsFalse_WhenProductDoesNotSupportIncentive()
    {
        var rebate = new Rebate { Amount = 5m };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };
        var request = new CalculateRebateRequest { Volume = 10m };

        Assert.False(_calculator.CanCalculate(rebate, product, request));
    }

    [Fact]
    public void Calculate_ReturnsAmountTimesVolume()
    {
        var rebate = new Rebate { Amount = 5m };
        var request = new CalculateRebateRequest { Volume = 10m };

        var result = _calculator.Calculate(rebate, new Product(), request);

        Assert.Equal(50m, result);
    }
}
