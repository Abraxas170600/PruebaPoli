using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoliTest.DirectCosting
{
    public sealed class DirectCostingController : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private CostingConfig config;

        [Header("Generated labels")]
        [SerializeField] private TMP_Text materialText;
        [SerializeField] private TMP_Text laborText;
        [SerializeField] private TMP_Text cifText;
        [SerializeField] private TMP_Text utilityPctText;

        [Header("User inputs + feedback")]
        [SerializeField] private FieldFeedbackView totalCostField;
        [SerializeField] private FieldFeedbackView expectedUtilityField;
        [SerializeField] private FieldFeedbackView salePriceField;

        [Header("Button")]
        [SerializeField] private Button checkButton;

        private readonly IDirectCostCalculator calculator = new DirectCostCalculator();

        private CostingValues currentValues;
        private CostingResult correct;

        private void Awake()
        {
            if (!config)
            {
                Debug.LogError("Missing CostingConfig.");
                enabled = false;
                return;
            }

            ForceDecimal(totalCostField);
            ForceDecimal(expectedUtilityField);
            ForceDecimal(salePriceField);

            if (checkButton) checkButton.onClick.AddListener(OnCheckClicked);
        }

        private void Start()
        {
            GenerateNewCase();
        }

        private void GenerateNewCase()
        {
            int mp = Random.Range(config.minUnitCost, config.maxUnitCost + 1);
            int mo = Random.Range(config.minUnitCost, config.maxUnitCost + 1);
            int cif = Random.Range(config.minUnitCost, config.maxUnitCost + 1);
            int utilPct = Random.Range(config.minUtilityPercent, config.maxUtilityPercent + 1);

            currentValues = new CostingValues(mp, mo, cif, utilPct);
            correct = calculator.Calculate(currentValues);

            materialText.text = $"Materia prima: {NumberUtils.ToCop(currentValues.Material, config.decimals)}";
            laborText.text = $"Mano de obra: {NumberUtils.ToCop(currentValues.Labor, config.decimals)}";
            cifText.text = $"CIF: {NumberUtils.ToCop(currentValues.Cif, config.decimals)}";
            utilityPctText.text = $"Utilidad (%): {utilPct}%";

            totalCostField.SetNeutral();
            expectedUtilityField.SetNeutral();
            salePriceField.SetNeutral();
        }

        private void OnCheckClicked()
        {
            ValidateField(totalCostField, correct.TotalCost, out _);
            ValidateField(expectedUtilityField, correct.ExpectedUtility, out _);
            ValidateField(salePriceField, correct.SalePrice, out _);
        }

        private void ValidateField(FieldFeedbackView field, decimal correctValue, out bool isOk)
        {
            TMP_InputField input = field.GetComponentInChildren<TMP_InputField>(true);
            decimal userValue = 0m;
            bool ok = input != null && NumberUtils.TryParseDecimal(input.text, out userValue);

            decimal roundedCorrect = NumberUtils.RoundMoney(correctValue, config.decimals);
            decimal roundedUser = ok ? NumberUtils.RoundMoney(userValue, config.decimals) : decimal.MinValue;

            isOk = ok && NumberUtils.NearlyEqual(roundedUser, roundedCorrect, config.tolerance);

            if (isOk) field.SetCorrect();
            else field.SetIncorrect(NumberUtils.ToCop(roundedCorrect, config.decimals));
        }

        private static void ForceDecimal(FieldFeedbackView field)
        {
            var input = field.GetComponentInChildren<TMP_InputField>(true);
            if (!input) return;
            input.contentType = TMP_InputField.ContentType.DecimalNumber;
        }
    }
}
