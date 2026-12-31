using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TreasureHunt
{
    public class ChestView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image chest;
        [SerializeField] private GameObject track;
        [SerializeField] private Image fill;
        [SerializeField] private RectTransform pile;
        [SerializeField] private Image[] pieces;
        [SerializeField] private TMP_Text amountLabel;

        private ChestSkinSO _skin;
        public RectTransform Pile => pile;

        public void Bind(int index, ChestSkinSO skin, Action<int> select)
        {
            name = $"Chest-{index}";
            _skin = skin;
            button.onClick.AddListener(() => select(index));
        }

        public void Show(bool closed, bool won, bool opening, bool playing)
        {
            button.interactable = playing && closed && !opening;
            chest.sprite = closed ? _skin.Closed : _skin.Empty;
            chest.color = new Color(1, 1, 1, closed || won ? 1 : 0.74f);
            chest.rectTransform.localScale = Vector3.one * (opening || won ? 1.05f : 1);
            chest.rectTransform.anchoredPosition = new Vector2(0, opening ? 14 : 0);
            pile.gameObject.SetActive(false);
            track.SetActive(opening);
            fill.fillAmount = 0;
        }

        public void SetProgress(float progress) => fill.fillAmount = progress;

        public void Fill(Sprite icon, int amount)
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].sprite = icon;
                pieces[i].enabled = i >= pieces.Length - amount;
            }
            amountLabel.text = $"+{amount:N0}";
            pile.gameObject.SetActive(true);
        }

        public void Unbind() => button.onClick.RemoveAllListeners();
    }
}
