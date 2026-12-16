#nullable enable
using System;
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Small helpers that build Unity UI from code. Positions are in a 1920x1080 space, measured from the parent's centre.</summary>
    internal sealed class Ui
    {
        public static readonly Color Ink = new Color32(0x3b, 0x1f, 0x1a, 0xff);

        public Ui(Art art) => Art = art;

        public Art Art { get; }

        public RectTransform Group(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        public RectTransform Fill(Transform parent, string name)
        {
            var rect = Group(parent, name, 0, 0, 0, 0);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            return rect;
        }

        public Image Picture(Transform parent, string sprite, float x, float y, float width, float height)
        {
            var image = Group(parent, sprite, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = Art.Get(sprite);
            image.type = image.sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            image.preserveAspect = image.type == Image.Type.Simple;
            image.raycastTarget = false;
            return image;
        }

        public Image Block(Transform parent, string name, float x, float y, float width, float height, Color color)
        {
            var image = Group(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>A bar with round ends, in any colour.</summary>
        public Image Pill(Transform parent, string name, float x, float y, float width, float height, Color color)
        {
            var image = Picture(parent, "pill", x, y, width, height);
            image.name = name;
            image.color = color;
            return image;
        }

        public Text Label(Transform parent, string text, float x, float y, float width, float height, int size, Color color, bool outlined = false)
        {
            var label = Group(parent, "Label", x, y, width, height).gameObject.AddComponent<Text>();
            label.font = Art.Font;
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = size;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color;
            label.text = text;
            label.raycastTarget = false;
            if (outlined)
            {
                var outline = label.gameObject.AddComponent<Outline>();
                outline.effectColor = Ink;
                outline.effectDistance = new Vector2(3, -3);
            }
            return label;
        }

        /// <summary>Makes a picture tappable. It shrinks slightly while pressed.</summary>
        public void MakeButton(Graphic target, Action onTap)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            button.onClick.AddListener(() => onTap());
            target.gameObject.AddComponent<PressEffect>();
        }

        public Image TextButton(Transform parent, string sprite, string text, float x, float y, float width, float height, int size, Action onTap, out Text label)
        {
            var image = Picture(parent, sprite, x, y, width, height);
            label = Label(image.transform, text, 0, 6, width - 60, height - 30, size, Color.white, outlined: true);
            MakeButton(image, onTap);
            return image;
        }
    }
}
