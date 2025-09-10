
using System.Collections;
using MyBox;
using TMPro;
using UnityEngine;

namespace HelperExtensions
{
    /// <summary>
    /// Adds a scrolling effect to text for situations where the text dose not fit in viewing area. See Example below for how to use.
    /// </summary>
    /// <example>Create a an empty GameObject and add a UI <see cref="UnityEngine.UI.Image"/> component, scale the object to the wanted text view area. 
    /// Disable the raycast target field in the image component. 
    /// Add a <see cref="UnityEngine.UI.Mask"/> component and disable the SHow Mask Graphic field. 
    /// Then add a child empty GameObject and attach a <see cref="TextScroller"/> component. 
    /// A <see cref="TextMeshProUGUI"/> will automatically be added. Disable text wrapping and use as normal. </example>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextScroller : MonoBehaviour
    {


        #region Serialized Fields
        /// <summary>
        /// Speed at which the text scrolls.
        /// </summary>
        [SerializeField] private float scrollSpeed = 10f;
        /// <summary>
        /// Padding between original and duplicate text.
        /// </summary>
        [SerializeField] private float padding = 10f;

        [Tooltip("Use this if the container with is not constant")]
        [SerializeField] private bool overrideContainerWidth = false;

        [Tooltip("The maximum width the containing box can reach")]
        [ConditionalField(nameof(overrideContainerWidth))][SerializeField] private float maxContainerWidth;
        #endregion

        #region Private & Protected Fields
        /// <summary>
        /// Reference to the RectTransform of the parent (The View Port).
        /// </summary>
        private RectTransform containerRectTransform;
        /// <summary>
        /// Reference to the TextMeshProUGUI component.
        /// </summary>
        private TextMeshProUGUI myTextMesh;
        /// <summary>
        /// Duplicate TextMeshProUGUI for seamless scrolling.
        /// </summary>
        private TextMeshProUGUI duplicateTextMeshProUGUI;
        /// <summary>
        /// The width needed to fit the text.
        /// </summary>
        private float textWidth;
        /// <summary>
        /// The width of the viewport.
        /// </summary>
        private float containerWidth;
        /// <summary>
        /// The current position of the scroll.
        /// </summary>
        private float scrollPosition;

        /// <summary>
        /// Stores the last set text to flag to update scroll dimension if text changed.
        /// </summary>
        private string lastText;
        #endregion


        #region Unity Methods
        IEnumerator Start(){
            yield return new WaitForEndOfFrame();
            
            // Set up components
            myTextMesh = GetComponent<TextMeshProUGUI>();
            containerRectTransform = transform.parent.GetComponent<RectTransform>();
            myTextMesh.textWrappingMode = TextWrappingModes.NoWrap;
            myTextMesh.overflowMode = TextOverflowModes.Overflow;

            // Initialize dimensions
            textWidth = myTextMesh.preferredWidth;
            containerWidth = containerRectTransform.rect.width;

            // Create and set up the duplicate text
            CreateOrUpdateDuplicateText();
        }

        /// <summary>
        /// Updates the text if changed and scrolls the the text.
        /// </summary>
        private void LateUpdate()
        {
            if (!gameObject.activeInHierarchy || myTextMesh == null)
            {
                return;
            }
            if (!myTextMesh.text.Equals(lastText))
            {
                lastText = myTextMesh.text;
                CreateOrUpdateDuplicateText();
            }
            if (textWidth > (overrideContainerWidth? maxContainerWidth: containerWidth))
            {
                scrollPosition += scrollSpeed * Time.deltaTime;

                if (scrollPosition > textWidth + padding)
                {
                    scrollPosition -= textWidth + padding;
                }

                // Update positions to create seamless scrolling with padding
                float offset = -scrollPosition;
                myTextMesh.rectTransform.anchoredPosition = new Vector2(offset, myTextMesh.rectTransform.anchoredPosition.y);
                duplicateTextMeshProUGUI.rectTransform.anchoredPosition = new Vector2(offset + textWidth + padding, duplicateTextMeshProUGUI.rectTransform.anchoredPosition.y);
            }
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Creates a duplicate of the <see cref="TextMeshProUGUI"/> on attached to the same GameObject. The duplicate will then be used in the scroll effect for a seemless scrolling.
        /// This method is called on Start and whenever the text mesh of this Object is changed.
        /// </summary>
        private void CreateOrUpdateDuplicateText()
        {

            //Update dimentions
            textWidth = myTextMesh.preferredWidth;
            containerWidth = containerRectTransform.rect.width;
            //myTextMesh.rectTransform.anchoredPosition = Vector2.zero;
            scrollPosition = 0;

            //Check if container fits text
            if ((overrideContainerWidth ? maxContainerWidth : containerWidth) >= textWidth)
            {
                //No need for scroll effect
                if (duplicateTextMeshProUGUI != null)
                {
                    Destroy(duplicateTextMeshProUGUI.gameObject);
                }
                myTextMesh.rectTransform.anchoredPosition = new Vector2(0, myTextMesh.rectTransform.anchoredPosition.y);

                return;
            }

            // Instantiate a duplicate of the TextMeshProUGUI if it dose not exists
            if (duplicateTextMeshProUGUI == null)
            {
                GameObject duplicateTextObject = new GameObject("DuplicateText");
                duplicateTextObject.transform.parent = myTextMesh.transform.parent;
                duplicateTextObject.transform.localScale = Vector3.one;
                duplicateTextObject.transform.SetLocalPositionAndRotation(myTextMesh.rectTransform.localPosition, Quaternion.identity);
                duplicateTextMeshProUGUI = duplicateTextObject.AddComponent<TextMeshProUGUI>();
            }


            // Copy the settings from the original text
            duplicateTextMeshProUGUI.text = myTextMesh.text;
            duplicateTextMeshProUGUI.font = myTextMesh.font;
            duplicateTextMeshProUGUI.fontSize = myTextMesh.fontSize;
            duplicateTextMeshProUGUI.fontStyle = myTextMesh.fontStyle;
            duplicateTextMeshProUGUI.alignment = myTextMesh.alignment;
            duplicateTextMeshProUGUI.color = myTextMesh.color;
            duplicateTextMeshProUGUI.textWrappingMode = myTextMesh.textWrappingMode;
            duplicateTextMeshProUGUI.overflowMode = myTextMesh.overflowMode;


            // Copy RectTransform settings and adjust position for padding
            RectTransform duplicateRectTransform = duplicateTextMeshProUGUI.rectTransform;
            duplicateRectTransform.sizeDelta = myTextMesh.rectTransform.sizeDelta;
            duplicateRectTransform.anchoredPosition = new Vector2(textWidth + padding, myTextMesh.rectTransform.anchoredPosition.y);
            duplicateRectTransform.pivot = myTextMesh.rectTransform.pivot;
            duplicateRectTransform.anchorMin = myTextMesh.rectTransform.anchorMin;
            duplicateRectTransform.anchorMax = myTextMesh.rectTransform.anchorMax;


        }
        #endregion

    }

}

