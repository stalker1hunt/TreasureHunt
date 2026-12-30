using UnityEngine;
using UnityEngine.UIElements;

namespace TreasureHunt
{
    public class ChestContentsView : VisualElement
    {
        private readonly Label _amount = new() { pickingMode = PickingMode.Ignore };
        private readonly VisualElement[] _pieces = new VisualElement[7];

        public ChestContentsView()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += DrawGlow;

            // Back to front, in percentages of the square chest artwork.
            AddPiece(0, 31, 44, 23, -22);
            AddPiece(1, 69, 44, 23, 22);
            AddPiece(2, 25, 52, 21, -15);
            AddPiece(3, 75, 52, 21, 15);
            AddPiece(4, 39, 51, 24, 12);
            AddPiece(5, 61, 51, 24, -12);
            AddPiece(6, 50, 41, 35, 0);
            _amount.AddToClassList("reward-amount");
            Add(_amount);
        }

        private void AddPiece(int index, float x, float y, float size, float angle)
        {
            var piece = new VisualElement { pickingMode = PickingMode.Ignore };
            piece.AddToClassList("chest-loot");
            piece.style.width = piece.style.height = Length.Percent(size);
            piece.style.left = Length.Percent(x - size / 2);
            piece.style.top = Length.Percent(y - size / 2);
            piece.style.rotate = new Rotate(Angle.Degrees(angle));
            _pieces[index] = piece;
            Add(piece);
        }

        public void Show(VisualElement chest, Sprite icon, int amount)
        {
            for (int i = 0; i < _pieces.Length; i++)
            {
                _pieces[i].style.backgroundImage = Background.FromSprite(icon);
                _pieces[i].visible = i >= _pieces.Length - amount;
            }
            _amount.text = $"+{amount:N0}";
            style.scale = new Scale(Vector3.one * 0.45f);
            chest.Add(this);
            FitChest(chest.contentRect);
            chest.RegisterCallback<GeometryChangedEvent>(OnResize);
        }

        private void OnResize(GeometryChangedEvent evt) => FitChest(evt.newRect);

        private void FitChest(Rect rect)
        {
            float size = Mathf.Min(rect.width, rect.height);
            style.width = style.height = size;
            _amount.style.fontSize = size * 0.18f;
        }

        private void DrawGlow(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            painter.fillColor = new Color(1f, 0.73f, 0.12f, 0.09f);
            Vector2 center = contentRect.center - Vector2.up * (contentRect.height * 0.08f);
            for (int i = 1; i <= 14; i++)
            {
                painter.BeginPath();
                painter.Arc(center, contentRect.width * 0.021f * i, Angle.Degrees(0), Angle.Degrees(360));
                painter.Fill();
            }
        }

        public void Hide()
        {
            if (parent == null)
                return;

            parent.UnregisterCallback<GeometryChangedEvent>(OnResize);
            RemoveFromHierarchy();
        }
    }
}
