using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace LLib.UI
{
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public class UIOutline : MonoBehaviour
    {
        private enum DirectionMode
        {
            Dir4,
            All
        }
        
        private const string ShaderName = "LLib/UIOutline";
        private const string CopyName = "__UIOutline";
        private static readonly Vector2[] Directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        [SerializeField] private Color _color = Color.white;
        [SerializeField] private DirectionMode _directionMode;
        [SerializeField, Range(0f, 8f)] private float _thickness = 1f;
        [SerializeField, Range(0.01f, 1f)] private float _alphaCutoff = 0.5f;
        [SerializeField, HideInInspector] private Shader _shader;
        
        private readonly List<Image> _copies = new();
        private readonly List<Vector2> _offsets = new();
        private Image _source;
        private UIOutlineMesh _mesh;
        private Material _mask;
        private Material _outline;
        private Material _clear;
        private bool _dirty;

        private void OnEnable()
        {
            _source = GetComponent<Image>();
            MarkDirty();
        }

        private void OnValidate()
        {
            MarkDirty();
        }

        private void LateUpdate()
        {
            if (_dirty)
            {
                Rebuild();
            }

            if (_mesh == null)
            {
                return;
            }

            _outline.SetColor("_OutlineColor", _color);

            foreach (var copy in _copies)
            {
                Sync(copy);
            }

            BuildOffsets();
            _mesh.Set(_offsets);
        }

        private void OnDisable()
        {
            foreach (var copy in _copies)
            {
                if (copy != null)
                {
                    copy.enabled = false;
                }
            }
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void MarkDirty()
        {
            _dirty = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
#endif
        }

        private void Rebuild()
        {
            Clear();
            _dirty = false;
            FindShader();

            if (_shader == null)
            {
                return;
            }

            _mask = CreateMaterial(CompareFunction.Always, StencilOp.Replace, 0);
            _outline = CreateMaterial(CompareFunction.NotEqual, StencilOp.Keep, 15);
            _clear = CreateMaterial(CompareFunction.Always, StencilOp.Zero, 0);

            Add(_mask);
            _mesh = Add(_outline).gameObject.AddComponent<UIOutlineMesh>();
            Add(_clear);
        }
        
        private void FindShader()
        {
            if (_shader != null)
            {
                return;
            }

            _shader = Shader.Find(ShaderName);

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
#endif
        }

        private Image Add(Material material)
        {
            var go = new GameObject(CopyName, typeof(RectTransform), typeof(LayoutElement));
            go.hideFlags = HideFlags.HideAndDontSave;
            go.layer = gameObject.layer;
            go.GetComponent<LayoutElement>().ignoreLayout = true;

            var rect = (RectTransform)go.transform;
            rect.SetParent(transform, false);
            rect.SetSiblingIndex(_copies.Count);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = go.AddComponent<Image>();
            image.material = material;
            image.raycastTarget = false;
            _copies.Add(image);
            return image;
        }

        private void Sync(Image target)
        {
            target.enabled = _source.enabled && _source.overrideSprite != null;
            target.rectTransform.pivot = _source.rectTransform.pivot;
            target.rectTransform.offsetMin = Vector2.zero;
            target.rectTransform.offsetMax = Vector2.zero;
            target.sprite = _source.overrideSprite;
            target.type = _source.type;
            target.preserveAspect = _source.preserveAspect;
            target.fillCenter = _source.fillCenter;
            target.fillMethod = _source.fillMethod;
            target.fillOrigin = _source.fillOrigin;
            target.fillClockwise = _source.fillClockwise;
            target.fillAmount = _source.fillAmount;
            target.pixelsPerUnitMultiplier = _source.pixelsPerUnitMultiplier;
            target.useSpriteMesh = _source.useSpriteMesh;
            target.color = _source.color;
        }

        private void BuildOffsets()
        {
            _offsets.Clear();
            int steps = Mathf.CeilToInt(_thickness);

            if (steps == 0 || _source.overrideSprite == null)
            {
                return;
            }

            Vector2 pixelSize = GetPixelSize();
            float spacing = _thickness / steps;

            if (_directionMode == DirectionMode.Dir4)
            {
                for (int i = 1; i <= steps; i++)
                {
                    foreach (var direction in Directions)
                    {
                        _offsets.Add(Vector2.Scale(direction * (spacing * i), pixelSize));
                    }
                }

                return;
            }

            for (int x = -steps; x <= steps; x++)
            {
                for (int y = -steps; y <= steps; y++)
                {
                    if (x != 0 || y != 0)
                    {
                        _offsets.Add(Vector2.Scale(new Vector2(x, y) * spacing, pixelSize));
                    }
                }
            }
        }

        private Vector2 GetPixelSize()
        {
            if (_source.type == Image.Type.Sliced || _source.type == Image.Type.Tiled)
            {
                return Vector2.one / (_source.pixelsPerUnit * _source.pixelsPerUnitMultiplier);
            }

            var sprite = _source.overrideSprite;
            var size = _source.rectTransform.rect.size;
            var pixelSize = new Vector2(size.x / sprite.rect.width, size.y / sprite.rect.height);

            if (_source.preserveAspect)
            {
                return Vector2.one * Mathf.Min(pixelSize.x, pixelSize.y);
            }

            return pixelSize;
        }

        private Material CreateMaterial(CompareFunction comp, StencilOp op, int colorMask)
        {
            var material = new Material(_shader);
            material.hideFlags = HideFlags.HideAndDontSave;
            material.SetFloat("_StencilComp", (float)comp);
            material.SetFloat("_StencilOp", (float)op);
            material.SetFloat("_ColorMask", colorMask);
            material.SetFloat("_Cutoff", _alphaCutoff);
            return material;
        }

        private void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var go = transform.GetChild(i).gameObject;

                if (go.name == CopyName && go.hideFlags == HideFlags.HideAndDontSave)
                {
                    DestroySafe(go);
                }
            }

            _copies.Clear();
            _mesh = null;
            DestroySafe(_mask);
            DestroySafe(_outline);
            DestroySafe(_clear);
        }

        private static void DestroySafe(Object target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }
    }
}