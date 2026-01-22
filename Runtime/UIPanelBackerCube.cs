using UnityEngine;
using UnityEngine.UI;

namespace HelperExtensions
{
/// <summary>
/// Adds a 3D cube behind a UI Panel (RectTransform + Image) to visually simulate thickness
/// and depth for flat UI elements in world space canvas.
///
/// <para>
/// The cube automatically matches the panel's width and height, applies a configurable
/// thickness along local Z, and stays positioned just behind the UI element. It also
/// optionally synchronizes its color and alpha with the panel's <see cref="Image"/> component,
/// and exposes simple material controls for metallic and specular appearance.
/// </para>
///
/// <para>
/// This component works in both Edit Mode and Play Mode and continuously keeps the cube
/// synchronized with layout and color changes.
/// </para>
///
/// <example>
/// Example usage:
/// <code>
/// // Attach this component to any UI Panel that has:
/// // - RectTransform
/// // - Image
///
/// // Then adjust in Inspector:
/// // Thickness Z: 0.02
/// // Back Gap: 0.001
/// // Match Image Alpha: true
///
/// // The script will automatically create a hidden child cube
/// // that follows the panel's size and color.
/// </code>
/// </example>
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
public class UIPanelBackerCube : MonoBehaviour
{
    #region Public Fields
    // None
    #endregion

    #region Serialized Fields

    [Header("Depth (meters)")]
    [Tooltip("How thick the cube should be in local Z (meters).")]
    [SerializeField] private float thicknessZ = 0.02f;

    [Tooltip("Extra gap so the cube sits just behind the panel (meters). Positive Z = behind.")]
    [SerializeField] private float backGap = 0.001f;

    [Header("Material Controls")]
    [Tooltip("Optional: override material for the cube.")]
    [SerializeField] private Material cubeMaterialOverride;

    [Tooltip("Apply the UI Image color alpha to the cube (requires transparent-capable shader).")]
    [SerializeField] private bool matchImageAlpha = false;

    [Space]
    [Tooltip("Metallic [0..1] (Standard/URP: _Metallic)")]
    [Range(0f, 1f)] [SerializeField] private float metallic = 0f;

    [Tooltip("Specular/Glossiness proxy [0..1]. Mapped to _Smoothness/_Glossiness or _SpecColor intensity if present.")]
    [Range(0f, 1f)] [SerializeField] private float specular = 0.5f;

    [Header("Child Settings")]
    [Tooltip("Child name used to find/reuse the cube.")]
    [SerializeField] private string cubeChildName = "_PanelThicknessCube";

    #endregion

    #region Private & Protected Fields

    private RectTransform rect;
    private Image image;
    private GameObject cubeGO;
    private MeshRenderer cubeRenderer;

    private Vector2 lastRectSize;
    private float lastThickness;
    private float lastGap;
    private Color lastColor;
    private float lastMetallic;
    private float lastSpecular;

    #endregion

    #region Unity Methods

    /// <summary>
    /// Called when the component becomes enabled and active.
    /// Caches required components, ensures the backing cube exists,
    /// and synchronizes all visual properties.
    /// </summary>
    private void OnEnable()
    {
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();
        EnsureCube();
        SyncAll();
    }
    
    #if UNITY_EDITOR

    /// <summary>
    /// Called in the editor when a serialized field is changed.
    /// Clamps values to valid ranges and re-synchronizes the cube.
    /// </summary>
    private void OnValidate()
    {
        thicknessZ = Mathf.Max(0f, thicknessZ);
        backGap = Mathf.Max(0f, backGap);
        EnsureCube();
        SyncAll();
    }

    /// <summary>
    /// Called every frame. In Edit Mode, this keeps the cube synchronized
    /// with layout and inspector changes.
    /// </summary>
    private void Update()
    {
        if (!Application.isPlaying)
            SyncAll();
    }
    #endif
    

