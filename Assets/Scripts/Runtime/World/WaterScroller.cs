using UnityEngine;

namespace ChronoCoalition.Runtime
{
    public class WaterScroller : MonoBehaviour
    {
        public Renderer TargetRenderer;
        public Vector2 ScrollSpeed = new Vector2(0.0f, -0.18f);
        public string TexturePropertyName = "_BaseMap";

        private Material _runtimeMaterial;
        private Vector2 _offset;
        private bool _hasBaseMap;
        private bool _hasMainTex;

        private void Awake()
        {
            if (TargetRenderer == null)
            {
                TargetRenderer = GetComponent<Renderer>();
            }

            if (TargetRenderer != null)
            {
                _runtimeMaterial = TargetRenderer.material;
                if (_runtimeMaterial != null)
                {
                    _hasBaseMap = _runtimeMaterial.HasProperty(TexturePropertyName);
                    _hasMainTex = _runtimeMaterial.HasProperty("_MainTex");
                }
            }
        }

        private void Update()
        {
            if (_runtimeMaterial == null)
            {
                return;
            }

            _offset += ScrollSpeed * Time.deltaTime;
            _offset.x = Mathf.Repeat(_offset.x, 1f);
            _offset.y = Mathf.Repeat(_offset.y, 1f);

            if (_hasBaseMap)
            {
                _runtimeMaterial.SetTextureOffset(TexturePropertyName, _offset);
            }
            else if (_hasMainTex)
            {
                _runtimeMaterial.SetTextureOffset("_MainTex", _offset);
            }
        }

        private void OnDestroy()
        {
            if (_runtimeMaterial != null)
            {
                Destroy(_runtimeMaterial);
                _runtimeMaterial = null;
            }
        }
    }
}
