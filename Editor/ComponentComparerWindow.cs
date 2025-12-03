using UnityEditor;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Object = UnityEngine.Object;

namespace HelperExtensions{
    public class ComponentComparerWindow : EditorWindow{
        private GameObject gameObject1;
        private GameObject gameObject2;
        private Vector2 scrollPosition;
        private Dictionary<string, ComparisonResult> comparisonResults = new Dictionary<string, ComparisonResult>();
        private bool hasCompared;

        [MenuItem("Tools/Helper Extensions/Component Comparer")]
        public static void ShowWindow(){
            GetWindow<ComponentComparerWindow>("Component Comparer");
        }

        private void OnGUI(){
            GUILayout.Label("Compare Components Between GameObjects", EditorStyles.boldLabel);

            // Input section
            using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox)){
                gameObject1 = (GameObject) EditorGUILayout.ObjectField("GameObject 1", gameObject1, typeof(GameObject), true);
                gameObject2 = (GameObject) EditorGUILayout.ObjectField("GameObject 2", gameObject2, typeof(GameObject), true);

                using(new EditorGUI.DisabledScope(gameObject1 == null || gameObject2 == null)){
                    if(GUILayout.Button("Compare Components", GUILayout.Height(24))){
                        CompareGameObjects();
                        hasCompared = true;
                        GUI.FocusControl(null);
                    }
                }
            }

            GUILayout.Space(10);

            // Initial hint before any comparison
            if(!hasCompared){
                EditorGUILayout.HelpBox("Assign two GameObjects and click 'Compare Components' to see differences.", MessageType.Info);
                return;
            }

            // No differences
            if(comparisonResults == null || comparisonResults.Count == 0){
                GUIStyle greenStyle = new GUIStyle(EditorStyles.boldLabel);
                greenStyle.normal.textColor = Color.green;
                GUILayout.Label("Object fields are identical", greenStyle);
                return;
            }

            // Prepare styles once per frame (not per line)
            GUIStyle redStyle = new GUIStyle(EditorStyles.label);
            redStyle.normal.textColor = Color.red;

            GUIStyle yellowStyle = new GUIStyle(EditorStyles.label);
            yellowStyle.normal.textColor = Color.yellow;

            GUIStyle grayMini = new GUIStyle(EditorStyles.centeredGreyMiniLabel);

            GUILayout.Label("Comparison Results", EditorStyles.boldLabel);

