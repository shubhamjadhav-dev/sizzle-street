#nullable enable
using UnityEngine;
using UnityEngine.UI;

namespace SizzleStreet.Game
{
    /// <summary>Makes a flat picture lean towards the middle of the counter, so the counter seems to get narrower further away.</summary>
    internal sealed class Lean : BaseMeshEffect
    {
        /// <summary>How much narrower things get per unit further away.</summary>
        private const float Depth = 0.00026f;

        private float _centre;
        private bool _narrow;

        /// <param name="centre">How far right of the middle of the counter the picture is.</param>
        /// <param name="narrow">The picture also gets narrower itself. Only for plain pictures; a drawing would bend.</param>
        public static void Add(Graphic picture, float centre, bool narrow = false)
        {
            var lean = picture.gameObject.AddComponent<Lean>();
            lean._centre = centre;
            lean._narrow = narrow;
            picture.SetVerticesDirty();
        }

        /// <summary>Where something this far from the middle ends up, at this height on the counter.</summary>
        public static float At(float x, float y) => x * (1 - Depth * y);

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive()) return;
            var vertex = new UIVertex();
            for (var i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                var at = vertex.position;
                var from = _centre + (_narrow ? at.x : 0);
                at.x += At(from, at.y) - from;
                vertex.position = at;
                mesh.SetUIVertex(vertex, i);
            }
        }
    }
}
