using System;
using System.Collections.Generic;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

public interface IRebateDataStore
{
    IEnumerable<Rebate> GetRebates();
    Rebate GetRebate(string rebateIdentifier);
    void StoreCalculationResult(Rebate account, decimal rebateAmount);
}

public class RebateDataStore : IRebateDataStore
{
    private readonly Dictionary<string, Rebate> _rebates = new()
    {
        {
            "rebate-fixed-rate",
            new Rebate
            {
                Identifier = "rebate-fixed-rate",
                Incentive = IncentiveType.FixedRateRebate,
                Percentage = 0.1m
            }
        },
        {
            "rebate-amount-per-uom",
            new Rebate
            {
                Identifier = "rebate-amount-per-uom",
                Incentive = IncentiveType.AmountPerUom,
                Amount = 5m
            }
        },
        {
            "rebate-fixed-cash",
            new Rebate
            {
                Identifier = "rebate-fixed-cash",
                Incentive = IncentiveType.FixedCashAmount,
                Amount = 25m
            }
        }
    };

    private readonly List<RebateCalculation> _rebateCalculations = new();

    public IEnumerable<Rebate> GetRebates() => _rebates.Values;

    public Rebate GetRebate(string rebateIdentifier)
    {
        _rebates.TryGetValue(rebateIdentifier, out var rebate);

        return rebate;
    }

    public void StoreCalculationResult(Rebate account, decimal rebateAmount)
    {
        _rebateCalculations.Add(new RebateCalculation
        {
            Id = _rebateCalculations.Count + 1,
            Identifier = Guid.NewGuid().ToString(),
            RebateIdentifier = account.Identifier,
            IncentiveType = account.Incentive,
            Amount = rebateAmount
        });
    }
}