            // Scroll area for results – button and inputs stay visible above
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandHeight(true));

            foreach (var result in comparisonResults){
                using(new EditorGUILayout.VerticalScope(EditorStyles.helpBox)){
                    EditorGUILayout.LabelField($"Component: {result.Key}", EditorStyles.boldLabel);

                    foreach (var fieldResult in result.Value.fieldResults){
                        using(new EditorGUILayout.VerticalScope()){
                            // Header line for the field
                            using(new EditorGUILayout.HorizontalScope(EditorStyles.helpBox)){
                                EditorGUILayout.LabelField($"{fieldResult.Key}:", GUILayout.Width(150));
                                EditorGUILayout.LabelField("is Different", redStyle);
                            }

                            GUILayout.Space(2);

                            using(new EditorGUILayout.HorizontalScope()){
                                GUILayout.Space(15);
                                using(new EditorGUILayout.VerticalScope()){
                                    int lineIndex = 0;

                                    foreach (string line in fieldResult.Value.descriptionLines){
                                        using(new EditorGUILayout.HorizontalScope()){
                                            bool highlightAsRefDiff = fieldResult.Value.sameNameDiffRefForCollection.Contains(lineIndex) || fieldResult.Value.sameNameDiffRefForCollection.Contains(lineIndex + 1);

                                            if(line.Contains("ObjectA: ")){
                                                EditorGUILayout.LabelField("ObjectA: ", grayMini, GUILayout.Width(55));
                                                string text = line.Replace("ObjectA: ", string.Empty);
                                                EditorGUILayout.LabelField(text, highlightAsRefDiff ? yellowStyle : EditorStyles.label);
                                            } else if(line.Contains("ObjectB: ")){
                                                EditorGUILayout.LabelField("ObjectB: ", grayMini, GUILayout.Width(55));
                                                string text = line.Replace("ObjectB: ", string.Empty);
                                                EditorGUILayout.LabelField(text, highlightAsRefDiff ? yellowStyle : EditorStyles.label);
                                            } else{
                                                EditorGUILayout.LabelField(line);
                                            }
                                        }

                                        lineIndex++;
                                    }
                                }
                            }
                        }

                        GUILayout.Space(5);
                    }
                }

                GUILayout.Space(10);
            }

            EditorGUILayout.EndScrollView();
        }


        private void CompareGameObjects(){
            comparisonResults.Clear();

            if(gameObject1 == null || gameObject2 == null){
                Debug.LogError("Both GameObjects must be assigned!");
                return;
            }

            Component[] components1 = gameObject1.GetComponents<Component>();
            Component[] components2 = gameObject2.GetComponents<Component>();

            Dictionary<Type, Component> typeToComponent2 = new Dictionary<Type, Component>();
            foreach (Component comp in components2){
                typeToComponent2[comp.GetType()] = comp;
            }

            foreach (Component comp1 in components1){
                Type compType = comp1.GetType();
                if(typeToComponent2.TryGetValue(compType, out Component comp2)){
                    CompareComponents(comp1, comp2);
                }
            }
        }

        private void CompareComponents(Component comp1, Component comp2){
            Type type = comp1.GetType();
            ComparisonResult result = new ComparisonResult();
            List<MemberInfo> members = new List<MemberInfo>();

            // Get all fields and properties from type and base types
            Type currentType = type;
            while(currentType != null && currentType != typeof(object)){
                // Get fields (public and [SerializeField] private)
                var fields = currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                foreach (var field in fields){
                    if(field.IsDefined(typeof(NonSerializedAttribute), true)) continue;
                    if(!field.IsPublic && !field.IsDefined(typeof(SerializeField), true)) continue;
                    if(!members.Any(m => m.Name == field.Name)) // Avoid duplicates
                        members.Add(field);
                }

                // Get serializable properties
                var properties = currentType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
                foreach (var property in properties){
                    // Skip the 'name' property from UnityEngine.Object
                    if(property.Name == "name" && property.DeclaringType == typeof(Object))
                        continue;

                    if(property.GetIndexParameters().Length > 0) continue; // Skip indexers
                    if(!property.CanRead) continue;                        // Must be readable

                    // Include properties with SerializeField or public serializable ones
                    if(property.IsDefined(typeof(SerializeField), true) || (property.CanWrite && !property.IsDefined(typeof(ObsoleteAttribute), true))){
                        if(!members.Any(m => m.Name == property.Name)) // Avoid duplicates
                            members.Add(property);
                    }
                }

                currentType = currentType.BaseType;
            }

            foreach (MemberInfo member in members){
                object value1 = null, value2 = null;
                string memberName = member.Name;
                Type memberType = null;

                try{
                    if(member is FieldInfo field){
                        value1 = field.GetValue(comp1);
                        value2 = field.GetValue(comp2);
                        memberType = field.FieldType;
                    } else if(member is PropertyInfo property){
                        value1 = property.GetValue(comp1, null);
                        value2 = property.GetValue(comp2, null);
                        memberType = property.PropertyType;
                    }
                } catch(Exception e){
                    Debug.LogError($"Error getting value for {memberName}: {e.Message}");
                    continue;
                }

                if(memberType == null) continue;

                if(IsCollectionType(memberType)){
                    if(!CollectionsEqual(value1, value2)){
                        result.fieldResults.Add(memberName, new FieldDifference(GetCollectionDifferenceDescription(value1, value2, out List<int> sameRefIndex), sameRefIndex));
                    }
                } else{
                    if(!DeepValuesEqual(value1, value2)){
                        List<int> sameRef = new List<int>();
                        if(ValueToString(value1) == ValueToString(value2)){
                            sameRef.Add(1);
                        }

                        result.fieldResults.Add(memberName, new FieldDifference(new List<string> {$"ObjectA: {ValueToString(value1)}", $"ObjectB: {ValueToString(value2)}"}, sameRef));
                    }
                }
            }

            if(result.fieldResults.Count > 0){
                comparisonResults.Add(type.Name, result);
            }
        }

        private bool DeepValuesEqual(object value1, object value2){
            // Handle Unity object references
            if(value1 is Object uObj1 && value2 is Object uObj2){
                return uObj1 == uObj2;
            }

            // Null checks
            if(value1 == null && value2 == null) return true;
            if(value1 == null || value2 == null) return false;

            Type type = value1.GetType();
            if(type != value2.GetType()) return false;

            // Handle collections
            if(IsCollectionType(type)){
                return CollectionsEqual(value1, value2);
            }

            // Handle primitive types and strings
            if(type.IsPrimitive || type == typeof(string) || type == typeof(decimal)){
                return value1.Equals(value2);
            }

            // Recursively compare complex types (structs/classes)
            return CompareComplexType(value1, value2, type);
        }

        private bool CompareComplexType(object obj1, object obj2, Type type){
            if(type.IsValueType) // Struct
            {
                return obj1.Equals(obj2);
            }

            // For classes, recursively compare all serialized fields
            foreach (FieldInfo field in GetSerializedFields(type)){
                object val1 = field.GetValue(obj1);
                object val2 = field.GetValue(obj2);

                if(!DeepValuesEqual(val1, val2))
                    return false;
            }

            return true;
        }

        private IEnumerable<FieldInfo> GetSerializedFields(Type type){
            var currentType = type;
            while(currentType != null && currentType != typeof(object)){
                foreach (var field in currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)){
                    if(field.IsDefined(typeof(NonSerializedAttribute), true)) continue;
                    if(!field.IsPublic && !field.IsDefined(typeof(SerializeField), true)) continue;
                    yield return field;
                }

                currentType = currentType.BaseType;
            }
        }

        private bool IsCollectionType(Type type){
            if(type == null) return false;
            if(type == typeof(string)) return false;

            // Special case: Transform should not be treated as a collection
            if(typeof(Transform).IsAssignableFrom(type))
                return false;

            return typeof(IEnumerable).IsAssignableFrom(type);
        }

        private bool CollectionsEqual(object collection1, object collection2){
            // Handle null cases
            if(collection1 == null && collection2 == null) return true;
            if(collection1 == null || collection2 == null) return false;

            IEnumerable enum1 = collection1 as IEnumerable;
            IEnumerable enum2 = collection2 as IEnumerable;

            if(enum1 == null || enum2 == null) return false;

            IEnumerator enumerator1 = enum1.GetEnumerator();
            IEnumerator enumerator2 = enum2.GetEnumerator();

            bool hasNext1 = enumerator1.MoveNext();
            bool hasNext2 = enumerator2.MoveNext();

            while(hasNext1 && hasNext2){
                object item1 = enumerator1.Current;
                object item2 = enumerator2.Current;

                if(!DeepValuesEqual(item1, item2)) return false;

                hasNext1 = enumerator1.MoveNext();
                hasNext2 = enumerator2.MoveNext();
            }

            return !hasNext1 && !hasNext2;
        }

        private List<string> GetCollectionDifferenceDescription(object collection1, object collection2, out List<int> sameRefIndex){
            List<string> lines = new List<string>();
            sameRefIndex = new List<int>();
            if(collection1 == null && collection2 == null){
                lines.Add("Both are null");
                return lines;
            }

            if(collection1 == null || collection2 == null){
                lines.Add($"ObjectA: {ValueToString(collection1)}");
                lines.Add($"ObjectB: {ValueToString(collection2)}");
                return lines;
            }

            IEnumerable enum1 = collection1 as IEnumerable;
            IEnumerable enum2 = collection2 as IEnumerable;

            if(enum1 == null || enum2 == null){
                lines.Add($"ObjectA: {ValueToString(collection1)}");
                lines.Add($"ObjectB: {ValueToString(collection2)}");
                return lines;
            }

            int count1 = GetCollectionCount(collection1);
            int count2 = GetCollectionCount(collection2);

            if(count1 != count2){
                lines.Add($"Collection lengths is different: ObjectA = {count1}, ObjectB = {count2}");
            }

            IEnumerator enumerator1 = enum1.GetEnumerator();
            IEnumerator enumerator2 = enum2.GetEnumerator();

            bool hasNext1 = enumerator1.MoveNext();
            bool hasNext2 = enumerator2.MoveNext();

            int index = 0;
            List<string> differences = new List<string>();
            int maxDiffsToShow = 10;

            while(hasNext1 || hasNext2){
                if(!hasNext1 || !hasNext2){
                    if(hasNext1)
                        differences.Add($"ObjectA has extra item at index {index}: {ValueToString(enumerator1.Current)}");
                    if(hasNext2)
                        differences.Add($"ObjectB has extra item at index {index}: {ValueToString(enumerator2.Current)}");
                } else{
                    object item1 = enumerator1.Current;
                    object item2 = enumerator2.Current;

                    if(!DeepValuesEqual(item1, item2)){
                        differences.Add($"Difference at index {index}:");
                        differences.Add($"  ObjectA: {ValueToString(item1)}");
                        differences.Add($"  ObjectB: {ValueToString(item2)}");
                        if(ValueToString(item1) == ValueToString(item2)){
                            sameRefIndex.Add(lines.Count - 1 + differences.Count);
                        }
                    }
                }

                hasNext1 = enumerator1.MoveNext();
                hasNext2 = enumerator2.MoveNext();
                index++;

                if(differences.Count >= maxDiffsToShow * 3){
                    differences.Add($"... and more differences (showing first {maxDiffsToShow})");
                    break;
                }
            }

            if(differences.Count > 0){
                lines.AddRange(differences);
            } else if(count1 == count2){
                lines.Add("No item differences found (but collections are different)");
            }

            return lines;
        }

        private int GetCollectionCount(object collection){
            if(collection == null) return 0;

            if(collection is Array array)
                return array.Length;

            if(collection is ICollection collectionInterface)
                return collectionInterface.Count;

            int count = 0;
            IEnumerator enumerator = (collection as IEnumerable).GetEnumerator();
            while(enumerator.MoveNext()) count++;
            return count;
        }

        private string ValueToString(object value){
            if(value == null) return "null";

            if(value is Object uObj){
                return uObj.name + $" ({uObj.GetType().Name})";
            }

            Type type = value.GetType();

            if(IsCollectionType(type)){
                int count = GetCollectionCount(value);
                return $"{GetTypeName(type)} ({count} items)";
            }

            if(type.IsClass && !type.IsPrimitive && type != typeof(string)){
                return $"<{GetTypeName(type)} instance>";
            }

            return value.ToString();
        }

        private string GetTypeName(Type type){
            if(type.IsGenericType){
                string genericTypeName = type.GetGenericTypeDefinition().Name;
                genericTypeName = genericTypeName.Substring(0, genericTypeName.IndexOf('`'));

                Type[] genericArgs = type.GetGenericArguments();
                string genericArgsStr = string.Join(", ", genericArgs.Select(t => GetTypeName(t)).ToArray());

                return $"{genericTypeName}<{genericArgsStr}>";
            }

            return type.Name;
        }

        private class ComparisonResult{
            public readonly Dictionary<string, FieldDifference> fieldResults = new Dictionary<string, FieldDifference>();
        }

        private class FieldDifference{
            public readonly List<string> descriptionLines;
            public readonly List<int> sameNameDiffRefForCollection;

            public FieldDifference(List<string> lines, List<int> _sameNameDiffRefForCollection){
                descriptionLines = lines;
                sameNameDiffRefForCollection = _sameNameDiffRefForCollection;
            }
        }
    }
}