    /// <summary>
    /// Called by Unity when the RectTransform dimensions change.
    /// Updates only transform-related properties for efficiency.
    /// </summary>
    private void OnRectTransformDimensionsChange()
    {
        SyncTransformOnly();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Forces a full resynchronization of the backing cube.
    /// Useful when changes are made through code at runtime.
    /// </summary>
    public void ForceResync()
    {
        EnsureCube();
        SyncAll();
    }

    #endregion

    #region Private & Protected Methods

    /// <summary>
    /// Ensures that a cube child object exists, has required components,
    /// and is assigned a valid material.
    /// </summary>
    private void EnsureCube()
    {
        if (cubeGO != null && cubeRenderer != null) return;

        Transform existing = transform.Find(cubeChildName);
        if (existing != null)
        {
            cubeGO = existing.gameObject;
            cubeRenderer = cubeGO.GetComponent<MeshRenderer>();
            if (cubeRenderer == null)
                cubeRenderer = cubeGO.AddComponent<MeshRenderer>();

            if (cubeGO.GetComponent<MeshFilter>() == null)
            {
                var mf = cubeGO.AddComponent<MeshFilter>();
                mf.sharedMesh = PrimitiveCubeMesh();
            }
        }
        else
        {
            GameObject created = GameObject.CreatePrimitive(PrimitiveType.Cube);
            created.name = cubeChildName;
            created.transform.SetParent(transform, false);
            created.layer = gameObject.layer;

            var col = created.GetComponent<Collider>();
            if (col) DestroyImmediate(col);

            cubeRenderer = created.GetComponent<MeshRenderer>();
            cubeGO = created;

            cubeGO.transform.localPosition = Vector3.zero;
            cubeGO.transform.localRotation = Quaternion.identity;
            cubeGO.transform.localScale = Vector3.one;
        }

        if (cubeMaterialOverride != null)
        {
            cubeRenderer.sharedMaterial = cubeMaterialOverride;
        }
        else if (cubeRenderer.sharedMaterial == null)
        {
            cubeRenderer.sharedMaterial = CreateDefaultMaterial();
        }
    }

    /// <summary>
    /// Synchronizes transform, color, and material settings between
    /// the UI panel and the backing cube.
    /// </summary>
    private void SyncAll()
    {
        if (!rect || !image || !cubeGO || !cubeRenderer) return;

        Vector2 size = rect.rect.size;
        if (size != lastRectSize || !Mathf.Approximately(thicknessZ, lastThickness) || !Mathf.Approximately(backGap, lastGap))
        {
            Vector3 s = new Vector3(Mathf.Max(size.x, 1e-6f),
                                    Mathf.Max(size.y, 1e-6f),
                                    Mathf.Max(thicknessZ, 1e-6f));
            cubeGO.transform.localScale = s;

            float z = (thicknessZ * 0.5f + backGap);
            cubeGO.transform.localPosition = new Vector3(0f, 0f, z);
            cubeGO.transform.localRotation = Quaternion.identity;

            lastRectSize = size;
            lastThickness = thicknessZ;
            lastGap = backGap;
        }

        if (image.color != lastColor)
        {
            ApplyColorToCube(image.color);
            lastColor = image.color;
        }

        if (!Mathf.Approximately(metallic, lastMetallic) || !Mathf.Approximately(specular, lastSpecular))
        {
            ApplyMaterialControls(cubeRenderer.sharedMaterial);
            lastMetallic = metallic;
            lastSpecular = specular;
        }
    }

    /// <summary>
    /// Updates only scale and position of the cube to match the panel size and depth settings.
    /// </summary>
    private void SyncTransformOnly()
    {
        if (!rect || !cubeGO) return;
        Vector2 size = rect.rect.size;

        if (size != lastRectSize || !Mathf.Approximately(thicknessZ, lastThickness) || !Mathf.Approximately(backGap, lastGap))
        {
            Vector3 s = new Vector3(Mathf.Max(size.x, 1e-6f),
                                    Mathf.Max(size.y, 1e-6f),
                                    Mathf.Max(thicknessZ, 1e-6f));
            cubeGO.transform.localScale = s;

            float z = (thicknessZ * 0.5f + backGap);
            cubeGO.transform.localPosition = new Vector3(0f, 0f, z);
            cubeGO.transform.localRotation = Quaternion.identity;

            lastRectSize = size;
            lastThickness = thicknessZ;
            lastGap = backGap;
        }
    }

    /// <summary>
    /// Applies UI image color to the cube material and optionally matches alpha.
    /// </summary>
    /// <param name="imgColor">Color taken from the UI Image component.</param>
    private void ApplyColorToCube(Color imgColor)
    {
        var mat = cubeRenderer.sharedMaterial;

        if (cubeMaterialOverride != null && mat != cubeMaterialOverride)
        {
            cubeRenderer.sharedMaterial = cubeMaterialOverride;
            mat = cubeRenderer.sharedMaterial;
        }
        if (mat == null)
        {
            cubeRenderer.sharedMaterial = CreateDefaultMaterial();
            mat = cubeRenderer.sharedMaterial;
        }

        Color c = imgColor;
        if (!matchImageAlpha) c.a = 1f;

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
        if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);

        ApplyMaterialControls(mat);
    }

    /// <summary>
    /// Applies metallic and specular proxy values to the cube material,
    /// mapping to supported shader properties when available.
    /// </summary>
    /// <param name="mat">Material to modify.</param>
    private void ApplyMaterialControls(Material mat)
    {
        if (mat == null) return;

        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", specular);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", specular);

        if (mat.HasProperty("_SpecColor"))
        {
            var sc = mat.GetColor("_SpecColor");
            float v = Mathf.Clamp01(specular);
            mat.SetColor("_SpecColor", new Color(v, v, v, sc.a));
        }
        if (mat.HasProperty("_SpecularIntensity"))
        {
            mat.SetFloat("_SpecularIntensity", Mathf.Clamp01(specular));
        }
    }

    /// <summary>
    /// Creates a default material depending on the active render pipeline.
    /// Prefers URP Lit, then Unlit Color, and finally Standard.
    /// </summary>
    /// <returns>A newly created fallback material.</returns>
    private Material CreateDefaultMaterial()
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s != null) return new Material(s) { name = "UIPanelCubeMat (URP Lit)" };

        s = Shader.Find("Unlit/Color");
        if (s != null) return new Material(s) { name = "UIPanelCubeMat (Unlit Color)" };

        s = Shader.Find("Standard");
        return new Material(s) { name = "UIPanelCubeMat (Standard)" };
    }

    /// <summary>
    /// Retrieves the shared mesh used by Unity's built-in cube primitive.
    /// </summary>
    /// <returns>The cube primitive mesh.</returns>
    private Mesh PrimitiveCubeMesh()
    {
        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var mesh = temp.GetComponent<MeshFilter>().sharedMesh;
        DestroyImmediate(temp);
        return mesh;
    }

    #endregion
}


}
