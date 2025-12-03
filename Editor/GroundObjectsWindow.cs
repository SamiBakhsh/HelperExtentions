using UnityEngine;
using UnityEditor;

namespace HelperExtentions{
    public class GroundObjectsWindow : EditorWindow{

        #region Public Fields

        #endregion

        #region Serialized Fields

        [SerializeField] private GameObject[] objects;
        [SerializeField] private float offsetAboveGround = 0f;
        [SerializeField] private bool useRendererBoundsBottom = false;
        [SerializeField] private bool alignToSurfaceNormal = false;

        #endregion

        #region Private & Protected Fields

        private Vector2 scroll;

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        private void OnGUI(){
            // Serialized wrapper for the objects array
            var so = new SerializedObject(this);
            so.Update();
            SerializedProperty objectsProp = so.FindProperty("objects");

            // Header
            EditorGUILayout.LabelField("Ground Objects", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Add objects and click 'Ground All' to raycast down and snap them to the floor.", MessageType.Info);

            // Settings block with consistent label width
            float oldLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 180f;

            offsetAboveGround = EditorGUILayout.FloatField("Offset above ground", offsetAboveGround);
            useRendererBoundsBottom = EditorGUILayout.Toggle("Use renderer bounds bottom", useRendererBoundsBottom);
            alignToSurfaceNormal = EditorGUILayout.Toggle("Align to surface normal", alignToSurfaceNormal);

            EditorGUIUtility.labelWidth = oldLabelWidth;

            EditorGUILayout.Space();

            // List controls row
            using(new EditorGUILayout.HorizontalScope()){
                if(GUILayout.Button("Use Current Selection")){
                    objects = Selection.gameObjects;
                    GUI.FocusControl(null); // clear focus to avoid weird keyboard focus issues
                }

                using(new EditorGUI.DisabledScope(objects == null || objects.Length == 0)){
                    if(GUILayout.Button("Clear List", GUILayout.Width(100))){
                        objects = System.Array.Empty<GameObject>();
                        GUI.FocusControl(null);
                    }
                }
            }

            EditorGUILayout.Space();

            // Objects list label
            EditorGUILayout.LabelField("Objects", EditorStyles.boldLabel);

            // Info when empty
            if(objects == null || objects.Length == 0){
                EditorGUILayout.HelpBox("No objects assigned. Drag GameObjects into the list or click 'Use Current Selection'.", MessageType.None);
            }

            // Scroll view ONLY for the list itself
            scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(260));
            EditorGUILayout.PropertyField(objectsProp, includeChildren: true);
            EditorGUILayout.EndScrollView();

            // Apply any changes coming from the PropertyField
            so.ApplyModifiedProperties();

            EditorGUILayout.Space();

            // Keep the button out of the scroll view so it is always visible
            using(new EditorGUI.DisabledScope(objects == null || objects.Length == 0)){
                if(GUILayout.Button("Ground All", GUILayout.Height(32))){
                    GroundAll();
                }
            }
        }

        #endregion

        #region Public Methods

        [MenuItem("Tools/Helper Extensions/Transform Manipulation/Ground Objects")]
        public static void ShowWindow(){
            var window = GetWindow<GroundObjectsWindow>("Ground Objects");
            window.minSize = new Vector2(380, 260);
        }

        #endregion

        #region Private & Protected Methods

        private void GroundAll(){
            if(objects == null || objects.Length == 0) return;

            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();

            int moved = 0;
            foreach (var go in objects){
                if(go == null) continue;

                // Determine start position and vertical reference
                Vector3 rayStart = go.transform.position;

                if(useRendererBoundsBottom){
                    // Try renderers to find a better bottom point
                    var renderers = go.GetComponentsInChildren<Renderer>();
                    if(renderers != null && renderers.Length > 0){
                        Bounds b = renderers[0].bounds;
                        foreach (var r in renderers)
                            b.Encapsulate(r.bounds);
                        rayStart = new Vector3(b.center.x, b.min.y + 0.01f, b.center.z);
                    }
                }

                if(TryRaycastDown(rayStart, out RaycastHit hit)){
                    Vector3 targetPos = go.transform.position;
                    float deltaY = hit.point.y + offsetAboveGround - (useRendererBoundsBottom ? rayStart.y : go.transform.position.y);
                    targetPos.y += deltaY;

                    Undo.RecordObject(go.transform, "Ground Object");
                    go.transform.position = targetPos;

                    if(alignToSurfaceNormal){
                        // Keep current yaw, align up axis to hit normal
                        Quaternion current = go.transform.rotation;
                        Vector3 up = current * Vector3.up;
                        Quaternion align = Quaternion.FromToRotation(up, hit.normal);
                        go.transform.rotation = align * current;
                    }

                    EditorUtility.SetDirty(go.transform);
                    moved++;
                } else{
                    Debug.LogWarning($"[GroundObjects] No ground hit below: {go.name}");
                }
            }

            Undo.CollapseUndoOperations(undoGroup);
            Debug.Log($"[GroundObjects] Grounded {moved}/{(objects?.Length ?? 0)} object(s).");
        }

        private bool TryRaycastDown(Vector3 from, out RaycastHit hit){
            // Cast straight down from 'from' up to maxRayDistance
            if(Physics.Raycast(from, Vector3.down, out hit))
                return true;

            // If origin starts below ground, try a small upward nudge then cast
            Vector3 elevated = from + Vector3.up * 2f;
            return Physics.Raycast(elevated, Vector3.down, out hit);
        }

        #endregion

        #region Event Trigger Methods

        #endregion

    }
}