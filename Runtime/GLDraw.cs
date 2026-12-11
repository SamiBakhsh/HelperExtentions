using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions{

    /// <summary>
    /// A utility class for drawing debug primitives (lines, spheres, etc.) in world space using Unity's GL immediate mode rendering.
    /// Supports animated pulse effects, color customization, and batched rendering for performance.
    /// </summary>
    /// <remarks>
    /// This class is designed for runtime visualization of relationships or debug data in 3D space, such as connections, boundaries, or spatial diagnostics.
    /// Use <see cref="BeginBatchLines"/>, <see cref="AddLineToBatch"/>, and <see cref="EndBatchLines"/> to efficiently draw multiple lines in one draw call.
    /// For individual lines or shapes, use standalone methods like <c>DrawLine</c> or <c>DrawSphere</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Example: Draw animated lines from a center point to nearby targets
    /// GLDraw.BeginBatchLines();
    /// foreach (var point in targetPoints)
    /// {
    ///     GLDraw.AddLineToBatch(center.position, point.position, Color.green, 0.5f, pulse: true, pulseSpeed: 2f);
    /// }
    /// GLDraw.EndBatchLines();
    /// </code>
    /// </example>
    public static partial class GLDraw{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        [AutoStaticsCleanup]
        private static Material glDrawMaterial;

        [AutoStaticsCleanup]
        private static List<BatchedLine> batchedLines = new List<BatchedLine>();
        
        [AutoStaticsCleanup]
        private static List<BatchedCube> batchedCubes = new();
        [AutoStaticsCleanup]
        private static List<BatchedSphere> batchedSpheres = new();


        #endregion


        #region Constructors

        #endregion

        #region Unity Methods

        #endregion


        #region Public Methods

        /// <summary>
        /// Initializes the GL  batching system by clearing any previously queued batches.
        /// Call this method before adding lines to the batch using <see cref="AddLineToBatch"/>.
        /// Call this method before adding cubes to the batch using <see cref="AddCubeToBatch"/>.
        /// Call this method before adding spheres to the batch using <see cref="AddSphereToBatch"/>.
        /// </summary>
        public static void BeginBatch(){
            batchedLines.Clear();
            batchedCubes.Clear();
            batchedSpheres.Clear();
        }

        /// <summary>
        /// Adds a line to the current GL drawing batch with optional animated pulse effect.
        /// This line will be rendered when <see cref="EndBatchLines"/> is called.
        /// </summary>
        /// <param name="start">The start position of the line in world space.</param>
        /// <param name="end">The end position of the line in world space.</param>
        /// <param name="color">The base color of the line (before applying opacity or pulse).</param>
        /// <param name="opacity">The alpha transparency value to apply to the line (0–1).</param>
        /// <param name="pulse">Whether to animate the line's opacity using a pulsing effect.</param>
        /// <param name="pulseSpeed">The speed of the pulse animation in cycles per second. Only used if <paramref name="pulse"/> is true.</param>
        public static void AddLineToBatch(Vector3 start, Vector3 end, Color color, float opacity = 1f, bool pulse = false, float pulseSpeed = 2f){
            batchedLines.Add(new BatchedLine(start, end, color, opacity, pulse, pulseSpeed));
        }
        
        public static void AddCubeToBatch(Vector3 position, Vector3 size, Color color, float opacity = 1f, bool pulse = false, float pulseSpeed = 2f) {
            batchedCubes.Add(new BatchedCube(position, size, color, opacity, pulse, pulseSpeed));
        }

        public static void AddSphereToBatch(Vector3 position, float radius, Color color, float opacity = 1f, bool pulse = false, float pulseSpeed = 2f, int segments = 16) {
            batchedSpheres.Add(new BatchedSphere(position, radius, color, opacity, pulse, pulseSpeed,segments));
        }

        /// <summary>
        /// Renders all batched lines,cubes, or spheres using Unity's GL drawing API.
        /// Each line may have individual color, opacity, and optional pulse animation settings.
        /// This method should be called after <see cref="BeginBatch"/> and one or more calls to <see cref="AddLineToBatch"/> or <see cref="AddCubeToBatch"/> or <see cref="AddSphereToBatch"/>.
        /// </summary>
        public static void EndBatch(){
            if(batchedLines.Count == 0 && batchedCubes.Count == 0 && batchedSpheres.Count == 0)
                return;

            CreateLineMaterial();
            glDrawMaterial.SetPass(0);

            GL.PushMatrix();
            GL.MultMatrix(Matrix4x4.identity);
            GL.Begin(GL.LINES);

            foreach (var line in batchedLines){
                Color finalColor = line.baseColor;

                if(line.pulse){
                    float angularFrequency = Mathf.PI * 2f * line.pulseSpeed;
                    float t = Time.time * angularFrequency;
                    float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                    finalColor.a = Mathf.Clamp01(pulseAlpha * line.opacity);
                } else{
                    finalColor.a = line.opacity;
                }

                GL.Color(finalColor);
                GL.Vertex(line.start);
                GL.Vertex(line.end);
            }
            
            foreach (var cube in batchedCubes) {
                float angularFrequency = Mathf.PI * 2f * cube.pulseSpeed;
                float t = Time.time * angularFrequency;
                float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                //Color color = new Color(cube.color.r, cube.color.g, cube.color.b, Mathf.Clamp01(pulseAlpha * cube.opacity));
                DrawCube(cube.position, cube.size, cube.color,cube.opacity,cube.pulse,cube.pulseSpeed);
            }

            foreach (var sphere in batchedSpheres) {
                float angularFrequency = Mathf.PI * 2f * sphere.pulseSpeed;
                float t = Time.time * angularFrequency;
                float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                //Color color = new Color(sphere.color.r, sphere.color.g, sphere.color.b, Mathf.Clamp01(pulseAlpha * sphere.opacity));
                DrawSphere(sphere.position, sphere.radius, sphere.color,sphere.opacity,sphere.pulse,sphere.pulseSpeed,sphere.segments);
            }


            GL.End();
            GL.PopMatrix();
            
            batchedLines.Clear();
            batchedCubes.Clear();
            batchedSpheres.Clear();
        }


        /// <summary>
        /// Draws a colored line between two points using the GL class.
        /// <para>
        /// This method must be called within a rendering callback such as <c>OnRenderObject()</c> or <c>OnPostRender()</c>
        /// to ensure the line is properly rendered during the camera's rendering phase.
        /// Calling this outside of those methods (e.g., in Update) will have no visible effect.
        /// </para>
        /// <para>
        /// Usage example:
        /// <code>
        /// void OnRenderObject()
        /// {
        ///     GLDraw.DrawLine(startPosition, endPosition, Color.green);
        /// }
        /// </code>
        /// </para>
        /// </summary>
        /// <param name="start">World space start position of the line.</param>
        /// <param name="end">World space end position of the line.</param>
        /// <param name="color">Color of the line.</param>
        /// <param name="opacity">The transparency of the line</param>
        /// <param name="pulse">Add pulse effect to the lines</param>
        /// <param name="pulseSpeed">Pulse per second</param>
        public static void DrawLine(Vector3 start, Vector3 end, Color color, float opacity, bool pulse = false, float pulseSpeed = 2f){
            CreateLineMaterial();
            glDrawMaterial.SetPass(0);


            GL.PushMatrix();
            GL.MultMatrix(Matrix4x4.identity); // Use identity to draw in world space

            GL.Begin(GL.LINES);

            if(pulse){
                // Convert pulseSpeed to angular frequency (radians per second)
                float angularFrequency = Mathf.PI * 2f * pulseSpeed; // 2π * pulses/second
                float t = Time.time * angularFrequency;

                float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                color.a = pulseAlpha * opacity;
            } else{
                color.a = opacity;
            }

            GL.Color(color);

            GL.Vertex(start);
            GL.Vertex(end);

            GL.End();
            GL.PopMatrix();

        }

        /// <summary>
        /// Draws a wireframe cube at the given center position with the specified size and color.
        /// Optionally supports pulsing animation based on time.
        /// <para>
        /// This method must be called within a rendering callback such as <c>OnRenderObject()</c> or <c>OnPostRender()</c>
        /// to ensure the cube is properly rendered during the camera's rendering phase.
        /// Calling this outside of those methods (e.g., in Update) will have no visible effect.
        /// </para>
        /// <para>
        /// Usage example:
        /// <code>
        /// void OnRenderObject()
        /// {
        ///     // Draw a pulsing cube at (0, 1, 0) with size (2, 2, 2)
        ///       GLDraw.DrawCube(new Vector3(0, 1, 0), new Vector3(2, 2, 2), Color.cyan, 0.6f, pulse: true, pulseSpeed: 1.5f);
        /// }
        /// </code>
        /// </para>
        /// </summary>
        /// <param name="center">The center of the cube in world space.</param>
        /// <param name="size">The dimensions of the cube (width, height, depth).</param>
        /// <param name="color">The base color of the cube edges.</param>
        /// <param name="opacity">The alpha transparency value of the cube (0–1).</param>
        /// <param name="pulse">Whether to animate the cube's opacity using a pulse effect.</param>
        /// <param name="pulseSpeed">The speed of the pulse animation in cycles per second.</param>
        public static void DrawCube(Vector3 center, Vector3 size, Color color, float opacity = 1f, bool pulse = false, float pulseSpeed = 2f)
        { 
            if(batchedCubes.Count == 0){
                CreateLineMaterial(); // Ensure material is created
                glDrawMaterial.SetPass(0);

                GL.PushMatrix();
                GL.MultMatrix(Matrix4x4.identity); // Draw in world space

                GL.Begin(GL.LINES); 
            }

            
            // Apply pulse effect to alpha
            if(pulse){
                float angularFrequency = Mathf.PI * 2f * pulseSpeed;
                float t = Time.time * angularFrequency;
                float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                color.a = pulseAlpha * opacity;
            } else{
                color.a = opacity;
            }

            GL.Color(color);

            Vector3 half = size * 0.5f;

            // Define 8 corners of the cube
            Vector3[] corners = new Vector3[8];
            corners[0] = center + new Vector3(-half.x, -half.y, -half.z);
            corners[1] = center + new Vector3(half.x, -half.y, -half.z);
            corners[2] = center + new Vector3(half.x, -half.y, half.z);
            corners[3] = center + new Vector3(-half.x, -half.y, half.z);
            corners[4] = center + new Vector3(-half.x, half.y, -half.z);
            corners[5] = center + new Vector3(half.x, half.y, -half.z);
            corners[6] = center + new Vector3(half.x, half.y, half.z);
            corners[7] = center + new Vector3(-half.x, half.y, half.z);

            // Draw bottom face
            GL.Vertex(corners[0]);
            GL.Vertex(corners[1]);
            GL.Vertex(corners[1]);
            GL.Vertex(corners[2]);
            GL.Vertex(corners[2]);
            GL.Vertex(corners[3]);
            GL.Vertex(corners[3]);
            GL.Vertex(corners[0]);

            // Draw top face
            GL.Vertex(corners[4]);
            GL.Vertex(corners[5]);
            GL.Vertex(corners[5]);
            GL.Vertex(corners[6]);
            GL.Vertex(corners[6]);
            GL.Vertex(corners[7]);
            GL.Vertex(corners[7]);
            GL.Vertex(corners[4]);

            // Draw vertical lines
            GL.Vertex(corners[0]);
            GL.Vertex(corners[4]);
            GL.Vertex(corners[1]);
            GL.Vertex(corners[5]);
            GL.Vertex(corners[2]);
            GL.Vertex(corners[6]);
            GL.Vertex(corners[3]);
            GL.Vertex(corners[7]);

            if(batchedCubes.Count == 0){
                GL.End();
                GL.PopMatrix();
            }
        }


        /// <summary>
        /// Draws a wireframe sphere at the specified world position using Unity's GL immediate mode rendering.
        /// <para>
        /// This method must be called within a rendering callback such as <c>OnRenderObject()</c> or <c>OnPostRender()</c>
        /// to ensure the sphere is properly rendered during the camera's rendering phase.
        /// Calling this outside of those methods (e.g., in Update) will have no visible effect.
        /// </para>
        /// <para>
        /// Usage example:
        /// <code>
        /// void OnRenderObject()
        /// {
        ///     GLDraw.DrawSphere(position, 0.5, Color.red, 1);
        /// }
        /// </code>
        /// </para>
        /// </summary>
        /// <param name="center">The center position of the sphere in world space.</param>
        /// <param name="radius">The radius of the sphere.</param>
        /// <param name="color">The color of the sphere lines.</param>
        /// <param name="opacity">The opacity of the sphere lines, ranging from 0 (transparent) to 1 (fully opaque).</param>
        /// <param name="segments">The number of segments used to approximate the sphere. Higher values result in a smoother sphere.</param>
        public static void DrawSphere(Vector3 center, float radius, Color color, float opacity, bool pulse = false, float pulseSpeed = 2f, int segments = 8){
            if(batchedSpheres.Count == 0){
                CreateLineMaterial();
                glDrawMaterial.SetPass(0);

                GL.PushMatrix();
                GL.MultMatrix(Matrix4x4.identity); // World space
            
                GL.Begin(GL.LINES);
            }
            
            // Apply pulse effect to alpha
            if(pulse){
                float angularFrequency = Mathf.PI * 2f * pulseSpeed;
                float t = Time.time * angularFrequency;
                float pulseAlpha = Mathf.Lerp(0.2f, 1f, (Mathf.Sin(t) * 0.5f) + 0.5f);
                color.a = pulseAlpha * opacity;
            } else{
                color.a = opacity;
            }

            GL.Color(color);

            // Draw latitude lines
            for (int lat = 0; lat <= segments; lat++){
                float latAngle = Mathf.PI * (float) lat / segments - Mathf.PI / 2f;
                float y = Mathf.Sin(latAngle);
                float r = Mathf.Cos(latAngle);

                for (int lon = 0; lon < segments; lon++){
                    float lonAngle1 = Mathf.PI * 2f * lon / segments;
                    float lonAngle2 = Mathf.PI * 2f * (lon + 1) / segments;

                    Vector3 p1 = center + new Vector3(Mathf.Cos(lonAngle1) * r, y, Mathf.Sin(lonAngle1) * r) * radius;
                    Vector3 p2 = center + new Vector3(Mathf.Cos(lonAngle2) * r, y, Mathf.Sin(lonAngle2) * r) * radius;

                    GL.Vertex(p1);
                    GL.Vertex(p2);
                }
            }

            // Draw longitude lines
            for (int lon = 0; lon < segments; lon++){
                float lonAngle = Mathf.PI * 2f * lon / segments;

                for (int lat = 0; lat < segments; lat++){
                    float latAngle1 = Mathf.PI * lat / segments - Mathf.PI / 2f;
                    float latAngle2 = Mathf.PI * (lat + 1) / segments - Mathf.PI / 2f;

                    Vector3 p1 = center + new Vector3(Mathf.Cos(lonAngle) * Mathf.Cos(latAngle1), Mathf.Sin(latAngle1), Mathf.Sin(lonAngle) * Mathf.Cos(latAngle1)) * radius;
                    Vector3 p2 = center + new Vector3(Mathf.Cos(lonAngle) * Mathf.Cos(latAngle2), Mathf.Sin(latAngle2), Mathf.Sin(lonAngle) * Mathf.Cos(latAngle2)) * radius;

                    GL.Vertex(p1);
                    GL.Vertex(p2);
                }
            }

            if(batchedSpheres.Count == 0){
                GL.End();
                GL.PopMatrix();
            }
        }

        #endregion

        #region Private & Protected Methods

        /// <summary>
        /// Creates and configures a material for rendering GL lines and shapes if it does not already exist.
        /// </summary>
        /// <remarks>
        /// This material uses the "Hidden/Internal-Colored" shader (or falls back to "Unlit/Color" if not found),
        /// and is configured for alpha blending, no culling, no depth writing, and always passing the depth test.
        /// It is hidden and not saved with the scene or assets.
        /// </remarks>
        private static void CreateLineMaterial(){
            if(glDrawMaterial == null){
                Shader shader = Shader.Find("Hidden/Internal-Colored");
                if(shader == null){
                    shader = Shader.Find("Unlit/Color"); // Fallback shader
                }

                glDrawMaterial = new Material(shader) {hideFlags = HideFlags.HideAndDontSave};

                glDrawMaterial.SetInt("_SrcBlend", (int) UnityEngine.Rendering.BlendMode.SrcAlpha);
                glDrawMaterial.SetInt("_DstBlend", (int) UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                glDrawMaterial.SetInt("_Cull", (int) UnityEngine.Rendering.CullMode.Off);
                glDrawMaterial.SetInt("_ZWrite", 0);
                glDrawMaterial.SetInt("_ZTest", (int) UnityEngine.Rendering.CompareFunction.Always);
            }
        }

        #endregion


        #region Event Trigger Methods

        #endregion

        private struct BatchedLine{
            public Vector3 start;
            public Vector3 end;
            public Color baseColor;
            public float opacity;
            public bool pulse;
            public float pulseSpeed;

            public BatchedLine(Vector3 start, Vector3 end, Color color, float opacity, bool pulse, float pulseSpeed){
                this.start = start;
                this.end = end;
                this.baseColor = color;
                this.opacity = opacity;
                this.pulse = pulse;
                this.pulseSpeed = pulseSpeed;
            }
        }

        private struct BatchedCube {
            public Vector3 position;
            public Vector3 size;
            public Color color;
            public float opacity;
            public bool pulse;
            public float pulseSpeed;

            public BatchedCube(Vector3 position, Vector3 size, Color color, float opacity, bool pulse, float pulseSpeed) {
                this.position = position;
                this.size = size;
                this.color = color;
                this.opacity = opacity;
                this.pulse = pulse;
                this.pulseSpeed = pulseSpeed;
            }
        }

        private struct BatchedSphere {
            public Vector3 position;
            public float radius;
            public Color color;
            public float opacity;
            public bool pulse;
            public float pulseSpeed;
            public int segments;

            public BatchedSphere(Vector3 position, float radius, Color color, float opacity, bool pulse, float pulseSpeed, int segments) {
                this.position = position;
                this.radius = radius;
                this.color = color;
                this.opacity = opacity;
                this.pulse = pulse;
                this.pulseSpeed = pulseSpeed;
                this.segments = segments;
            }
        }


    }


}