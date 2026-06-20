using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Rebates.Calculators;

public interface IRebateCalculator
{
    IncentiveType IncentiveType { get; }

    bool CanCalculate(Rebate rebate, Product product, CalculateRebateRequest request);

    decimal Calculate(Rebate rebate, Product product, CalculateRebateRequest request);
}
