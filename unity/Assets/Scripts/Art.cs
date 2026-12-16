#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace SizzleStreet.Game
{
    /// <summary>Loads the pictures in Assets/Resources/Art (drawn by art/build.mjs) and the game font.</summary>
    internal sealed class Art
    {
        private readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();

        public Art()
        {
            Font = Resources.Load<Font>("Fonts/LilitaOne-Regular");
            if (Font == null) throw new MissingReferenceException("Font not found: Resources/Fonts/LilitaOne-Regular");
        }

        public Font Font { get; }

        public Sprite Get(string name)
        {
            if (_sprites.TryGetValue(name, out var cached)) return cached;
            var texture = Resources.Load<Texture2D>("Art/" + name);
            if (texture == null) throw new MissingReferenceException("Picture not found: Resources/Art/" + name);
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, BorderOf(name));
            _sprites.Add(name, sprite);
            return sprite;
        }

        /// <summary>Edges that must not stretch when a button or panel is resized.</summary>
        private static Vector4 BorderOf(string name)
        {
            if (name.StartsWith("btn_")) return new Vector4(56, 56, 56, 56);
            if (name == "pill") return new Vector4(23, 23, 23, 23);
            return name.StartsWith("panel") ? new Vector4(64, 64, 64, 64) : Vector4.zero;
        }
    }
}
