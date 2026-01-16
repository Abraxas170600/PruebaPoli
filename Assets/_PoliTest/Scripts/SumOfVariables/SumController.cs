using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoliTest.Sum
{
    public sealed class SumController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_InputField nInput;
        [SerializeField] private Button generateButton;
        [SerializeField] private TMP_Text numbersText;
        [SerializeField] private TMP_Text sumText;
        [SerializeField] private TMP_Text errorText;

        [Header("Rules")]
        [SerializeField] private int minN = 1;
        [SerializeField] private int maxN = 20;
        [SerializeField] private int minValue = 1;
        [SerializeField] private int maxValue = 100;

        private readonly List<int> _numbers = new();
        private readonly StringBuilder _sb = new(256);

        private void Awake()
        {

            if (nInput) nInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            if (generateButton) generateButton.onClick.AddListener(OnGenerateClicked);

            ResetUI();
        }

        private void OnDestroy()
        {
            if (generateButton) generateButton.onClick.RemoveListener(OnGenerateClicked);
        }

        private void OnGenerateClicked()
        {
            ClearError();

            if (!TryGetN(out int n))
            {
                ResetResults();
                return;
            }

            GenerateNumbers(n);
            RenderResults();
        }

        private bool TryGetN(out int n)
        {
            n = 0;

            if (nInput == null || string.IsNullOrWhiteSpace(nInput.text))
            {
                SetError($"Ingresa un entero entre {minN} y {maxN}.");
                return false;
            }

            if (!int.TryParse(nInput.text.Trim(), out n))
            {
                SetError("Formato inválido. Solo enteros.");
                return false;
            }

            if (n < minN || n > maxN)
            {
                SetError($"El número debe estar entre {minN} y {maxN}.");
                return false;
            }

            return true;
        }

        private void GenerateNumbers(int n)
        {
            _numbers.Clear();
            _numbers.Capacity = Mathf.Max(_numbers.Capacity, n);

            for (int i = 0; i < n; i++)
            {
                int value = Random.Range(minValue, maxValue + 1);
                _numbers.Add(value);
            }
        }

        private void RenderResults()
        {
            if (numbersText == null || sumText == null) return;

            _sb.Clear();
            int sum = 0;

            for (int i = 0; i < _numbers.Count; i++)
            {
                int v = _numbers[i];
                sum += v;
                _sb.Append(i + 1).Append(") ").Append(v).Append('\n');
            }

            numbersText.text = _sb.ToString();
            sumText.text = $"Sumatoria total: {sum}";
        }

        private void ResetUI()
        {
            ClearError();
            ResetResults();
        }

        private void ResetResults()
        {
            if (numbersText) numbersText.text = string.Empty;
            if (sumText) sumText.text = "Sumatoria total: 0";
            _numbers.Clear();
            _sb.Clear();
        }

        private void SetError(string msg)
        {
            if (errorText) errorText.text = msg;
        }

        private void ClearError()
        {
            if (errorText) errorText.text = string.Empty;
        }
    }
}
