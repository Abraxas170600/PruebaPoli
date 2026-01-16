using System;

namespace PoliTest.DirectCosting
{
    [Serializable]
    public readonly struct CostingValues
    {
        public readonly decimal Material;
        public readonly decimal Labor;
        public readonly decimal Cif;
        public readonly decimal UtilityPercent;

        public CostingValues(decimal material, decimal labor, decimal cif, decimal utilityPercent)
        {
            Material = material;
            Labor = labor;
            Cif = cif;
            UtilityPercent = utilityPercent;
        }
    }
}
