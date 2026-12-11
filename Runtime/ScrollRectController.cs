using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.Scripting.LifecycleManagement;

namespace SAMI.ARMissionPlanning.Helpers{
    public static partial class ScrollRectController{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        #endregion

        #region Public Methods

        /// <summary>
        /// Scrolls the specified <see cref="ScrollRect"/> so the target button becomes visible or centered within the viewport.
        /// Supports optional animated scrolling, speed control, easing curves, and automatic cancellation when the user interacts with the ScrollRect.
        /// Invalid input, inactive buttons, or buttons outside the ScrollRect are safely ignored.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect that will be adjusted.</param>
        /// <param name="buttonRect">The RectTransform of the button to scroll into view.</param>
        /// <param name="centerItem">
        /// If true, centers the target button in the viewport.
        /// If false, scrolls only enough to ensure the button is fully visible.
        /// </param>
        /// <param name="animated">
        /// If true, scrolls smoothly over time; if false, snaps instantly to the target position.
        /// </param>
        /// <param name="speed">
        /// The speed of the animated scroll. Higher values result in faster movement.
        /// Ignored when <paramref name="animated"/> is false.
        /// </param>
        /// <param name="easeCurve">
        /// Optional easing curve applied to animated scrolling.
        /// If null, linear interpolation is used.
        /// </param>
        /// <remarks>
        /// Animation is automatically cancelled if the user drags, scrolls, or otherwise interacts with the ScrollRect during the animation.
        /// </remarks>
        /// <example>
        /// <code>
        /// // Instant snap, center item (default behavior)
        /// ScrollRectHelper.ScrollToButton(scrollRect, buttonRect);
        ///
        /// // Smooth animated scroll, centered, default easing
        /// ScrollRectHelper.ScrollToButton( scrollRect, buttonRect,animated: true, speed: 10f );
        ///
        /// // Smooth scroll with custom ease-in/ease-out curve
        /// ScrollRectHelper.ScrollToButton( scrollRect, buttonRect, animated: true, speed: 12f, centerItem: true, easeCurve: AnimationCurve.EaseInOut(0, 0, 1, 1) );
        ///
        /// // Scroll only enough to make the button visible (no centering)
        /// ScrollRectHelper.ScrollToButton(scrollRect, buttonRect, animated: true, speed: 15f, centerItem: false );
        ///
        /// // Instant snap, visible-only
        /// ScrollRectHelper.ScrollToButton( scrollRect, buttonRect, animated: false, centerItem: false );
        /// </code>
        /// </example>
        public static void ScrollToButton(ScrollRect scrollRect, RectTransform buttonRect,bool centerItem = true, bool animated = true, float speed = 10f, AnimationCurve easeCurve = null){
            if(scrollRect == null || buttonRect == null)
                return;

            if(!buttonRect.gameObject.activeInHierarchy)
                return;

            RectTransform content = scrollRect.content;
            RectTransform viewport = scrollRect.viewport;

            if(content == null || viewport == null)
                return;

            if(!buttonRect.IsChildOf(content))
                return;

            Canvas.ForceUpdateCanvases();

            // Validate anchors/pivots and log warnings if needed
            ValidateScrollRect(scrollRect, buttonRect);

            if(scrollRect.vertical){
                float? target = GetVerticalTarget(scrollRect, content, viewport, buttonRect, centerItem);

                if(target.HasValue)
                    ApplyScroll(scrollRect, target.Value, animated, speed, easeCurve, true);
            } else if(scrollRect.horizontal){
                float? target = GetHorizontalTarget(scrollRect, content, viewport, buttonRect, centerItem);

                if(target.HasValue)
                    ApplyScroll(scrollRect, target.Value, animated, speed, easeCurve, false);
            }
        }

