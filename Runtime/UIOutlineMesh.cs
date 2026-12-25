using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLib.UI
{
    public class UIOutlineMesh : BaseMeshEffect
    {
        private readonly List<UIVertex> _input = new();
        private readonly List<UIVertex> _output = new();
        private readonly List<Vector2> _offsets = new();

        public void Set(List<Vector2> offsets)
        {
            bool isSame = _offsets.Count == offsets.Count;

            for (int i = 0; isSame && i < offsets.Count; i++)
            {
                isSame = _offsets[i] == offsets[i];
            }

            if (isSame)
            {
                return;
            }

            _offsets.Clear();
            _offsets.AddRange(offsets);
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vertexHelper)
        {
            _input.Clear();
            _output.Clear();
            vertexHelper.GetUIVertexStream(_input);

            foreach (var offset in _offsets)
            {
                foreach (var vertex in _input)
                {
                    var copy = vertex;
                    copy.position += (Vector3)offset;
                    _output.Add(copy);
                }
            }

            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(_output);
        }
    }
}