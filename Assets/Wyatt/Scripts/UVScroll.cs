using UnityEngine;

// Texture Animation Signifier: scrolls the texture's UV offset over time.
// Use it for the furnace flame (scroll upward) or a lava / conveyor strip.
// The texture's Wrap Mode must be "Repeat" (select the texture, change it in the Inspector).
public class UVScroll : MonoBehaviour
{
    public Renderer target;
    public Vector2 speed = new Vector2(0f, 0.5f);

    [Header("Optional: speed follows a stat")]
    public Statted statSource;          // e.g. the furnace
    public string statName = "Heat";    // faster when hotter, still when cold

    Material mat;
    string prop;
    Vector2 offset;
    Stat stat;

    void Start()
    {
        mat = target.material;   // this makes a per-object copy of the material
        prop = mat.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";   // URP vs built-in

        if (statSource != null) stat = statSource.Get(statName);
    }

    void Update()
    {
        float mult = stat != null ? stat.Normalized : 1f;
        offset += speed * mult * Time.deltaTime;
        offset.x %= 1f;
        offset.y %= 1f;
        mat.SetTextureOffset(prop, offset);
    }
}
