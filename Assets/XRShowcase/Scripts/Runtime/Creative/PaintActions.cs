using UnityEngine;
using UnityEngine.UI;

namespace XRShowcase
{
    /// <summary>
    /// Instance wrapper around the static <see cref="PaintBrush"/> settings so UnityEvents/UI can call them,
    /// plus colour swatch handling (each swatch is a PokeButton whose cap colour is the paint colour).
    /// </summary>
    public class PaintActions : MonoBehaviour
    {
        public Slider widthSlider;
        public Button undoButton;
        public Button clearButton;
        public PokeButton[] swatches;

        void Start()
        {
            widthSlider?.onValueChanged.AddListener(PaintBrush.SetWidth01);
            undoButton?.onClick.AddListener(PaintBrush.Undo);
            clearButton?.onClick.AddListener(PaintBrush.ClearAll);
            if (swatches == null)
                return;
            foreach (var s in swatches)
            {
                var color = s.offColor;
                s.onPressed.AddListener(() => PaintBrush.SetColor(color));
            }
        }

        public void Undo() => PaintBrush.Undo();
        public void Clear() => PaintBrush.ClearAll();
    }
}
