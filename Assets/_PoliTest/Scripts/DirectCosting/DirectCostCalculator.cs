namespace PoliTest.DirectCosting
{
    public sealed class DirectCostCalculator : IDirectCostCalculator
    {
        public CostingResult Calculate(CostingValues v)
        {
            var total = v.Material + v.Labor + v.Cif;
            var expectedUtility = total * (v.UtilityPercent / 100m);
            var salePrice = total + expectedUtility;

            return new CostingResult(total, expectedUtility, salePrice);
        }
    }
}
