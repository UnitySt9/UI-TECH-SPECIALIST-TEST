using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts
{
    public class ProgressBarController : MonoBehaviour
    {
        [SerializeField] private ProgressBar progressBar;
        
        [SerializeField] private Button maxButton;
        [SerializeField] private Button useButton;
        [SerializeField] private Button minusButton;
        [SerializeField] private Button plusButton;
        [SerializeField] private Button goldButton;
        [SerializeField] private Button popUpPanelButton;
        [SerializeField] private Button resetButton;
    
        void Start()
        {
            maxButton.onClick.AddListener(OnMaxButtonClick);
            useButton.onClick.AddListener(OnUseButtonClick);
            goldButton.onClick.AddListener(OnGoldButtonClick);
            popUpPanelButton.onClick.AddListener(OnResetButtonClick);
            resetButton.onClick.AddListener(OnResetButtonClick);
            plusButton.onClick.AddListener(OnPlusButtonClick);
            minusButton.onClick.AddListener(OnMinusButtonClick);
        }
    
        private void OnMaxButtonClick()
        {
            if (progressBar.CanAddExp())
            {
                progressBar.ActivatePreview();
                ButtonsState();
            }
            else
            {
                Debug.Log("Уже достигнут максимум опыта!");
            }
        }
    
        private void OnUseButtonClick()
        {
            progressBar.ApplyExp();
        }

        private void OnGoldButtonClick()
        {
            popUpPanelButton.gameObject.SetActive(true);
        }

        private void OnResetButtonClick()
        {
            progressBar.Reset();
            popUpPanelButton.gameObject.SetActive(false);
            useButton.gameObject.SetActive(false);
            resetButton.gameObject.SetActive(false);
        }

        private void OnPlusButtonClick()
        {
            progressBar.IncreaseValue();
        }
        
        private void OnMinusButtonClick()
        {
            progressBar.DecreaseValue();
        }
        
        private void ButtonsState()
        {
            useButton.gameObject.SetActive(true);
            resetButton.gameObject.SetActive(true);
        }
        private void OnDestroy()
        {
            maxButton.onClick.RemoveListener(OnMaxButtonClick);
            useButton.onClick.RemoveListener(OnUseButtonClick);
            goldButton.onClick.RemoveListener(OnGoldButtonClick);
            popUpPanelButton.onClick.RemoveListener(OnResetButtonClick);
            resetButton.onClick.RemoveListener(OnResetButtonClick);
            plusButton.onClick.RemoveListener(OnPlusButtonClick);
            minusButton.onClick.RemoveListener(OnMinusButtonClick);
        }
    }
}