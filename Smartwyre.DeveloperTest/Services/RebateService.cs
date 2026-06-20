using System.Collections.Generic;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Rebates.Factories;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IRebateCalculatorFactory _rebateCalculatorFactory;

    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IRebateCalculatorFactory rebateCalculatorFactory)
    {
        _rebateDataStore = rebateDataStore;
        _productDataStore = productDataStore;
        _rebateCalculatorFactory = rebateCalculatorFactory;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        Rebate rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        Product product = _productDataStore.GetProduct(request.ProductIdentifier);

        //I added { Success = false } to improve readbility
        var result = new CalculateRebateResult { Success = false };

        if (rebate == null)
        {
            throw new KeyNotFoundException($"Rebate '{request.RebateIdentifier}' was not found.");
        }

        if (product == null)
        {
            throw new KeyNotFoundException($"Product '{request.ProductIdentifier}' was not found.");
        }

        var calculator = _rebateCalculatorFactory.GetCalculator(rebate.Incentive);

        if (!calculator.CanCalculate(rebate, product, request))
        {
            return result;
        }

        var rebateAmount = calculator.Calculate(rebate, product, request);

        _rebateDataStore.StoreCalculationResult(rebate, rebateAmount);

        result.Success = true;

        return result;
    }
}
