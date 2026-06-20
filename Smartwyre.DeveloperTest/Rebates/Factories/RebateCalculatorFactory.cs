using System;
using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Rebates.Factories;

public class RebateCalculatorFactory : IRebateCalculatorFactory
{
    private readonly IReadOnlyDictionary<IncentiveType, IRebateCalculator> _calculators;

    public RebateCalculatorFactory(IEnumerable<IRebateCalculator> calculators)
    {
        _calculators = calculators.ToDictionary(calculator => calculator.IncentiveType);
    }

    public IRebateCalculator GetCalculator(IncentiveType incentiveType)
    {
        if (!_calculators.TryGetValue(incentiveType, out var calculator))
        {
            throw new NotSupportedException($"No rebate calculator registered for incentive type '{incentiveType}'.");
        }

        return calculator;
    }
}
