using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Rebates.Factories;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static int Main(string[] args)
    {
        using var serviceProvider = ConfigureServices();

        var rebateService = serviceProvider.GetRequiredService<IRebateService>();
        var rebateDataStore = serviceProvider.GetRequiredService<IRebateDataStore>();
        var productDataStore = serviceProvider.GetRequiredService<IProductDataStore>();

        Console.WriteLine("This runner prompts for rebate input values and calculates the rebate.");
        Console.WriteLine("Provide the rebate identifier, product identifier, and volume when prompted.");

        ShowAvailableProducts(productDataStore);
        ShowAvailableRebates(rebateDataStore);

        var request = BuildRequest();
        if (request == null)
        {
            Console.WriteLine("Invalid input. Exiting.");
            return 1;
        }

        try
        {
            var result = rebateService.Calculate(request);
            Console.WriteLine();
            Console.WriteLine("Rebate calculation result:");
            Console.WriteLine(result.Success ? "  - Success" : "  - No rebate was calculated for the provided request");
            Console.WriteLine();
            Console.WriteLine("Request details:");
            Console.WriteLine($"  Rebate Identifier: {request.RebateIdentifier}");
            Console.WriteLine($"  Product Identifier: {request.ProductIdentifier}");
            Console.WriteLine($"  Volume: {request.Volume}");
            return result.Success ? 0 : 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static CalculateRebateRequest BuildRequest()
    {
        Console.WriteLine("Enter rebate details to calculate a rebate.");
        Console.WriteLine("Press Enter without typing to cancel.");

        var rebateIdentifier = Prompt("Rebate Identifier");
        var productIdentifier = Prompt("Product Identifier");
        var volumeInput = Prompt("Volume");
    
        if (string.IsNullOrWhiteSpace(rebateIdentifier) || string.IsNullOrWhiteSpace(productIdentifier) || string.IsNullOrWhiteSpace(volumeInput))
        {
            Console.WriteLine("Rebate identifier, product identifier, and volume are required.");
            return null;
        }

        if (!decimal.TryParse(volumeInput, out var volume))
        {
            Console.WriteLine($"Invalid volume '{volumeInput}'. Please provide a numeric value.");
            return null;
        }

        return  new CalculateRebateRequest
        {
            RebateIdentifier = rebateIdentifier,
            ProductIdentifier = productIdentifier,
            Volume = volume
        };
    }

    private static string Prompt(string label)
    {
        Console.Write(label + ": ");
        return Console.ReadLine() ?? string.Empty;
    }

    private static void ShowAvailableProducts(IProductDataStore productDataStore)
    {
        Console.WriteLine();
        Console.WriteLine("Available products:");
        foreach (var product in productDataStore.GetProducts())
        {
            Console.WriteLine($"  - Identifier: {product.Identifier}, Price: {product.Price:C}, UOM: {product.Uom}, Supported incentives: {product.SupportedIncentives}");
        }
        Console.WriteLine();
    }

    private static void ShowAvailableRebates(IRebateDataStore rebateDataStore)
    {
        Console.WriteLine("Available rebates:");
        foreach (var rebate in rebateDataStore.GetRebates())
        {
            Console.WriteLine($"  - Identifier: {rebate.Identifier}, Incentive: {rebate.Incentive.ToString()}, Amount: { rebate.Amount:C}, Percentage: {rebate.Percentage}");
        }
        Console.WriteLine();
    }

    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddScoped<IRebateService, RebateService>();
        services.AddScoped<IRebateDataStore, RebateDataStore>();
        services.AddScoped<IProductDataStore, ProductDataStore>();

        services.AddScoped<IRebateCalculator, FixedCashAmountCalculator>();
        services.AddScoped<IRebateCalculator, FixedRateRebateCalculator>();
        services.AddScoped<IRebateCalculator, AmountPerUomCalculator>();
        services.AddScoped<IRebateCalculatorFactory, RebateCalculatorFactory>();

        return services.BuildServiceProvider();
    }
}
