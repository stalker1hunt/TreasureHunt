using System;
using UnityEngine.UIElements;

namespace TreasureHunt
{
    public class ChestView
    {
        private readonly ChestSkin _skin;
        private readonly Button _button = new();
        private readonly VisualElement _image = new();
        private readonly VisualElement _fill = new();
        private readonly Action _click;

        public VisualElement Image => _image;
        public float Progress { set => _fill.style.width = Length.Percent(100 * value); }

        public ChestView(VisualElement row, ChestSkin skin, int index, int columns, Action<int> select)
        {
            _skin = skin;
            _click = () => select(index);
            _button.clicked += _click;
            _button.AddToClassList("chest");
            _button.style.width = Length.Percent(100f / columns);
            row.Add(_button);

            var shadow = new VisualElement();
            shadow.AddToClassList("shadow");
            _button.Add(shadow);
            _image.AddToClassList("chest-image");
            _button.Add(_image);

            var track = new VisualElement();
            track.AddToClassList("track");
            _fill.AddToClassList("progress-fill");
            track.Add(_fill);
            _button.Add(track);
        }

        public void Show(ChestState state, bool opening, bool playing)
        {
            _image.style.backgroundImage = Background.FromSprite(state == ChestState.Closed ? _skin.Closed : _skin.Empty);
            _button.SetEnabled(playing && state == ChestState.Closed && !opening);
            _button.EnableInClassList("empty", state == ChestState.Empty);
            _button.EnableInClassList("winner", state == ChestState.Treasure);
            _button.EnableInClassList("opening", opening);
            Progress = 0;
        }

        public void Unbind() => _button.clicked -= _click;
    }
}
