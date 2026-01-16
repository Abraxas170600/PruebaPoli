using UnityEngine;

namespace PoliTest.DirectCosting
{
    [CreateAssetMenu(menuName = "DirectCosting/Costing Config")]
    public sealed class CostingConfig : ScriptableObject
    {
        [Header("Unit costs (COP)")]
        public int minUnitCost = 100_000;
        public int maxUnitCost = 500_000;

        [Header("Utility percent (%)")]
        public int minUtilityPercent = 50;
        public int maxUtilityPercent = 120;

        [Header("Rounding")]
        public int decimals = 2;
        public decimal tolerance = 0.01m;
    }
}
