using System;
using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Rebates.Factories;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Rebates.Factories;

public class RebateCalculatorFactoryTests
{
    private readonly RebateCalculatorFactory _factory = new(new IRebateCalculator[]
    {
        new FixedCashAmountCalculator(),
        new FixedRateRebateCalculator(),
        new AmountPerUomCalculator()
    });

    [Theory]
    [InlineData(IncentiveType.FixedCashAmount, typeof(FixedCashAmountCalculator))]
    [InlineData(IncentiveType.FixedRateRebate, typeof(FixedRateRebateCalculator))]
    [InlineData(IncentiveType.AmountPerUom, typeof(AmountPerUomCalculator))]
    public void GetCalculator_ReturnsRegisteredCalculator(IncentiveType incentiveType, Type expectedType)
    {
        var calculator = _factory.GetCalculator(incentiveType);

        Assert.IsType(expectedType, calculator);
    }

    [Fact]
    public void GetCalculator_ThrowsNotSupportedException_WhenIncentiveTypeIsNotRegistered()
    {
        var factory = new RebateCalculatorFactory(Array.Empty<IRebateCalculator>());

        Assert.Throws<NotSupportedException>(() => factory.GetCalculator(IncentiveType.FixedRateRebate));
    }
}
