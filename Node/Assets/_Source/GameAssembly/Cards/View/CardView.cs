using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameAssembly.Cards.View
{
    public class CardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text cardNameLabel;
        [SerializeField] private TMP_Text cardDescriptionLabel;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;
        [SerializeField] private Button backButton;

        private CardsManager _cardsManager;

        public void Construct(CardsManager cardsManager) => _cardsManager = cardsManager;

        private void Start()
        {
            Bind();
            DrawCurrentCard();
        }

        private void OnDestroy() => Expose();

        private void DrawCurrentCard()
        {
            var currentData = _cardsManager.GetCurrentCardData();

            cardNameLabel.text = currentData.CardName;
            cardDescriptionLabel.text = currentData.CardDescription;

            acceptButton.gameObject.SetActive(!_cardsManager.IsEnded());
            rejectButton.gameObject.SetActive(!_cardsManager.IsEnded());
        }

        private void OnAcceptClicked()
        {
            _cardsManager.AcceptCard();
            DrawCurrentCard();
        }

        private void OnRejectClicked()
        {
            _cardsManager.RejectCard();
            DrawCurrentCard();
        }

        private void OnBackButtonClicked()
        {
            _cardsManager.GoPreviousCard();
            DrawCurrentCard();
        }

        private void Bind()
        {
            acceptButton.onClick.AddListener(OnAcceptClicked);
            rejectButton.onClick.AddListener(OnRejectClicked);
            backButton.onClick.AddListener(OnBackButtonClicked);
        }

        private void Expose()
        {
            acceptButton.onClick.RemoveAllListeners();
            rejectButton.onClick.RemoveAllListeners();
            backButton.onClick.RemoveAllListeners();
        }
    }
}