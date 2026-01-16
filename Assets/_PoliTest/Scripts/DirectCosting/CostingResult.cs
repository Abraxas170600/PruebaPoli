using System;

namespace PoliTest.DirectCosting
{
    [Serializable]
    public readonly struct CostingResult
    {
        public readonly decimal TotalCost;
        public readonly decimal ExpectedUtility;
        public readonly decimal SalePrice;

        public CostingResult(decimal totalCost, decimal expectedUtility, decimal salePrice)
        {
            TotalCost = totalCost;
            ExpectedUtility = expectedUtility;
            SalePrice = salePrice;
        }
    }
}

