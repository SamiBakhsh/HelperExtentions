using UnityEngine;
using UnityEditor;

namespace HelperExtentions{
    public class RandomTransformWindow : EditorWindow{

        #region Public Fields

        #endregion

        #region Serialized Fields

        [SerializeField] private GameObject[] objects;

        // Rotation options
        [SerializeField] private bool useRotX = true;
        [SerializeField] private bool useRotY = true;
        [SerializeField] private bool useRotZ = true;
        [SerializeField] private Vector2 rotXRange = new Vector2(-10f, 10f);
        [SerializeField] private Vector2 rotYRange = new Vector2(0f, 360f);
        [SerializeField] private Vector2 rotZRange = new Vector2(-10f, 10f);
        [SerializeField] private bool overwriteRotation = false;

        // Position toggles
        [SerializeField] private bool usePosX = false;
        [SerializeField] private bool usePosY = false;
        [SerializeField] private bool usePosZ = false;

        // Fixed ranges (offsets)
        [SerializeField] private Vector2 posXRange = new Vector2(-1f, 1f);
        [SerializeField] private Vector2 posYRange = new Vector2(-1f, 1f);
        [SerializeField] private Vector2 posZRange = new Vector2(-1f, 1f);

        // Bounds options per axis
        [SerializeField] private bool useBoundsX = false;
        [SerializeField] private bool useBoundsY = false;
        [SerializeField] private bool useBoundsZ = false;

        [SerializeField] private float boundsPaddingX = 0.1f; // 0-1
        [SerializeField] private float boundsPaddingY = 0.1f;
        [SerializeField] private float boundsPaddingZ = 0.1f;

        #endregion

        #region Private & Protected Fields

        private Vector2 scroll;

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        private void OnGUI(){
            // Header
            EditorGUILayout.LabelField("Random Transform", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Set random rotation and/or position offsets.\n" + "- Rotation uses degrees.\n" + "- Position offsets are added to local position.\n" + "- For position axes, you can use fixed ranges or mesh bounds with padding.", MessageType.Info);

            EditorGUILayout.Space();

            // SETTINGS BLOCK
            using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox)){
                float oldLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = 150f;

                overwriteRotation = EditorGUILayout.Toggle("Overwrite local rotation", overwriteRotation);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Rotation (degrees)", EditorStyles.boldLabel);
                DrawAxisRotation("X", ref useRotX, ref rotXRange);
                DrawAxisRotation("Y", ref useRotY, ref rotYRange);
                DrawAxisRotation("Z", ref useRotZ, ref rotZRange);

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Position offsets (local space)", EditorStyles.boldLabel);
                EditorGUILayout.HelpBox("If 'Use bounds' is on for an axis, the offset range is taken from the object's mesh bounds " + "on that axis, reduced by padding (0 = full bounds, 1 = center only).", MessageType.None);

                DrawAxisPosition("X", ref usePosX, ref posXRange, ref useBoundsX, ref boundsPaddingX);
                DrawAxisPosition("Y", ref usePosY, ref posYRange, ref useBoundsY, ref boundsPaddingY);
                DrawAxisPosition("Z", ref usePosZ, ref posZRange, ref useBoundsZ, ref boundsPaddingZ);

                EditorGUIUtility.labelWidth = oldLabelWidth;
            }

            EditorGUILayout.Space();

