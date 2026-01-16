using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PoliTest.DirectCosting
{
    public sealed class FieldFeedbackView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField input;
        [SerializeField] private TMP_Text message;
        [SerializeField] private Image background;

        [Header("Colors")]
        [SerializeField] private Color okColor = new(0.75f, 1f, 0.75f);
        [SerializeField] private Color badColor = new(1f, 0.75f, 0.75f);
        [SerializeField] private Color neutralColor = Color.white;

        public void SetNeutral()
        {
            SetColor(neutralColor);
            if (message) message.text = string.Empty;
        }

        public void SetCorrect()
        {
            SetColor(okColor);
            if (message) message.text = "Correcto";
        }

        public void SetIncorrect(string correctValue)
        {
            SetColor(badColor);
            if (message) message.text = $"Incorrecto. Correcto: {correctValue}";
        }

        private void SetColor(Color c)
        {
            if (background) background.color = c;
            else if (input && input.targetGraphic) input.targetGraphic.color = c;
        }
    }
}
