using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Rebates.Factories;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests.Services;

public class RebateServiceTests
{
    [Fact]
    public void Calculate_ReturnsSuccessAndStoresResult_WhenCalculatorCanCalculate()
    {
        var rebateDataStore = new FakeRebateDataStore(
            new Rebate
            {
                Identifier = "rebate-1",
                Incentive = IncentiveType.FixedRateRebate
            });
        var productDataStore = new FakeProductDataStore(
            new Product { Identifier = "product-1" });
        var calculator = new FakeRebateCalculator
        {
            CanCalculateResult = true,
            CalculateResult = 99m
        };
        var service = CreateService(rebateDataStore, productDataStore, calculator);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "product-1",
            Volume = 5m
        });

        Assert.True(result.Success);
        Assert.True(calculator.CanCalculateCalled);
        Assert.True(calculator.CalculateCalled);
        Assert.Equal(1, rebateDataStore.StoreCallCount);
        Assert.Equal(99m, rebateDataStore.LastStoredAmount);
        Assert.Equal("rebate-1", rebateDataStore.LastStoredRebate.Identifier);
    }

    [Fact]
    public void Calculate_ReturnsFailure_WhenCalculatorCannotCalculate()
    {
        var rebateDataStore = new FakeRebateDataStore(
            new Rebate
            {
                Identifier = "rebate-1",
                Incentive = IncentiveType.FixedRateRebate
            });
        var productDataStore = new FakeProductDataStore(
            new Product { Identifier = "product-1" });
        var calculator = new FakeRebateCalculator { CanCalculateResult = false };
        var service = CreateService(rebateDataStore, productDataStore, calculator);

        var result = service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "product-1",
            Volume = 5m
        });

        Assert.False(result.Success);
        Assert.True(calculator.CanCalculateCalled);
        Assert.False(calculator.CalculateCalled);
        Assert.Equal(0, rebateDataStore.StoreCallCount);
    }

    [Fact]
    public void Calculate_ThrowsKeyNotFoundException_WhenRebateIsNotFound()
    {
        var calculator = new FakeRebateCalculator();
        var service = CreateService(
            new FakeRebateDataStore(),
            new FakeProductDataStore(new Product { Identifier = "product-1" }),
            calculator);

        var exception = Assert.Throws<KeyNotFoundException>(() => service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "missing-rebate",
            ProductIdentifier = "product-1",
            Volume = 5m
        }));

        Assert.Contains("missing-rebate", exception.Message);
        Assert.False(calculator.CanCalculateCalled);
        Assert.False(calculator.CalculateCalled);
    }

    [Fact]
    public void Calculate_ThrowsKeyNotFoundException_WhenProductIsNotFound()
    {
        var calculator = new FakeRebateCalculator();
        var service = CreateService(
            new FakeRebateDataStore(new Rebate
            {
                Identifier = "rebate-1",
                Incentive = IncentiveType.FixedRateRebate
            }),
            new FakeProductDataStore(),
            calculator);

        var exception = Assert.Throws<KeyNotFoundException>(() => service.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "rebate-1",
            ProductIdentifier = "missing-product",
            Volume = 5m
        }));

        Assert.Contains("missing-product", exception.Message);
        Assert.False(calculator.CanCalculateCalled);
        Assert.False(calculator.CalculateCalled);
    }

    private static RebateService CreateService(
        FakeRebateDataStore rebateDataStore,
        FakeProductDataStore productDataStore,
        FakeRebateCalculator calculator)
    {
        return new RebateService(
            rebateDataStore,
            productDataStore,
            new FakeRebateCalculatorFactory(calculator));
    }

    private sealed class FakeRebateCalculator : IRebateCalculator
    {
        public bool CanCalculateResult { get; set; } = true;
        public decimal CalculateResult { get; set; }

        public bool CanCalculateCalled { get; private set; }
        public bool CalculateCalled { get; private set; }

        public IncentiveType IncentiveType => IncentiveType.FixedRateRebate;

        public bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            CanCalculateCalled = true;
            return CanCalculateResult;
        }

        public decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request)
        {
            CalculateCalled = true;
            return CalculateResult;
        }
    }

    private sealed class FakeRebateCalculatorFactory : IRebateCalculatorFactory
    {
        private readonly IRebateCalculator _calculator;

        public FakeRebateCalculatorFactory(IRebateCalculator calculator)
        {
            _calculator = calculator;
        }

        public IRebateCalculator GetCalculator(IncentiveType incentiveType) => _calculator;
    }

    private sealed class FakeRebateDataStore : IRebateDataStore
    {
        private readonly Dictionary<string, Rebate> _rebates = new();

        public int StoreCallCount { get; private set; }
        public decimal LastStoredAmount { get; private set; }
        public Rebate LastStoredRebate { get; private set; }

        public FakeRebateDataStore(params Rebate[] rebates)
        {
            foreach (var rebate in rebates)
            {
                _rebates[rebate.Identifier] = rebate;
            }
        }

        public IEnumerable<Rebate> GetRebates() => _rebates.Values;

        public Rebate GetRebate(string rebateIdentifier)
        {
            _rebates.TryGetValue(rebateIdentifier, out var rebate);
            return rebate;
        }

        public void StoreCalculationResult(Rebate account, decimal rebateAmount)
        {
            StoreCallCount++;
            LastStoredRebate = account;
            LastStoredAmount = rebateAmount;
        }
    }

    private sealed class FakeProductDataStore : IProductDataStore
    {
        private readonly Dictionary<string, Product> _products = new();

        public FakeProductDataStore(params Product[] products)
        {
            foreach (var product in products)
            {
                _products[product.Identifier] = product;
            }
        }

        public IEnumerable<Product> GetProducts() => _products.Values;

        public Product GetProduct(string productIdentifier)
        {
            _products.TryGetValue(productIdentifier, out var product);
            return product;
        }
    }
}
