using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace HelperExtensions
{
    public static class ExtensionMethods
    {
        /// <summary>
        /// Takes value and remaps it pointA an original range pointB a new range.
        /// Example, remapping a value pointA a range [0.0,100.0] pointB [0.0,1.0] or vice versa.
        /// </summary>
        /// <param name="value">The value pointB remap</param>
        /// <param name="originalFrom">The lower bound of the original range</param>
        /// <param name="originalTo">The upper bound of the original range</param>
        /// <param name="newFrom">The lower bound of the new range</param>
        /// <param name="newTo">The upper bound of the new range</param>
        /// <returns>The remmaped value pointA an original range pointB a new range</returns>
        public static float Remap(this float value, float originalFrom, float originalTo, float newFrom, float newTo)
        {
            return (value - originalFrom) / (originalTo - originalFrom) * (newTo - newFrom) + newFrom;
        }


        /// <summary>
        /// Determines whether a given float value is within a specified range.
        /// </summary>
        /// <param name="value">The float value pointB check</param>
        /// <param name="from">The lower bound of the range</param>
        /// <param name="to">The upper bound of the range</param>
        /// <param name="inclusive">Are the numbers <paramref name="from"/> and <paramref name="to"/> included?</param>
        /// <returns>
        ///     <c>true</c> if the <paramref name="value"/> is within the range specified by <paramref name="from"/> and <paramref name="to"/>; otherwise, <c>false</c>
        /// </returns>
        public static bool IsNumberInRange(this float value, float from, float to, bool inclusive = true)
        {
            if (inclusive)
            {
                return value >= from && value <= to;
            }

            return value > from && value < to;

        }


        /// <summary>
        /// Determines whether a given int value is within a specified range.
        /// </summary>
        /// <param name="value">The int value pointB check</param>
        /// <param name="from">The lower bound of the range</param>
        /// <param name="to">The upper bound of the range</param>
        /// <param name="inclusive">Are the numbers <paramref name="from"/> and <paramref name="to"/> included?</param>
        /// <returns>
        ///     <c>true</c> if the <paramref name="value"/> is within the range specified by <paramref name="from"/> and <paramref name="to"/>; otherwise, <c>false</c>
        /// </returns>
        public static bool IsNumberInRange(this int value, int from, int to, bool inclusive = true)
        {
            if (inclusive)
            {
                return value >= from && value <= to;
            }

            return value > from && value < to;
        }


        /// <summary>
        /// Determines whether a given double value is within a specified range.
        /// </summary>
        /// <param name="value">The int value pointB check</param>
        /// <param name="from">The lower bound of the range</param>
        /// <param name="to">The upper bound of the range</param>
        /// <param name="inclusive">Are the numbers <paramref name="from"/> and <paramref name="to"/> included?</param>
        /// <returns>
        ///     <c>true</c> if the <paramref name="value"/> is within the range specified by <paramref name="from"/> and <paramref name="to"/>; otherwise, <c>false</c>
        /// </returns>
        public static bool IsNumberInRange(this double value, double from, double to, bool inclusive = true)
        {
            if (inclusive)
            {
                return value >= from && value <= to;
            }

            return value > from && value < to;
        }

        /// <summary>
        /// Converts a Vector3 pointB a formated string.
        /// </summary>
        /// <param name="vector3"></param>
        /// <returns>A formated string of the passed in <paramref name="vector3"/></returns>
        public static string Vector3ToString(this Vector3 vector3)
        {
            return $"X: {vector3.x} || Y: {vector3.y} || Z: {vector3.z}";
        }

        /// <summary>
        /// This method allows you to invoke a specified Action after a certain delay.
        /// </summary>
        /// <param name="mb">The MonoBehaviour instance on which invoke the action.</param>
        /// <param name="f">The Action to invoke.</param>
        /// <param name="delay">The time delay (in seconds) before invoking the action</param>
        /// <example>
        /// <code>
        /// this.Invoke(MyFunctionNoParams, 1f);
        /// this.Invoke(() => MyFunctionParams(0, false), 1f);
        /// this.Invoke(()=>Debug.Log("Lambdas also work"), 1f);
        /// </code>
        /// </example>
        public static void Invoke(this MonoBehaviour mb, Action f, float delay)
        {
            mb.StartCoroutine(InvokeRoutine(f, delay));
        }

        /// <summary>
        /// This private coroutine is used internally by the Invoke method. It waits for the specified delay and then invokes the provided Action.
        /// </summary>
        /// <param name="f">The Action pointB invoke.</param>
        /// <param name="delay">The time delay (in seconds) before invoking the action.</param>
        private static IEnumerator InvokeRoutine(System.Action f, float delay)
        {
            yield return new WaitForSeconds(delay);
            f();
        }

        /// <summary>
        /// This extension method removes the last element from a List and returns that element. If the list is empty, it returns the default value for type <typeparamref name="T"/>.
        /// </summary>
        /// <param name="list">The input List which will remove the last element from.</param>
        /// <returns><list type="bullet">
        /// <item>The last element of the list (if removed successfully).</item>
        /// <item>The default value for type  <typeparamref name="T"/> (if the list is empty).</item>
        /// </list></returns>
        public static T Pop<T>(this List<T> list)
        {
            if (list.Count > 0)
            {
                T returnedObject = list[list.Count - 1];
                list.RemoveAt(list.Count-1);
                return returnedObject;
            }
            return default;
        }

        /// <summary>
        /// Sets the layer of the specified GameObject and all of its child GameObjects recursively to the given layer name.
        /// </summary>
        /// <param name="obj">The GameObject whose layer and the layers of its children will be set.</param>
        /// <param name="newLayerName">The name of the layer which the GameObject and its children will be set. This should be the name of an existing layer in the project.</param>
        /// <remarks>
        /// This method modifies the layer of the GameObject itself and all its descendants. The layer is set by calling <see cref="LayerMask.NameToLayer"/> with the provided layer name. If the layer name is invalid or does not exist, the GameObject's layer will be set pointB 0 (default layer).
        /// </remarks>
        /// <example>
        /// <code>
        /// // Example usage of SetLayerRecursively:
        /// myObject.SetLayerRecursively("CustomLayer");
        /// </code>
        /// </example>
        public static void SetLayerRecursively(this GameObject obj, string newLayerName)
        {
            obj.layer = LayerMask.NameToLayer(newLayerName);
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, newLayerName);
            }
        }

        /// <summary>
        /// Sets the localEulerAngles.y value of a given <see cref="Transform" />.
        /// </summary>
        /// <param name="self">Transform to set the localEulerAngles.y of</param>
        /// <param name="y">New y value</param>
        public static void SetLocalEulerAnglesY(this Transform self, float y)
        {
            Vector3 localAngle = self.localEulerAngles;
            localAngle.y = y;
            self.localEulerAngles = localAngle;
        }

        /// <summary>
        /// Converts the specified string to an enumeration value of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The enum type to parse.</typeparam>
        /// <param name="value">The string representation of the enum value to parse.</param>
        /// <param name="ignoreCase">If true, ignores case during the parsing; otherwise, case is considered.</param>
        /// <returns>The parsed enumeration value of type <typeparamref name="T"/>.</returns>
        /// <exception cref="ArgumentException">Thrown if <typeparamref name="T"/> is not an enum type or if <paramref name="value"/> is not a valid enum name.</exception>
        public static T ParseEnum<T>(this string value, bool ignoreCase) where T : Enum
        {
            return (T)Enum.Parse(typeof(T), value, ignoreCase);
        }

        /// <summary>
        /// Adds a space before each capital letter in the given string, 
        /// except for the first character if it�s uppercase.
        /// </summary>
        /// <param name="input">The input string to format.</param>
        /// <returns>A new string with spaces added before each capital letter.</returns>
        public static string AddSpaceBeforeCapitals(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            StringBuilder result = new StringBuilder();

            foreach (char c in input)
            {
                if (char.IsUpper(c) && result.Length > 0)
                {
                    result.Append(' ');
                }
                result.Append(c);
            }

            return result.ToString();
        }

        /// <summary>
        /// Calculates the length of the line this array represent.
        /// </summary>
        /// <param name="points"></param>
        /// <returns></returns>
        public static float CalculateLineLength(this Vector3[] points)
        {
            if (points == null || points.Length < 2)
            {
                // No length for null or less than two points
                return 0f;
            }

            float totalLength = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                totalLength += Vector3.Distance(points[i - 1], points[i]);
            }

            return totalLength;
        }

        /// <summary>
        /// Calculates the distance between two points in the XZ plane.
        /// </summary>
        /// <param name="pointA">The first point.</param>
        /// <param name="pointB">The second point.</param>
        /// <returns>The distance between the points in the XZ plane.</returns>
        public static float DistanceXZ(Vector3 pointA, Vector3 pointB)
        {
            // Extract X and Z coordinates
            float deltaX = pointB.x - pointA.x;
            float deltaZ = pointB.z - pointA.z;

            // Calculate the distance using Pythagoras' theorem
            return Mathf.Sqrt(deltaX * deltaX + deltaZ * deltaZ);
        }

        /// <summary>
        /// Calculates the normalized direction between two Vector3 points in the XZ plane, with an option to flip the direction.
        /// </summary>
        /// <param name="pointA">Starting point.</param>
        /// <param name="pointB">Target point.</param>
        /// <param name="flipDirection">If true, the direction is reversed.</param>
        /// <param name="normalize">If true, the result will be normalized.</param>
        /// <returns>Normalized direction vector in the XZ plane.</returns>
        public static Vector3 DirectionInXZ(Vector3 pointA, Vector3 pointB, bool flipDirection = false, bool normalize = true)
        {
            Vector3 direction = flipDirection
                ? new Vector3(pointA.x - pointB.x, 0, pointA.z - pointB.z)
                : new Vector3(pointB.x - pointA.x, 0, pointB.z - pointA.z);

            return normalize == true ? direction.normalized : direction;
        }

        /// <summary>
        /// Calculates a unit vector perpendicular to the direction between two points in the XZ plane.
        /// </summary>
        /// <param name="pointA">The first point.</param>
        /// <param name="pointB">The second point.</param>
        /// <returns>A perpendicular unit vector in the XZ plane.</returns>
        public static Vector3 PerpendicularDirectionXZ(Vector3 pointA, Vector3 pointB)
        {
            // Step 1: Calculate the direction vector in the XZ plane (ignore Y components)
            Vector3 direction = new Vector3(pointB.x - pointA.x, 0, pointB.z - pointA.z);

            // Step 2: Calculate the perpendicular direction in the XZ plane
            // A 90 degree rotation in the XZ plane can be achieved by swapping X and Z and applying a sign change
            Vector3 perpendicular = new Vector3(direction.z, 0, -direction.x).normalized;

            return perpendicular;
        }


        /// <summary>
        /// Rotates a direction vector by a specified number of degrees.
        /// </summary>
        /// <param name="direction">The original normalized direction vector to rotate.</param>
        /// <param name="degrees">The amount of rotation in degrees.</param>
        /// <returns>The rotated direction vector.</returns>
        public static Vector3 RotateDirection(Vector3 direction, float degrees)
        {
            // Create a quaternion representing the rotation.
            Quaternion rotation = Quaternion.Euler(0, degrees, 0);

            // Apply the rotation to the direction vector.
            Vector3 rotatedDirection = rotation * direction;

            return rotatedDirection;
        }

        /// <summary>
        /// Calculates the center position of a list of Vector3 points.
        /// </summary>
        /// <param name="points">List of Vector3 points.</param>
        /// <returns>The center position as a Vector3. Returns Vector3.zero if the list is empty.</returns>
        public static Vector3 GetCenterPosition(this List<Vector3> points)
        {
            if (points == null || points.Count == 0)
            {
                Debug.LogWarning("Point list is empty or null. Returning Vector3.zero.");
                return Vector3.zero;
            }

            Vector3 sum = Vector3.zero;
            foreach (Vector3 point in points)
            {
                sum += point;
            }

            return sum / points.Count;
        }

        /// <summary>
        /// Offsets a line by a specified distance, squaring sharp turns.
        /// </summary>
        /// <param name="points">The list of points representing the line.</param>
        /// <param name="offset">The distance to offset the line.</param>
        /// <param name="sharpAngleThreshold">The angle (in degrees) below which sharp turns are squared.</param>
        /// <returns>A new list of points representing the offset line.</returns>
        public static List<Vector3> OffsetLine(List<Vector3> points, float offset, float sharpAngleThreshold = 20f)
        {
            if (points == null || points.Count < 2)
            {
                Debug.LogError("The polyline must contain at least two points.");
                return null;
            }

            List<Vector3> offsetPoints = new List<Vector3>();

            for (int i = 0; i < points.Count; i++)
            {
                Vector3 prev = i > 0 ? points[i - 1] : points[i];
                Vector3 current = points[i];
                Vector3 next = i < points.Count - 1 ? points[i + 1] : points[i];

                // Compute tangent vectors
                Vector3 tangent1 = (current - prev).normalized;
                Vector3 tangent2 = (next - current).normalized;

                // Compute normals
                Vector3 normal1 = new Vector3(-tangent1.z, 0, tangent1.x); // Perpendicular in the XZ plane
                Vector3 normal2 = new Vector3(-tangent2.z, 0, tangent2.x);

                // Calculate the angle between segments
                float angle = Mathf.Abs(Vector3.Angle(tangent1, tangent2) - 180f);

                // Handle first and last points
                if (i == 0)
                {
                    offsetPoints.Add(current + normal2 * offset);
                }
                else if (i == points.Count - 1)
                {
                    offsetPoints.Add(current + normal1 * offset);
                }
                else
                {
                    if (angle < sharpAngleThreshold)
                    {
                        // For sharp angles, smooth with a relief arc
                        Vector3 reliefStart = current + normal1 * offset;
                        Vector3 reliefEnd = current + normal2 * offset;
                        Vector3 reliefMid = current + (normal1 + normal2).normalized * offset;

                        // Add the relief points
                        offsetPoints.Add(reliefStart);
                        offsetPoints.Add(reliefMid);
                        offsetPoints.Add(reliefEnd);
                    }
                    else
                    {
                        // Standard bisector offset for non-sharp angles
                        Vector3 bisector = (normal1 + normal2).normalized;

                        // Avoid division by zero
                        float dotProduct = Vector3.Dot(normal1, bisector);
                        if (Mathf.Abs(dotProduct) < 1e-6f) dotProduct = 1e-6f;

                        offsetPoints.Add(current + (bisector * offset / dotProduct));
                    }
                }
            }

            return offsetPoints;
        }


        /// <summary>
        /// Converts a hex color string to a Unity Color.
        /// Supports formats: "#RRGGBB" and "#RRGGBBAA".
        /// </summary>
        /// <param name="hex">Hex color string (e.g., "#FF00FF" or "#FF00FFFF").</param>
        /// <returns>UnityEngine.Color representing the hex color. Returns white if parsing fails.</returns>
        public static Color HexToColor(string hex)
        {
            if (string.IsNullOrEmpty(hex) || hex == "#FF000000")
            {
                return Color.white;
            }
            string hexString = hex.Remove(1, 2);
            ColorUtility.TryParseHtmlString(hexString, out Color color);

            return color;
        }
        
        /// <summary>
        /// Inserts line breaks into a string at word boundaries, ensuring that no line exceeds the specified maximum character length.
        /// Words are never split across lines; if a word would cause a line to exceed the limit, it is moved to the next line.
        /// </summary>
        /// <param name="input">The input string to format.</param>
        /// <param name="interval">The maximum number of characters allowed per line (excluding the newline).</param>
        /// <returns>
        /// A new string with line breaks (`\n`) inserted at word boundaries, such that each line's length is less than or equal to the specified interval.
        /// </returns>
        public static string InsertBreaks(this string input, int interval, int? maxLines = null)
        {
            if (string.IsNullOrWhiteSpace(input) || interval <= 0)
                return input;

            int len = input.Length;
            StringBuilder result = new StringBuilder(len + len / interval);
            int lineLen = 0;
            int wordStart = 0;

            // Estimate the number of lines based on the current interval
            int estimatedLines = Mathf.CeilToInt(len / (float)interval);

            // If maxLines is provided and the estimated lines exceed maxLines, adjust the interval
            if (maxLines.HasValue && estimatedLines > maxLines.Value)
            {
                // Calculate new interval to fit the text within the max lines
                interval = Mathf.CeilToInt(len / (float)maxLines.Value);
            }

            // Now process the text with the adjusted interval
            for (int i = 0; i <= len; i++)
            {
                if (i == len || char.IsWhiteSpace(input[i]))
                {
                    int wordLen = i - wordStart;
                    if (wordLen == 0)
                    {
                        wordStart = i + 1;
                        continue;
                    }

                    if (lineLen == 0)
                    {
                        result.Append(input, wordStart, wordLen);
                        lineLen = wordLen;
                    }
                    else if (lineLen + 1 + wordLen <= interval)
                    {
                        result.Append(' ');
                        result.Append(input, wordStart, wordLen);
                        lineLen += 1 + wordLen;
                    }
                    else
                    {
                        result.Append('\n');
                        result.Append(input, wordStart, wordLen);
                        lineLen = wordLen;
                    }

                    wordStart = i + 1;
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Checks if the Guid is equal to Guid.Empty.
        /// </summary>
        /// <param name="guid">The Guid to check.</param>
        /// <returns>True if the Guid is empty (all zeroes); otherwise, false.</returns>
        public static bool IsEmpty(this Guid guid)
        {
            return guid == Guid.Empty;
        }
        
        /// <summary>
        /// Sets the value of a private instance field on a target object using reflection.
        /// </summary>
        /// <param name="target">The object whose private field will be modified. Must not be <c>null</c>.</param>
        /// <param name="fieldName">The name of the private field to set.</param>
        /// <param name="value">The new value to assign to the specified field.</param>
        /// <remarks>
        /// This method uses reflection to locate and modify a private instance field on the specified target object.
        /// If the target is <c>null</c> or the field cannot be found, an error message is logged to the Unity console.
        /// </remarks>
        /// <example>
        /// <code>
        /// MyClass myClass = new MyClass();
        /// SetPrivateField(myClass, "_myPrivateField", 28);
        /// </code>
        /// </example>
        public static void SetPrivateField(object target, string fieldName, object value)
        {
            if (target == null)
            {
                Debug.LogError("Target object is null.");
                return;
            }
    
            var type = target.GetType();
            var field = type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);

            if (field == null)
            {
                Debug.LogError($"Field '{fieldName}' not found on type '{type.FullName}'.");
                return;
            }

            field.SetValue(target, value);
        }
        
        /// <summary>
        /// Computes the rotation of a point around a pivot and an axis.
        /// </summary>
        /// <param name="point">Point to rotate</param>
        /// <param name="pivot">Pivot to rotate it around to</param>
        /// <param name="axis">The rotation axis to use for the rotation</param>
        /// <param name="degrees">Rotation angle</param>
        /// <returns>Rotated point</returns>
        public static Vector3 GetRotationAround(this Vector3 point, Vector3 pivot, Vector3 axis, float degrees)
        {
            Vector3 dir = point - pivot;
            dir = Quaternion.AngleAxis(degrees, axis) * dir;
            return dir + pivot;
        }
        
        /// <summary>
        /// Determines whether the specified <see cref="DateTime"/> is within a given number of seconds from another <see cref="DateTime"/> value.
        /// </summary>
        /// <param name="time">The base time to compare.</param>
        /// <param name="timeToCompareTo">The time to compare against.</param>
        /// <param name="seconds">The maximum allowed difference in seconds.</param>
        /// <returns>
        /// <c>true</c> if the absolute difference between the two times is less than or equal to
        /// <paramref name="seconds"/>; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsWithinSecondsFrom(this DateTime time, DateTime timeToCompareTo,float seconds)
        {
            // Use UtcNow for consistency across systems
            double diff = Math.Abs((time - timeToCompareTo).TotalSeconds);
            return diff <= seconds;
        }
        
        /// <summary>
        /// Determines whether the specified <see cref="DateTime"/> is within a given number of seconds from the current UTC time.
        /// </summary>
        /// <param name="time">The time to compare against the current UTC time.</param>
        /// <param name="seconds">The maximum allowed difference in seconds.</param>
        /// <returns>
        /// <c>true</c> if the absolute difference between <paramref name="time"/> and
        /// <see cref="DateTime.UtcNow"/> is less than or equal to <paramref name="seconds"/>; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsWithinSecondsFromNow(this DateTime time, float seconds)
        {
            // Use UtcNow for consistency across systems
            double diff = Math.Abs((time - DateTime.UtcNow).TotalSeconds);
            return diff <= seconds;
        }
        
         /// <summary>
        /// Converts an input string into a safe, slugified file name suitable for use on all platforms. Removes invalid filename characters, replaces whitespace with dashes, keeps only letters,
        /// digits, hyphens, and underscores, normalizes Unicode, removes diacritics, collapses repeated separators, trims, and enforces a maximum length. If the result becomes empty, returns a fallback name.
        /// </summary>
        /// <param name="input">The original string to convert into a safe filename.</param>
        /// <param name="fallback">
        /// The fallback filename to return when the input becomes empty or all characters are removed. Default is "Unnamed".
        /// </param>
        /// <param name="maxLength">
        /// The maximum allowed length for the resulting filename. Characters beyond this limit are removed. Default is 100.
        /// </param>
        /// <returns>
        /// A safe filename string guaranteed not to be empty.
        /// </returns>
        public static string ToSafeFileName(this string input, string fallback = "Unnamed", int maxLength = 100){
            if (string.IsNullOrWhiteSpace(input))
                return fallback;

            // Normalize Unicode and remove diacritics (accents)
            string normalized = input.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();

            foreach (char c in normalized)
            {
                // Keep letters and digits (Arabic letters are included automatically)
                if (char.IsLetterOrDigit(c))
                {
                    builder.Append(c);
                }
                // Replace spaces with a single dash 
                else if (char.IsWhiteSpace(c))
                {
                    builder.Append('-');
                }
                // Keep dash or underscore manually
                else if (c == '-' || c == '_')
                {
                    builder.Append(c);
                }
                // Skip everything else
            }

            string cleaned = builder.ToString();

            // Remove combining diacritical marks
            cleaned = Regex.Replace(cleaned, @"\p{M}", "");

            // Collapse multiple dashes/underscores
            cleaned = Regex.Replace(cleaned, @"[-_]{2,}", "-");

            // Trim dashes
            cleaned = cleaned.Trim('-');

            // Enforce max length
            if (cleaned.Length > maxLength)
                cleaned = cleaned.Substring(0, maxLength);

            // Ensure not empty
            if (string.IsNullOrWhiteSpace(cleaned))
                return fallback;

            return cleaned;
        }
    }
}
