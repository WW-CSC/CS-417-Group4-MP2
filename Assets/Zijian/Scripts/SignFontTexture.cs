using UnityEngine;

namespace Zijian
{
    // TextMesh's font atlas can be rebuilt; keep the depth-tested material bound
    // to its current texture without changing the shared material asset.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
    public sealed class SignFontTexture : MonoBehaviour
    {
        static readonly int FontAtlas = Shader.PropertyToID("_MainTex");
        TextMesh label;
        MeshRenderer meshRenderer;
        MaterialPropertyBlock properties;

        void OnEnable()
        {
            Font.textureRebuilt += OnFontTextureRebuilt;
            RefreshFontTexture();
        }

        void OnFontTextureRebuilt(Font font)
        {
            if (label != null && label.font == font) RefreshFontTexture();
        }

        public void RefreshFontTexture()
        {
            if (label == null) label = GetComponent<TextMesh>();
            if (meshRenderer == null) meshRenderer = GetComponent<MeshRenderer>();
            if (label.font == null) return;
            if (properties == null) properties = new MaterialPropertyBlock();
            meshRenderer.GetPropertyBlock(properties);
            properties.SetTexture(FontAtlas, label.font.material.mainTexture);
            meshRenderer.SetPropertyBlock(properties);
        }

        void OnDisable()
        {
            Font.textureRebuilt -= OnFontTextureRebuilt;
            if (meshRenderer != null) meshRenderer.SetPropertyBlock(null);
        }
    }
}
