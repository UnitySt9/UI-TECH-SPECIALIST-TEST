using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Вся логика представляет собой Хардкод (в проекте вместо волшебных чисел и строк, будут реальные данные)

namespace _Project.Scripts
{
    public class ProgressBar : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image fillImage;
        [SerializeField] private Image previewFillImage; 
        [SerializeField] private GameObject previewMaxIcon;
        [SerializeField] private GameObject rankContractPanel;
        [SerializeField] private GameObject cardsUpPanel;
        [SerializeField] private GameObject rankUpPanel;
        [SerializeField] private GameObject progressBarPanel;
        
        [Header("Text References")]
        [SerializeField] private TextMeshProUGUI currentText;
        [SerializeField] private TextMeshProUGUI maxText;
        [SerializeField] private TextMeshProUGUI previewText;
        [SerializeField] private TextMeshProUGUI firstCardText;
        [SerializeField] private TextMeshProUGUI secondCardText;
        [SerializeField] private TextMeshProUGUI thirdCardText;
        [SerializeField] private TextMeshProUGUI amountCardsText;
        
    
        [Header("Progress Values")]
        [SerializeField] private int currentExp = 12861;
        [SerializeField] private int maxExp = 15000;
        [SerializeField] private int previewExp = 2139;
        [SerializeField] private int maxCards = 34;
        [SerializeField] private int currentCards;
        [SerializeField] private int firstCardAmount;
        [SerializeField] private int secondCardAmount;
        [SerializeField] private int thirdCardAmount;
    
        private int _previewCurrentExp;
        private bool _isPreviewActive = false;
    
        private void Start()
        {
            InitializeProgressBar();
        }
        
        public void ActivatePreview()
        {
            _isPreviewActive = true;
            previewFillImage.gameObject.SetActive(true);
            previewMaxIcon.SetActive(true);
            firstCardAmount = 5673;
            secondCardAmount = 45;
            thirdCardAmount = 3;
            currentCards = 34;
        
            CardsAmountMockUpdate();
            UpdatePreviewFill();
        }
        
        public void ApplyExp()
        {
            if (_isPreviewActive)
            {
                currentExp = Mathf.Min(currentExp + previewExp, maxExp);
            
                UpdateTexts();
                CardsAmountMockUpdate();
                UpdateFillAmount();
                DeactivatePreview();
            
                if (currentExp >= maxExp)
                {
                    OnMaxExpReached();
                }
            }
        }
        
        public bool CanAddExp()
        {
            return currentExp < maxExp;
        }
        
        public void Reset()
        {
            rankContractPanel.SetActive(false);
            cardsUpPanel.SetActive(true);
            rankUpPanel.SetActive(false);
            progressBarPanel.SetActive(true);

            currentExp = 12861;
            maxExp = 15000;
            previewExp = 2139;
            firstCardAmount = 0;
            secondCardAmount = 0;
            thirdCardAmount = 0;
            currentCards = 0;
            UpdateTexts();
            CardsAmountMockUpdate();
            UpdateFillAmount();
            DeactivatePreview();
        }
    
        private void InitializeProgressBar()
        {
            UpdateTexts();
            CardsAmountMockUpdate();
            UpdateFillAmount();
            DeactivatePreview();
        }
    
        private void UpdateTexts()
        {
            currentText.text = currentExp.ToString("N0").Replace(",", " ");
            maxText.text = "/" + maxExp.ToString("N0").Replace(",", " ");
            previewText.text = "+" + previewExp.ToString("N0").Replace(",", " ");
        }

        private void CardsAmountMockUpdate()
        {
            firstCardText.text = firstCardAmount.ToString("N0") + " /99 999";
            secondCardText.text = secondCardAmount.ToString("N0") + " /999";
            thirdCardText.text = thirdCardAmount.ToString("N0") + " /99";
            amountCardsText.text = currentCards.ToString("N0");
        }
        
        public void IncreaseValue()
        {
            if (currentCards < 34)
            {
                currentCards++;
                CardsAmountMockUpdate();
            }
        }
    
        public void DecreaseValue()
        {
            if (currentCards > maxCards)
            {
                currentCards--;
                CardsAmountMockUpdate();
            }
        }
        
        private void UpdateFillAmount()
        {
            // Рассчитываем заполнение основной шкалы
            float fillAmount = (float)currentExp / maxExp;
            fillImage.fillAmount = Mathf.Clamp01(fillAmount);
        }
    
        private void UpdatePreviewFill()
        {
            if (_isPreviewActive)
            {
                // Рассчитываем общее заполнение с учетом пред просмотра
                int totalWithPreview = currentExp + previewExp;
                float previewFillAmount = (float)totalWithPreview / maxExp;
            
                // Ограничиваем максимальным значением
                previewFillAmount = Mathf.Clamp01(previewFillAmount);
            
                // Устанавливаем fillAmount для preview
                previewFillImage.fillAmount = previewFillAmount;
            
                // Корректируем положение preview (начинается от текущего заполнения)
                RectTransform previewRect = previewFillImage.rectTransform;
                previewRect.anchorMin = new Vector2(fillImage.fillAmount, 0);
                previewRect.anchorMax = new Vector2(previewFillAmount, 1);
                previewRect.offsetMin = Vector2.zero;
                previewRect.offsetMax = Vector2.zero;
            }
        }

        private void DeactivatePreview()
        {
            _isPreviewActive = false;
            previewFillImage.gameObject.SetActive(false);
            previewMaxIcon.SetActive(false);
        }
        
        private void OnMaxExpReached()
        {
            Debug.Log("Достигнут максимум опыта!");
            rankContractPanel.SetActive(true);
            cardsUpPanel.SetActive(false);
            rankUpPanel.SetActive(true);
            progressBarPanel.SetActive(false);
        }
    }
}