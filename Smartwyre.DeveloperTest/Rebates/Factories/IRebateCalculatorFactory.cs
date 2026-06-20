using Smartwyre.DeveloperTest.Rebates.Calculators;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Rebates.Factories;

public interface IRebateCalculatorFactory
{
    IRebateCalculator GetCalculator(IncentiveType incentiveType);
}
