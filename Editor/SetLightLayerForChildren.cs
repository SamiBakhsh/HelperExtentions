using UnityEngine;
using UnityEditor;

namespace HelperExtentions{
    public class SetLightLayerForChildren : EditorWindow{

    #region Public Fields

// Root object to search under
    public GameObject rootObject;

    #endregion

    #region Serialized Fields

    #endregion

    #region Private & Protected Fields

// Backing int for the mask field (we convert to uint when applying)
    private int renderingLayerMaskInt = 1 << 1; // Default: Light Layer 1

// Names for up to 32 light layers (labelled like in the dropdown)
    private readonly string[] lightLayerNames = new string[8] {"Default", "Light Layer 1", "Light Layer 2", "Light Layer 3", "Light Layer 4", "Light Layer 5", "Light Layer 6", "Light Layer 7"};

    #endregion

    #region Constructors

    #endregion

    #region Unity Methods

    private void OnGUI(){
        EditorGUILayout.LabelField("Set MeshRenderers' Rendering Layer Mask", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        rootObject = (GameObject) EditorGUILayout.ObjectField("Root Object", rootObject, typeof(GameObject), true);

        // Multi-select mask field similar to the one on MeshRenderer
        renderingLayerMaskInt = EditorGUILayout.MaskField("Rendering Layer Mask", renderingLayerMaskInt, lightLayerNames);

        EditorGUILayout.HelpBox("The selected mask will be applied to the 'Rendering Layer Mask' of all " + "MeshRenderers under the root object.", MessageType.Info);

        EditorGUILayout.Space();

        GUI.enabled = rootObject != null;

        if(GUILayout.Button("Apply Mask To All MeshRenderers")){
            ApplyRenderingLayerMaskToChildren();
        }

        GUI.enabled = true;
    }

    private void ApplyRenderingLayerMaskToChildren(){
        if(rootObject == null){
            Debug.LogWarning("No root object assigned.");
            return;
        }

        MeshRenderer[] renderers = rootObject.GetComponentsInChildren<MeshRenderer>(true);

        uint mask = (uint) renderingLayerMaskInt;

        Undo.RecordObjects(renderers, "Set Rendering Layer Mask For Children");

        int count = 0;
        foreach (MeshRenderer mr in renderers){
            if(mr == null)
                continue;

            mr.renderingLayerMask = mask;
            EditorUtility.SetDirty(mr);
            count++;
        }

        Debug.Log($"Applied rendering layer mask 0x{mask:X} to {count} MeshRenderer(s) under '{rootObject.name}'.");
    }

    #endregion

    #region Public Methods

    [MenuItem("Tools/Set Children Rendering Layer Mask")]
    public static void ShowWindow(){
        GetWindow<SetLightLayerForChildren>("Rendering Layer Mask");
    }

    #endregion

    #region Private & Protected Methods

    #endregion

    #region Event Trigger Methods

    #endregion

}
}