        /// <summary>
        /// Validates the ScrollRect and target button anchors/pivots to detect potential configuration issues that could cause scrolling miscalculations.
        /// Logs warnings if anything looks potentially problematic.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect to validate.</param>
        /// <param name="buttonRect">The target button RectTransform.</param>
        public static void ValidateScrollRect(ScrollRect scrollRect, RectTransform buttonRect){
            if(scrollRect == null || scrollRect.content == null)
                return;

            RectTransform content = scrollRect.content;
            Vector2 pivot = content.pivot;
            Vector2 anchorMin = content.anchorMin;
            Vector2 anchorMax = content.anchorMax;

            if(scrollRect.vertical){
                if(pivot.y < 0.95f || pivot.y > 1.05f)
                    Debug.LogWarning($"[ScrollRectHelper] Vertical ScrollRect content pivot.y={pivot.y} may cause scrolling issues. Recommended: 1 (top).");

                if(anchorMin.y < 0.95f || anchorMax.y < 0.95f)
                    Debug.LogWarning($"[ScrollRectHelper] Vertical ScrollRect content anchors may cause issues. Recommended: Min.y=1, Max.y=1.");
            } else if(scrollRect.horizontal){
                if(pivot.x < -0.05f || pivot.x > 0.05f)
                    Debug.LogWarning($"[ScrollRectHelper] Horizontal ScrollRect content pivot.x={pivot.x} may cause scrolling issues. Recommended: 0 (left).");

                if(anchorMin.x < -0.05f || anchorMax.x < -0.05f)
                    Debug.LogWarning($"[ScrollRectHelper] Horizontal ScrollRect content anchors may cause issues. Recommended: Min.x=0, Max.x=0.");
            }

            // Optional: warn if target button pivot outside 0..1
            if(buttonRect != null){
                Vector2 targetPivot = buttonRect.pivot;
                if(targetPivot.x < 0f || targetPivot.x > 1f || targetPivot.y < 0f || targetPivot.y > 1f)
                    Debug.LogWarning($"[ScrollRectHelper] Target button pivot={targetPivot} is outside 0..1, which may cause unexpected alignment.");
            }
        }

        #endregion

        #region Private & Protected Methods

        /// <summary>
        /// Applies the calculated normalized scroll position to the ScrollRect, either instantly or by starting an animated transition.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect to modify.</param>
        /// <param name="target">The target normalized scroll position.</param>
        /// <param name="animated">Whether the scroll should be animated.</param>
        /// <param name="speed">The speed of the animation.</param>
        /// <param name="curve">Optional easing curve for the animation.</param>
        /// <param name="vertical">True if applying vertical scrolling; false for horizontal.</param>
        private static void ApplyScroll(ScrollRect scrollRect, float target, bool animated, float speed, AnimationCurve curve, bool vertical){
            if(!animated || speed <= 0f){
                SetScroll(scrollRect, target, vertical);
                return;
            }

            Runner.StartCoroutine(AnimateScroll(scrollRect, target, speed, curve, vertical));
        }

        /// <summary>
        /// Animates the ScrollRect toward the target normalized position using optional easing, automatically cancelling if user input is detected.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect being animated.</param>
        /// <param name="target">The target normalized scroll position.</param>
        /// <param name="speed">The speed multiplier for the animation.</param>
        /// <param name="curve">Optional easing curve; linear interpolation is used if null.</param>
        /// <param name="vertical">True for vertical scrolling; false for horizontal.</param>
        /// <returns>
        /// An IEnumerator used by a coroutine to perform the animated scrolling over time.
        /// </returns>
        /// <remarks>
        /// Uses unscaled delta time so animation is unaffected by time scale changes.
        /// </remarks>
        private static IEnumerator AnimateScroll(ScrollRect scrollRect, float target, float speed, AnimationCurve curve, bool vertical){
            float start = vertical ? scrollRect.verticalNormalizedPosition : scrollRect.horizontalNormalizedPosition;

            float t = 0f;

            while(scrollRect != null){
                // Cancel immediately if user interacts
                if(scrollRect.velocity.sqrMagnitude > 0.001f)
                    yield break;

                t += Time.unscaledDeltaTime * speed;
                float eval = curve != null ? curve.Evaluate(Mathf.Clamp01(t)) : t;
                float value = Mathf.Lerp(start, target, eval);

                SetScroll(scrollRect, value, vertical);

                if(Mathf.Abs(value - target) < 0.001f)
                    break;

                yield return null;
            }

            if(scrollRect != null)
                SetScroll(scrollRect, target, vertical);
        }

