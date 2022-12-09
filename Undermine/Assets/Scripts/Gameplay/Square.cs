using System;
using System.Collections;
using Undermine.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Undermine.Gameplay
{
    public class Square : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        public event Action<Square> Revealed;
        public event Action<Square> Chorded;
        public event Action<Square> Flagged;

        public Coord Coord { get; private set; }

        [SerializeField] private SpriteRenderer tileRenderer;
        [SerializeField] private SpriteRenderer iconRenderer;
        [SerializeField] private Sprite[] hiddenTiles;
        [SerializeField] private Sprite[] revealedTiles;
        [SerializeField] private Sprite[] numbers;
        [SerializeField] private Sprite kegSprite;
        [SerializeField] private Sprite bannerSprite;
        [SerializeField] private Sprite craterSprite;
        [SerializeField] private ParticleSystem explosionEffects;
        [SerializeField] private float holdToFlag = 0.4f;
        [SerializeField] private Color hoverColor = new Color(1.15f, 1.15f, 1.05f);
        [SerializeField] private Color explodedColor = new Color(1f, 0.45f, 0.35f);
        [SerializeField] private Color wrongFlagColor = new Color(1f, 0.55f, 0.45f);

        private bool revealed;
        private int variant;
        private Coroutine hold;
        private bool flaggedByHold;

        public void Init(Coord coord)
        {
            Coord = coord;
            name = $"Square {coord.X},{coord.Y}";
            variant = Mathf.Abs(coord.X * 7919 + coord.Y * 104729);
            ShowHidden();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    if (flaggedByHold) flaggedByHold = false;
                    else Revealed?.Invoke(this);
                    break;
                case PointerEventData.InputButton.Right:
                    Flagged?.Invoke(this);
                    break;
                case PointerEventData.InputButton.Middle:
                    Chorded?.Invoke(this);
                    break;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;

            flaggedByHold = false;
            CancelHold();
            hold = StartCoroutine(FlagAfterHold());
        }

        public void OnPointerUp(PointerEventData eventData) => CancelHold();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!revealed) tileRenderer.color = hoverColor;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CancelHold();
            tileRenderer.color = Color.white;
        }

        public void ShowHidden()
        {
            revealed = false;
            tileRenderer.sprite = Pick(hiddenTiles);
            iconRenderer.sprite = null;
        }

        public void ShowFlag() => iconRenderer.sprite = bannerSprite;

        public void ShowNumber(int minesAround)
        {
            Reveal();
            iconRenderer.sprite = minesAround > 0 ? numbers[minesAround - 1] : null;
        }

        public void ShowKeg()
        {
            Reveal();
            iconRenderer.sprite = kegSprite;
        }

        public void ShowWrongFlag() => tileRenderer.color = wrongFlagColor;

        public float Explode(bool triggered)
        {
            Reveal();
            iconRenderer.sprite = triggered ? craterSprite : kegSprite;
            if (triggered) tileRenderer.color = explodedColor;
            explosionEffects.Play();
            return explosionEffects.main.duration;
        }

        private void Reveal()
        {
            revealed = true;
            tileRenderer.sprite = Pick(revealedTiles);
            tileRenderer.color = Color.white;
        }

        private IEnumerator FlagAfterHold()
        {
            yield return new WaitForSecondsRealtime(holdToFlag);
            hold = null;
            flaggedByHold = true;
            Flagged?.Invoke(this);
        }

        private void CancelHold()
        {
            if (hold == null) return;
            StopCoroutine(hold);
            hold = null;
        }

        private Sprite Pick(Sprite[] sprites) => sprites[variant % sprites.Length];
    }
}