            // TARGET OBJECTS BLOCK
            using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox)){
                EditorGUILayout.LabelField("Target Objects", EditorStyles.boldLabel);

                using(new EditorGUILayout.HorizontalScope()){
                    if(GUILayout.Button("Use Current Selection")){
                        objects = Selection.gameObjects;
                        GUI.FocusControl(null);
                    }

                    using(new EditorGUI.DisabledScope(objects == null || objects.Length == 0)){
                        if(GUILayout.Button("Clear List", GUILayout.Width(90))){
                            objects = System.Array.Empty<GameObject>();
                            GUI.FocusControl(null);
                        }
                    }
                }

                EditorGUILayout.Space();

                // Objects list label
                EditorGUILayout.LabelField("Objects", EditorStyles.miniBoldLabel);

                // Scroll view ONLY for the list itself
                scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(150));

                if(objects == null || objects.Length == 0){
                    EditorGUILayout.HelpBox("No objects assigned. Drag GameObjects here or click 'Use Current Selection'.", MessageType.None);
                }

                // Serialized list field
                SerializedObject so = new SerializedObject(this);
                SerializedProperty arr = so.FindProperty("objects");
                EditorGUILayout.PropertyField(arr, includeChildren: true);
                so.ApplyModifiedProperties();

                EditorGUILayout.EndScrollView();
            }

            EditorGUILayout.Space();

            // MAIN ACTION BUTTON
            bool hasObjects = objects != null && objects.Length > 0;
            bool anyAction = AnyActionEnabled();

            using(new EditorGUI.DisabledScope(!hasObjects || !anyAction)){
                if(GUILayout.Button("Apply Random Transform", GUILayout.Height(32))){
                    ApplyRandomTransform();
                }
            }

            // Optional hint when disabled
            if(!hasObjects){
                EditorGUILayout.HelpBox("Assign at least one GameObject in the list to apply random transforms.", MessageType.Info);
            } else if(!anyAction){
                EditorGUILayout.HelpBox("Enable at least one rotation or position axis to apply.", MessageType.Info);
            }
        }

        #endregion

        #region Public Methods

        [MenuItem("Tools/Helper Extensions/Transform Manipulation/Random Transform")]
        public static void ShowWindow(){
            var window = GetWindow<RandomTransformWindow>("Random Transform");
            window.minSize = new Vector2(420, 320);
        }

        #endregion

        #region Private & Protected Methods

        private void DrawAxisRotation(string axis, ref bool useAxis, ref Vector2 range){
            EditorGUILayout.BeginHorizontal();
            useAxis = EditorGUILayout.ToggleLeft($"Rotate {axis}", useAxis, GUILayout.Width(90));
            using(new EditorGUI.DisabledScope(!useAxis)){
                range.x = EditorGUILayout.FloatField($"Min {axis}", range.x);
                range.y = EditorGUILayout.FloatField($"Max {axis}", range.y);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawAxisPosition(string axis, ref bool useAxis, ref Vector2 fixedRange, ref bool useBounds, ref float padding){
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            useAxis = EditorGUILayout.ToggleLeft($"Offset {axis}", useAxis, GUILayout.Width(90));

            using(new EditorGUI.DisabledScope(!useAxis)){
                useBounds = EditorGUILayout.ToggleLeft("Use bounds", useBounds, GUILayout.Width(100));
            }

            EditorGUILayout.EndHorizontal();

            using(new EditorGUI.DisabledScope(!useAxis)){
                if(useBounds){
                    padding = Mathf.Clamp01(EditorGUILayout.Slider($"Padding {axis}", padding, 0f, 1f));
                    EditorGUILayout.LabelField("Offset taken from mesh bounds on this axis (after padding).");
                } else{
                    fixedRange.x = EditorGUILayout.FloatField($"Min {axis}", fixedRange.x);
                    fixedRange.y = EditorGUILayout.FloatField($"Max {axis}", fixedRange.y);
                }
            }

            EditorGUILayout.EndVertical();
        }

        private bool AnyRotationEnabled() => useRotX || useRotY || useRotZ;
        private bool AnyPositionEnabled() => usePosX || usePosY || usePosZ;
        private bool AnyActionEnabled() => AnyRotationEnabled() || AnyPositionEnabled();

        private void ApplyRandomTransform(){
            if(objects == null || objects.Length == 0) return;

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            int affected = 0;
            foreach (var go in objects){
                if(go == null) continue;

                Transform t = go.transform;
                Undo.RecordObject(t, "Random Transform");

                // Rotation
                if(AnyRotationEnabled()){
                    float rx = useRotX ? Random.Range(rotXRange.x, rotXRange.y) : 0f;
                    float ry = useRotY ? Random.Range(rotYRange.x, rotYRange.y) : 0f;
                    float rz = useRotZ ? Random.Range(rotZRange.x, rotZRange.y) : 0f;

                    Quaternion randomRot = Quaternion.Euler(rx, ry, rz);
                    t.localRotation = overwriteRotation ? randomRot : t.localRotation * randomRot;
                }

                // Position (offsets)
                if(AnyPositionEnabled()){
                    Vector3 pos = t.localPosition;

                    if(usePosX)
                        pos.x += GetRandomOffset(go, Axis.X);
                    if(usePosY)
                        pos.y += GetRandomOffset(go, Axis.Y);
                    if(usePosZ)
                        pos.z += GetRandomOffset(go, Axis.Z);

                    t.localPosition = pos;
                }

                EditorUtility.SetDirty(t);
                affected++;
            }

            Undo.CollapseUndoOperations(undoGroup);
            Debug.Log($"[RandomTransform] Applied to {affected}/{objects.Length} objects.");
        }

        private enum Axis{
            X,
            Y,
            Z
        }

        private float GetRandomOffset(GameObject go, Axis axis){
            bool useBounds = axis switch
            {
                Axis.X => useBoundsX,
                Axis.Y => useBoundsY,
                Axis.Z => useBoundsZ,
                _ => false
            };

            if(!useBounds){
                Vector2 range = axis switch
                {
                    Axis.X => posXRange,
                    Axis.Y => posYRange,
                    Axis.Z => posZRange,
                    _ => Vector2.zero
                };
                return Random.Range(range.x, range.y);
            }

            // Use mesh bounds as range around 0 with padding
            Bounds b = GetObjectBounds(go);
            if(b.size == Vector3.zero)
                return 0f;

            float halfSize = axis switch
            {
                Axis.X => b.size.x * 0.5f,
                Axis.Y => b.size.y * 0.5f,
                Axis.Z => b.size.z * 0.5f,
                _ => 0f
            };

            float padding = axis switch
            {
                Axis.X => boundsPaddingX,
                Axis.Y => boundsPaddingY,
                Axis.Z => boundsPaddingZ,
                _ => 0f
            };

            // Shrink toward center by padding
            float effectiveHalf = halfSize * (1f - padding);
            if(effectiveHalf <= 0f) return 0f;

            // Offset is symmetric around 0
            return Random.Range(-effectiveHalf, effectiveHalf);
        }

        private Bounds GetObjectBounds(GameObject go){
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
            if(renderers.Length == 0)
                return new Bounds(Vector3.zero, Vector3.zero);

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            // Convert world-space bounds to local-relative size only
            // (center is irrelevant because offset is symmetric around 0)
            return bounds;
        }

        #endregion

        #region Event Trigger Methods

        #endregion

    }
}