        /// <summary>
        /// Sets the ScrollRect's normalized scroll position while clamping the value to a valid range.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect to modify.</param>
        /// <param name="value">The normalized scroll value to apply.</param>
        /// <param name="vertical">True for vertical scrolling; false for horizontal.</param>
        private static void SetScroll(ScrollRect scrollRect, float value, bool vertical){
            value = Mathf.Clamp01(value);

            if(vertical)
                scrollRect.verticalNormalizedPosition = value;
            else
                scrollRect.horizontalNormalizedPosition = value;
        }

        /// <summary>
        /// Calculates the target vertical normalized scroll position required to either center the target element or ensure it is fully visible within the viewport.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect being evaluated.</param>
        /// <param name="content">The content RectTransform of the ScrollRect.</param>
        /// <param name="viewport">The viewport RectTransform.</param>
        /// <param name="target">The target element to scroll into view.</param>
        /// <param name="center">
        /// If true, calculates a position that centers the target in the viewport;
        /// otherwise calculates a position that ensures visibility.
        /// </param>
        /// <returns>
        /// The target vertical normalized position, or null if scrolling is not required.
        /// </returns>
        private static float? GetVerticalTarget(ScrollRect scrollRect, RectTransform content, RectTransform viewport, RectTransform target, bool center){
            float contentHeight = content.rect.height;
            float viewportHeight = viewport.rect.height;

            if(contentHeight <= viewportHeight)
                return null;

            // Get target position relative to content TOP
            Vector3[] corners = new Vector3[4];
            target.GetWorldCorners(corners);

            float targetTop = Mathf.Abs(content.InverseTransformPoint(corners[1]).y); // top-left
            float targetCenter = targetTop + target.rect.height * 0.5f;

            float desiredViewTop;

            if(center){
                desiredViewTop = targetCenter - viewportHeight * 0.5f;
            } else{
                float currentViewTop = (1f - scrollRect.verticalNormalizedPosition) * (contentHeight - viewportHeight);

                float targetBottom = targetTop + target.rect.height;

                if(targetTop < currentViewTop)
                    desiredViewTop = targetTop;
                else if(targetBottom > currentViewTop + viewportHeight)
                    desiredViewTop = targetBottom - viewportHeight;
                else
                    desiredViewTop = currentViewTop;
            }

            desiredViewTop = Mathf.Clamp(desiredViewTop, 0f, contentHeight - viewportHeight);

            // Convert TOP offset → normalized position
            return 1f - (desiredViewTop / (contentHeight - viewportHeight));
        }


        /// <summary>
        /// Calculates the target horizontal normalized scroll position required to either center the target element or ensure it is fully visible within the viewport.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect being evaluated.</param>
        /// <param name="content">The content RectTransform of the ScrollRect.</param>
        /// <param name="viewport">The viewport RectTransform.</param>
        /// <param name="target">The target element to scroll into view.</param>
        /// <param name="center">
        /// If true, calculates a position that centers the target in the viewport;
        /// otherwise calculates a position that ensures visibility.
        /// </param>
        /// <returns>
        /// The target horizontal normalized position, or null if scrolling is not required.
        /// </returns>
        private static float? GetHorizontalTarget(ScrollRect scrollRect, RectTransform content, RectTransform viewport, RectTransform target, bool center){
            float contentWidth = content.rect.width;
            float viewportWidth = viewport.rect.width;

            if(contentWidth <= viewportWidth)
                return null;

            // Get target position relative to content LEFT
            Vector3[] corners = new Vector3[4];
            target.GetWorldCorners(corners);

            float targetLeft = content.InverseTransformPoint(corners[0]).x; // bottom-left
            float targetCenter = targetLeft + target.rect.width * 0.5f;

            float desiredViewLeft;

            if(center){
                // Center the target in the viewport
                desiredViewLeft = targetCenter - viewportWidth * 0.5f;
            } else{
                // Only scroll enough to make target fully visible
                float currentViewLeft = scrollRect.horizontalNormalizedPosition * (contentWidth - viewportWidth);

                float targetRight = targetLeft + target.rect.width;

                if(targetLeft < currentViewLeft)
                    desiredViewLeft = targetLeft;
                else if(targetRight > currentViewLeft + viewportWidth)
                    desiredViewLeft = targetRight - viewportWidth;
                else
                    desiredViewLeft = currentViewLeft;
            }

            // Clamp to content bounds
            desiredViewLeft = Mathf.Clamp(desiredViewLeft, 0f, contentWidth - viewportWidth);

            // Convert to normalized horizontal position
            return desiredViewLeft / (contentWidth - viewportWidth);
        }


