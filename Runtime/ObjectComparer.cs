using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions
{
    /// <summary>
    /// Provides utility methods to compare two objects of the same type and detect differences between their fields. Supports both shallow (top-level) and deep (recursive) comparisons,
    /// including public fields, private fields marked with <see cref="SerializeField"/>, and inherited members.
    /// </summary>
    /// <remarks>
    /// The class can compare primitives, enums, strings, DateTime, nested objects, collections and more.
    /// For deep comparison, cyclic references are automatically handled to prevent infinite recursion using reference-based tracking.
    /// Reflection results are cached for improved performance when comparing multiple objects of the same types.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Shallow comparison (top-level fields only)
    /// var shallowDiffs = ObjectComparer.GetDifferences(objectA, objectB);
    ///
    /// // Deep comparison (nested fields recursively)
    /// var deepDiffs = ObjectComparer.GetDifferencesDeep(objectA, objectB);
    /// 
    /// // Output example differences
    /// foreach(var diff in deepDiffs)
    /// {
    ///     Debug.Log($"{diff.Key}: {diff.Value.oldValue} → {diff.Value.newValue}");
    /// }
    /// </code>
    /// </example>
    public static partial class ObjectComparer
    {
        #region Private Fields

        // Cache for reflection results to improve performance
        [AutoStaticsCleanup]
        private static Dictionary<Type, FieldInfo[]> _fieldCache = new Dictionary<Type, FieldInfo[]>();

        #endregion

        #region Public Methods

        /// <summary>
        /// Compares two objects of the same type and returns a dictionary containing the names of fields that differ, along with their old and new values.
        /// </summary>
        /// <typeparam name="T">The type of the objects being compared.</typeparam>
        /// <param name="a">The first object to compare (old value).</param>
        /// <param name="b">The second object to compare (new value).</param>
        /// <param name="comparePrivate">
        /// If true, includes private fields in the comparison. 
        /// Private fields marked with <see cref="SerializeField"/> are always included.
        /// </param>
        /// <returns>
        /// A dictionary where the key is the field name, and the value is a tuple 
        /// containing the old value (<c>a</c>) and new value (<c>b</c>) of each differing field.
        /// </returns>
        /// <remarks>
        /// This performs a shallow comparison — only the top-level fields are compared.
        /// Nested objects, collections, and complex types are compared by reference or value equality, not by recursively inspecting their internal fields.
        /// </remarks>
        public static Dictionary<string, (object oldValue, object newValue)> GetDifferences<T>(T a, T b, bool comparePrivate)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Both objects must be non-null");

            var diffs = new Dictionary<string, (object, object)>();
            Type type = a.GetType();

            while (type != null && type != typeof(object))
            {
                var fields = GetFieldsCached(type, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                foreach (var field in fields)
                {
                    if (!comparePrivate && !field.IsPublic && field.GetCustomAttribute<SerializeField>() == null)
                        continue;

                    object valueA = field.GetValue(a);
                    object valueB = field.GetValue(b);

                    bool areDifferent = !AreEqual(valueA, valueB);

                    if (areDifferent)
                    {
                        string key = $"{field.DeclaringType.Name}.{field.Name}";
                        diffs[key] = (valueA, valueB);
                    }
                }

                type = type.BaseType;
            }

            return diffs;
        }

        /// <summary>
        /// Performs a deep comparison between two objects of the same type,
        /// recursively inspecting all fields (including nested objects, structs, and collections) to determine differences.
        /// </summary>
        /// <typeparam name="T">The type of the objects being compared.</typeparam>
        /// <param name="a">The first object to compare (old value).</param>
        /// <param name="b">The second object to compare (new value).</param>
        /// <param name="comparePrivate">
        /// If true, includes private fields in the comparison. 
        /// Private fields marked with <see cref="SerializeField"/> are always included.
        /// </param>
        /// <returns>
        /// A dictionary where the key is the hierarchical field path (e.g., "Transform.Position.x"),
        /// and the value is a tuple containing the old value (<c>a</c>) and new value (<c>b</c>) for each differing field.
        /// </returns>
        /// <remarks>
        /// This method performs a recursive comparison and can handle nested objects, arrays,
        /// lists, and dictionaries. It avoids infinite loops caused by circular references through reference-based tracking.
        /// Value types (structs) are never added to the circular reference tracker.
        /// </remarks>
        public static Dictionary<string, (object oldValue, object newValue)> GetDifferencesDeep<T>(T a, T b, bool comparePrivate)
        {
            if (a == null || b == null)
                throw new ArgumentNullException("Both objects must be non-null");

            var diffs = new Dictionary<string, (object, object)>();
            var visitedPairs = new HashSet<(object, object)>(new ObjectPairEqualityComparer());
            var pathBuilder = new StringBuilder();
            pathBuilder.Append(a.GetType().Name);
            
            CompareRecursive(a, b, diffs, visitedPairs, comparePrivate, pathBuilder);
            return diffs;
        }

        /// <summary>
        /// Clears the internal reflection cache. Call this if you need to free memory or if types are being dynamically loaded/unloaded.
        /// </summary>
        public static void ClearCache()
        {
            _fieldCache.Clear();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Gets cached FieldInfo array for a given type and binding flags to improve reflection performance.
        /// </summary>
        private static FieldInfo[] GetFieldsCached(Type type, BindingFlags flags)
        {
            // Create a unique key combining type and flags
            var cacheKey = type;
            
            if (!_fieldCache.TryGetValue(cacheKey, out var fields))
            {
                fields = type.GetFields(flags);
                _fieldCache[cacheKey] = fields;
            }
            
            return fields;
        }

        /// <summary>
        /// Safely compares two objects for equality, handling Unity's special null comparison behavior.
        /// </summary>
        private static bool AreEqual(object a, object b)
        {
            // Handle both null
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;

            // Handle one null
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                // Special handling for Unity objects
                if (a is UnityEngine.Object || b is UnityEngine.Object)
                {
                    return (a as UnityEngine.Object) == (b as UnityEngine.Object);
                }
                return false;
            }

            // Both non-null
            return a.Equals(b);
        }

        /// <summary>
        /// Recursively compares two objects and records all differences between their fields into the provided dictionary. 
        /// Supports nested objects, collections, and primitive types.
        /// </summary>
        private static void CompareRecursive(object a, object b, Dictionary<string, (object, object)> diffs, 
            HashSet<(object, object)> visitedPairs, bool comparePrivate, StringBuilder pathBuilder)
        {
            // Handle both null
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) 
                return;
            
            // Handle one null
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                diffs[pathBuilder.ToString()] = (a, b);
                return;
            }

            Type type = a.GetType();

            // Skip value types from circular reference tracking (they get boxed)
            if (!type.IsValueType)
            {
                var pair = (a, b);
                if (visitedPairs.Contains(pair))
                    return;
                visitedPairs.Add(pair);
            }

            // Handle nullable types
            Type underlyingType = Nullable.GetUnderlyingType(type);
            if (underlyingType != null)
            {
                type = underlyingType;
            }

            // Compare primitives and simple types directly
            if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(DateTime) || type == typeof(decimal))
            {
                if (!AreEqual(a, b))
                    diffs[pathBuilder.ToString()] = (a, b);
                return;
            }

            // Handle Unity-specific value types (Vector3, Quaternion, Color, etc.)
            if (type.Namespace == "UnityEngine" && type.IsValueType)
            {
                if (!a.Equals(b))
                    diffs[pathBuilder.ToString()] = (a, b);
                return;
            }

            // Handle UnityEngine.Object types (GameObject, Component, etc.)
            if (typeof(UnityEngine.Object).IsAssignableFrom(type))
            {
                // Compare by reference only for Unity objects
                if (!ReferenceEquals(a, b) && (a as UnityEngine.Object) != (b as UnityEngine.Object))
                    diffs[pathBuilder.ToString()] = (a, b);
                return;
            }

            // Handle enumerables (but not strings)
            if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
            {
                CompareEnumerables((IEnumerable)a, (IEnumerable)b, diffs, visitedPairs, comparePrivate, pathBuilder);
                return;
            }

            // Traverse all fields (including base classes)
            Type currentType = type;
            while (currentType != null && currentType != typeof(object))
            {
                var fields = GetFieldsCached(currentType, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                foreach (var field in fields)
                {
                    if (!comparePrivate && !field.IsPublic && field.GetCustomAttribute<SerializeField>() == null)
                        continue;

                    object valueA = field.GetValue(a);
                    object valueB = field.GetValue(b);

                    // Build field path efficiently
                    int originalLength = pathBuilder.Length;
                    pathBuilder.Append('.').Append(field.Name);

                    // Determine if we should recurse
                    bool shouldRecurse = false;
                    if (!ReferenceEquals(valueA, null) && !ReferenceEquals(valueB, null))
                    {
                        Type fieldType = field.FieldType;
                        Type fieldUnderlyingType = Nullable.GetUnderlyingType(fieldType);
                        if (fieldUnderlyingType != null)
                            fieldType = fieldUnderlyingType;

                        shouldRecurse = !fieldType.IsPrimitive && 
                                      fieldType != typeof(string) && 
                                      fieldType != typeof(DateTime) && 
                                      fieldType != typeof(decimal) &&
                                      !fieldType.IsEnum &&
                                      !typeof(UnityEngine.Object).IsAssignableFrom(fieldType);
                    }

                    if (shouldRecurse)
                    {
                        CompareRecursive(valueA, valueB, diffs, visitedPairs, comparePrivate, pathBuilder);
                    }
                    else
                    {
                        bool areDifferent = !AreEqual(valueA, valueB);

                        if (areDifferent)
                            diffs[pathBuilder.ToString()] = (valueA, valueB);
                    }

                    // Restore path
                    pathBuilder.Length = originalLength;
                }

                currentType = currentType.BaseType;
            }
        }

        /// <summary>
        /// Compares two enumerable collections and records any differences found between their elements. 
        /// Supports recursive comparison of collection elements.
        /// </summary>
        private static void CompareEnumerables(IEnumerable a, IEnumerable b, Dictionary<string, (object, object)> diffs, 
            HashSet<(object, object)> visitedPairs, bool comparePrivate, StringBuilder pathBuilder)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) 
                return;
            
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                diffs[pathBuilder.ToString()] = (a, b);
                return;
            }

            var enumA = a.GetEnumerator();
            var enumB = b.GetEnumerator();
            int index = 0;

            try
            {
                while (true)
                {
                    bool moveA = enumA.MoveNext();
                    bool moveB = enumB.MoveNext();

                    if (!moveA && !moveB) 
                        break; // Both ended at same time

                    int originalLength = pathBuilder.Length;
                    pathBuilder.Append('[').Append(index).Append(']');

                    if (!moveA)
                    {
                        // B has more elements
                        diffs[pathBuilder.ToString()] = (null, enumB.Current);
                        pathBuilder.Length = originalLength;
                        index++;
                        
                        // Record all remaining elements from B
                        while (enumB.MoveNext())
                        {
                            pathBuilder.Length = originalLength;
                            pathBuilder.Append('[').Append(index).Append(']');
                            diffs[pathBuilder.ToString()] = (null, enumB.Current);
                            index++;
                        }
                        break;
                    }
                    else if (!moveB)
                    {
                        // A has more elements
                        diffs[pathBuilder.ToString()] = (enumA.Current, null);
                        pathBuilder.Length = originalLength;
                        index++;
                        
                        // Record all remaining elements from A
                        while (enumA.MoveNext())
                        {
                            pathBuilder.Length = originalLength;
                            pathBuilder.Append('[').Append(index).Append(']');
                            diffs[pathBuilder.ToString()] = (enumA.Current, null);
                            index++;
                        }
                        break;
                    }
                    else
                    {
                        // Both have elements at this index
                        CompareRecursive(enumA.Current, enumB.Current, diffs, visitedPairs, comparePrivate, pathBuilder);
                        pathBuilder.Length = originalLength;
                        index++;
                    }
                }
            }
            finally
            {
                // Dispose enumerators if they implement IDisposable
                (enumA as IDisposable)?.Dispose();
                (enumB as IDisposable)?.Dispose();
            }
        }

        #endregion

        #region Helper Classes

        /// <summary>
        /// Equality comparer that uses reference equality (ReferenceEquals) instead of value equality.
        /// This prevents issues with types that override Equals/GetHashCode for value comparison.
        /// </summary>
        private class ObjectPairEqualityComparer : IEqualityComparer<(object, object)>
        {
            public bool Equals((object, object) x, (object, object) y)
            {
                return ReferenceEquals(x.Item1, y.Item1) && ReferenceEquals(x.Item2, y.Item2);
            }

            public int GetHashCode((object, object) obj)
            {
                unchecked
                {
                    // Use RuntimeHelpers.GetHashCode for reference-based hashing
                    int hash1 = obj.Item1 != null ? RuntimeHelpers.GetHashCode(obj.Item1) : 0;
                    int hash2 = obj.Item2 != null ? RuntimeHelpers.GetHashCode(obj.Item2) : 0;
                    return hash1 * 397 ^ hash2;
                }
            }
        }

        #endregion
    }
}