        /// <summary>
        /// Determines the vertical content offset required to make the target element fully visible within the viewport without centering.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect being evaluated.</param>
        /// <param name="contentHeight">The total height of the content.</param>
        /// <param name="viewportHeight">The height of the viewport.</param>
        /// <param name="target">The target element to reveal.</param>
        /// <returns>
        /// The vertical content offset needed to ensure visibility.
        /// </returns>
        private static float GetVisibleVerticalTop(ScrollRect scrollRect, float contentHeight, float viewportHeight, RectTransform target){
            float viewTop = (1f - scrollRect.verticalNormalizedPosition) * (contentHeight - viewportHeight);

            float targetTop = GetTopRelativeToContent(scrollRect.content, target);
            float targetBottom = targetTop + target.rect.height;

            if(targetTop < viewTop)
                return targetTop;
            if(targetBottom > viewTop + viewportHeight)
                return targetBottom - viewportHeight;

            return viewTop;
        }

        /// <summary>
        /// Determines the horizontal content offset required to make the target element fully visible within the viewport without centering.
        /// </summary>
        /// <param name="scrollRect">The ScrollRect being evaluated.</param>
        /// <param name="contentWidth">The total width of the content.</param>
        /// <param name="viewportWidth">The width of the viewport.</param>
        /// <param name="target">The target element to reveal.</param>
        /// <returns>
        /// The horizontal content offset needed to ensure visibility.
        /// </returns>
        private static float GetVisibleHorizontalLeft(ScrollRect scrollRect, float contentWidth, float viewportWidth, RectTransform target){
            float viewLeft = scrollRect.horizontalNormalizedPosition * (contentWidth - viewportWidth);

            float targetLeft = GetLeftRelativeToContent(scrollRect.content, target);
            float targetRight = targetLeft + target.rect.width;

            if(targetLeft < viewLeft)
                return targetLeft;
            if(targetRight > viewLeft + viewportWidth)
                return targetRight - viewportWidth;

            return viewLeft;
        }

        /// <summary>
        /// Calculates the top position of the target RectTransform relative to the ScrollRect content's local coordinate space.
        /// </summary>
        /// <param name="content">The content RectTransform.</param>
        /// <param name="target">The target RectTransform.</param>
        /// <returns>
        /// The vertical offset from the top of the content to the target element.
        /// </returns>
        private static float GetTopRelativeToContent(RectTransform content, RectTransform target){
            Vector3[] corners = new Vector3[4];
            target.GetWorldCorners(corners);
            return -content.InverseTransformPoint(corners[1]).y;
        }

        /// <summary>
        /// Calculates the left position of the target RectTransform relative to the ScrollRect content's local coordinate space.
        /// </summary>
        /// <param name="content">The content RectTransform.</param>
        /// <param name="target">The target RectTransform.</param>
        /// <returns>
        /// The horizontal offset from the left of the content to the target element.
        /// </returns>
        private static float GetLeftRelativeToContent(RectTransform content, RectTransform target){
            Vector3[] corners = new Vector3[4];
            target.GetWorldCorners(corners);
            return content.InverseTransformPoint(corners[0]).x;
        }

        #endregion

        #region Event Trigger Methods

        #endregion

        #region Internal class

        private class CoroutineRunner : MonoBehaviour{
        }

        [AutoStaticsCleanup]
        private static CoroutineRunner _runner;

        private static CoroutineRunner Runner
        {
            get
            {
                if(_runner != null) return _runner;

                GameObject go = new GameObject("ScrollRectController_Runner");
                Object.DontDestroyOnLoad(go);
                _runner = go.AddComponent<CoroutineRunner>();
                return _runner;
            }
        }

        #endregion

    }
}