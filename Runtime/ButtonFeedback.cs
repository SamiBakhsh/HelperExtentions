using MyBox;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions
{
    /// <summary>
    /// The ButtonFeedback class extends MonoBehaviour and implements several pointer event interfaces (IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler). It provides a customizable button behavior with visual and haptic feedback, supporting features such as hover and click animations, toggle functionality, and toggle group-based behavior.
    /// </summary>
    /// <remarks>For the script to function properly, add <see cref="ButtonFeedback"/> script in (Project Settings -> Script Excution Order) and make the excution time of this script before the default time (-20) is a good value.</remarks>
    [RequireComponent(typeof(Button))]
    public partial class ButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {

        #region Public Fields
        public bool IsButtonSelected => isButtonSelected;
        public bool IsToggle => isToggle;

        /// <summary>
        /// Public gettor for <see cref="defaultSprite"/>
        /// </summary>
        public Sprite DefaultSprite => defaultSprite;

        [AutoStaticsCleanup]
        public static event Action<string> ResetButtonEvent;

        /// <summary>
        /// Event invoked when pointer hover over the button.
        /// </summary>
        /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c> and other cases. See implimentation at <see cref="OnPointerEnter"/></remarks>
        public event Action HoverEnter;

        /// <summary>
        /// Event invoked when pointer hover over the button.
        /// </summary>
        /// <remarks>Contrary to <see cref="HoverEnter"/>, this event will always be called when hover is Entered</remarks>
        public event Action HoverEnterForced;

        /// <summary>
        /// Event invoked when pointer hover exits the button.
        /// </summary>
        /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c> and other cases. See implimentation at <see cref="OnPointerExit"/></remarks>
        public event Action HoverExit;

        /// <summary>
        /// Event invoked when pointer hover exits the button in all cases.
        /// </summary>
        /// <remarks>Contrary to <see cref="HoverExit"/>, this event will always be called when hover is exited</remarks>
        public event Action HoverExitForced;

        /// <summary>
        /// Event invoked when the button has been clicked Down.
        /// </summary>
        /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c></remarks>
        public event Action ButtonClickedDown;

        /// <summary>
        /// Event invoked when the button has been clicked Down. Returning press state.
        /// </summary>
        ///  /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c></remarks>
        public event Action<bool> ButtonClickedDownWState;

        /// <summary>
        /// Event invoked when the button has been clicked.
        /// </summary>
        /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c></remarks>
        public event Action ButtonClicked;

        /// <summary>
        /// Event invoked when the button has been clicked. Returning press state.
        /// </summary>
        ///  /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c></remarks>
        public event Action<bool> ButtonClickedWState;

        /// <summary>
        /// Event invoked when the button click up (Click Released).
        /// </summary>
        /// <remarks>Event will not be invoked in cases when <c>button.interactable = false</c></remarks>
        public event Action ButtonClickUp;

        /// <summary>
        /// Event invoked when the button got reset to defult state.
        /// </summary>
        public event Action ButtonSetToDefault;

        #endregion

        #region Serialized Fields
        [ReadOnly, SerializeField, TextArea(2, 4)]
        private string Note = "The ButtonFeedback script will reorder the OnClick events. The functionality will remain unchanged, but the methods will not be visible in the inspector upon Play.";

        /// <summary>
        /// Buttons with same ID will behave like a toggle group. When a button is selected, other buttons of the same ID will be deselected. Empty <see cref="groupID"/> will make the button work independently.
        /// </summary>
        [Tooltip("Buttons with same ID will behave like a toggle group. When a button is selected, other buttons of the same ID will be deselected. Empty groupID will make the button work independently.")]
        [SerializeField] private string groupID;

        [Tooltip("The alpha threshold specifies the minimum alpha a pixel must have for the event to considered a \"hit\" on the Image.\n \nAn value of 1 would cause only fully opaque pixels to register raycast events on the Image.\n \nRead/Write must be enabled in the advanced Texture Import Settings for the sprite and disabling atlassing for the sprite.")]
        [SerializeField, Range(0,1)] private float alphaHitTestMinimumThreshold; 
        [Space(10)]
        [MustBeAssigned][SerializeField] private Sprite defaultSprite;

        [Separator("On Hover")]

        /// <summary>
        /// Should hovering over this button be an additive image? Will enable <see cref="hoveredAdditive"/> field to asign a GameObject that will set active when hover.
        /// </summary>
        [Tooltip("Should hovering over this button be an additive image? Will enable hoveredAdditive field to asign a GameObject that will set active when hover.")]
        [SerializeField] bool isHoverAdditive;
        [ConditionalField(nameof(isHoverAdditive), inverse: true)][SerializeField] private Sprite hoveredSprite;
        /// <summary>
        /// Instead of changing the button sprite, will enable or disable <see cref="hoveredAdditive"/> game object. (Usally an outline bigger in size than the button.)
        /// </summary>
        [Tooltip("Instead of changing the button sprite, will enable or disable hoveredAdditive game object. (Usally an outline bigger in size than the button.)")]
        [ConditionalField(nameof(isHoverAdditive))][SerializeField] private GameObject hoveredAdditive;

        [Space(10)]
        /// <summary>
        /// Should the controller vibrate on hover?
        /// </summary>
        [SerializeField] bool vibrateOnHover = true;

        /// <summary>
        /// If entered, changes the button text when hovering. The button must have a <see cref="TextMeshProUGUI"/> component as a child
        /// </summary>
        [Tooltip("(Optional) If entered, changes the button text when hovering. The button must have a TextMeshProUGUI component as a child")]
        [SerializeField] private string alternateHoverText;

        [Separator("On Click")]
        /// <summary>
        /// Should hovering over this button be an additive image? Will enable <see cref="clickedAdditive"/> field to asign a GameObject that will set active when hover.
        /// </summary>
        [Tooltip("Should hovering over this button be an additive image? Will enable clickedAdditive field to asign a GameObject that will set active when hover.")]
        [SerializeField] bool isClickedAdditive;
        [SerializeField] private Sprite clickedSprite;
        /// <summary>
        /// Instead of changing the button sprite, will enable or disable <see cref="clickedAdditive"/> game object. (Usally an outline bigger in size than the button.)
        /// </summary>
        [Tooltip("Instead of changing the button sprite, will enable or disable clickedAdditive game object. (Usally an outline bigger in size than the button.)")]
        [ConditionalField(nameof(isClickedAdditive))][SerializeField] private GameObject clickedAdditive;

        [Separator]
        /// <summary>
        /// If true, the button will work as a toggle (Has On/Off state) where the butten will retain the <see cref="clickedSprite"/> untill clicked again.
        /// </summary>
        [Tooltip("If true, the button will work as a toggle (Has On/Off state) where the butten will retain the clickedSprite untill clicked again.")]
        [SerializeField] private bool isToggle;

        /// <summary>
        /// If true, the button will be toggled on start.
        /// </summary>
        [Tooltip("If true, the button will be toggled on start.")]
        [SerializeField,ConditionalField(nameof(isToggle))] private bool selectedByDefault;

        /// <summary>
        /// Will disable the ability to click the same button to deselect. Will only be unselected when another button of the same <see cref="groupID"/> is clicked.
        /// </summary>
        [Tooltip("Will disable the ability to click the same button to deselect. Will only be unselected when another button of the same groupID is clicked.")]
        [ConditionalField(nameof(isToggle))][SerializeField] bool disableDeselect;

        #region Animation fields
        /// <summary>
        /// Should the button animate scale when hovered?
        /// </summary>
        [Foldout("Animation")][SerializeField] private bool scaleOnHover;
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SerializeField][OverrideLabel("Duration")] private float hoverAnimDuration = 0.08f;
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SerializeField][OverrideLabel("Delay")] private float hoverAnimDelay;
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SerializeField][OverrideLabel("Scale Up By")] private float hoverScaleAmount = 0.05f;
        /// <summary>
        /// Visit <see href="https://easings.net/">easings.net</see> For easing cheat cheet.
        /// </summary>
        [Tooltip("Visit www.easings.net For easing cheat cheet.")]
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SearchableEnum][SerializeField] private LeanTweenType hoverEnterEasing;
        /// <summary>
        /// Visit <see href="https://easings.net/">easings.net</see> For easing cheat cheet.
        /// </summary>
        [Tooltip("Visit www.easings.net For easing cheat cheet.")]
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SearchableEnum][SerializeField] private LeanTweenType hoverExitEasing;
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover), nameof(isHoverAdditive))][SerializeField][OverrideLabel("Scale Additive Hover?")] private bool additiveHoverScale;
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover), nameof(isClickedAdditive))][SerializeField][OverrideLabel("Scale Additive Clicked?")] private bool additiveClickedScale;
        /// <summary>
        /// Child Game Objects to exclude from animations.
        /// </summary>
        [Tooltip("Child Game Objects to exclude from animations.")]
        [Foldout("Animation")][ConditionalField(nameof(scaleOnHover))][SerializeField] private GameObject[] excludedAnimObjects;

        #endregion

        /// <summary>
        /// Returns if the pointer is over the button or not.
        /// </summary>
        private bool isPointerOver;
        #endregion

        #region Private & Protected Fields
        /// <summary>
        /// Event called when the btton is clicked
        /// </summary>
        [AutoStaticsCleanup]
        static private event Action<string, ButtonFeedback> buttonClickedEvent;

        /// <summary>
        /// Returns if this button is selected or not.
        /// </summary>
        private bool isButtonSelected;

        /// <summary>
        /// The original text of the button.
        /// Gets set automatically to the UI button text if a <see cref="alternateHoverText"/> exist.
        /// </summary>
        private string originalText;

        /// <summary>
        /// The <see cref="Button"/> component of this <see cref="ButtonFeedback"/>
        /// </summary>
        private Button button;

        /// <summary>
        /// Reference to the button background image
        /// </summary>
        private Image buttonBackground;

        /// <summary>
        /// Reference to the button text if exist.
        /// </summary>
        TextMeshProUGUI buttonTextMesh;

        /// <summary>
        /// State to keep track of button interactable to be updated at EarlyUpdate
        /// </summary>
        private bool interactbleState;

        #endregion



        #region Unity Methods
        void Awake()
        {
            buttonClickedEvent += ButtonClickedEventHandler;
            ResetButtonEvent += ResetButton;

            InitializeButton();
        }

        void OnDisable()
        {
            if (!IsToggle)
            {
                isPointerOver = false;
                SetButtonDefault();
            }

        }

        void OnDestroy()
        {
            buttonClickedEvent -= ButtonClickedEventHandler;
            ResetButtonEvent -= ResetButton;

        }

#if UNITY_EDITOR
        /// <summary>
        /// Editor-only function that Unity calls when the script is loaded or a value changes in the Inspector.
        /// </summary>
        void OnValidate()
        {
            GetComponent<Image>().sprite = defaultSprite;
        }
#endif

        #endregion

        #region Public Methods

        public static void ResetGroupID(ButtonFeedback buttonFeedback){
            ResetButtonEvent?.Invoke(buttonFeedback.groupID);
        }


        /// <summary>
        /// Called by event system when mouse hover over this UI object
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            HoverEnterForced?.Invoke();

            if (!button.interactable) return;

            isPointerOver = true;
            if (isButtonSelected && !isToggle)
            {
                return;
            }
            else if (isButtonSelected && isToggle && disableDeselect)
            {
                return;
            }

            if (scaleOnHover)
            {
                LeanTween.scale(gameObject, Vector3.one * (1f + hoverScaleAmount), hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverEnterEasing);

                if (!additiveHoverScale && hoveredAdditive != null)
                {
                    LeanTween.scale(hoveredAdditive, Vector3.one * (1f - hoverScaleAmount), hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverEnterEasing);
                }
                if (!additiveClickedScale && clickedAdditive != null)
                {
                    LeanTween.scale(clickedAdditive, Vector3.one * (1f - hoverScaleAmount), hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverEnterEasing);
                }

                foreach (GameObject child in excludedAnimObjects)
                {
                    LeanTween.scale(child, Vector3.one * (1f - hoverScaleAmount), hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverEnterEasing);

                }
            }

            Vibrate();

            if (isButtonSelected && isToggle)
            {
                return;
            }
            SetButtonHover();
            HoverEnter?.Invoke();
            
        }


        /// <summary>
        /// Called by event system when mouse exit hover over this UI object
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerExit(PointerEventData eventData)
        {

            isPointerOver = false;

            HoverExitForced?.Invoke();

            if (!button.interactable) return;


            if (isButtonSelected && !isToggle)
            {
                return;
            }
            else if (!isToggle)
            {
                SetButtonDefault();
            }
            else if (isButtonSelected && isToggle && disableDeselect)
            {
                return;
            }
            else if (isToggle && !isButtonSelected)
            {
                buttonBackground.sprite = defaultSprite;
            }

            if (isHoverAdditive)
            {
                hoveredAdditive.SetActive(false);
            }



            if (scaleOnHover)
            {
                LeanTween.scale(gameObject, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                if (!additiveHoverScale && hoveredAdditive != null)
                {
                    LeanTween.scale(hoveredAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                }
                if (!additiveClickedScale && clickedAdditive != null)
                {
                    LeanTween.scale(clickedAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                }

                foreach (GameObject child in excludedAnimObjects)
                {
                    LeanTween.scale(child, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                }
            }

            if (isButtonSelected && isToggle)
            {
                return;
            }

            HoverExit?.Invoke();

        }

        /// <summary>
        /// Called by event system when mouse click down on this UI object
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerDown(PointerEventData eventData)
        {

            if (!button.interactable) return;

            ButtonClickedDown?.Invoke();
            ButtonClickedDownWState?.Invoke(isButtonSelected);
        }

        private void OnPointerClick()
        {

            if (!button.interactable) return;

            if (isToggle && isButtonSelected && !disableDeselect)
            {
                //Button is already selected so deselect
                SetButtonDefault();
            }
            else
            {
                //Make button selected
                SetButtonClicked();
            }

            ButtonClicked?.Invoke();
            ButtonClickedWState?.Invoke(isButtonSelected);

            OnPointerUp();
        }

        /// <summary>
        /// Called when the mouse button is released.
        /// </summary>
        /// <param name="eventData"></param>
        private void OnPointerUp()
        {
            if (!button.interactable) return;


            if (!isToggle)
            {
                isButtonSelected = false;
                if (isPointerOver)
                {
                    //Mouse still over the button
                    SetButtonHover();
                }
                else
                {
                    //Mouse not over button
                    SetButtonDefault();

                }
            }

            ButtonClickUp?.Invoke();
        }

        /// <summary>
        /// Sets the button image to the clicked sprite image
        /// </summary>
        public void SetButtonClicked()
        {
            //Initialize Button if needed
            if (button == null)
            {
                InitializeButton();
            }

            //Button color transition will apply a dark shade in all cases
            if (clickedSprite != null)
            {
                buttonBackground.sprite = clickedSprite;
            }

            if (isClickedAdditive)
            {
                clickedAdditive.SetActive(true);
                if (IsToggle && clickedSprite != null)
                {
                    buttonBackground.sprite = clickedSprite;
                }
                else
                {
                    buttonBackground.sprite = isPointerOver && hoveredSprite != null ? hoveredSprite : defaultSprite;
                }
            }
            isButtonSelected = true;
            OnButtonClicked();
            if (isHoverAdditive && !isToggle && !isPointerOver)
            {
                hoveredAdditive.SetActive(false);
            }

        }

        /// <summary>
        /// Sets the button image to the default sprite image
        /// </summary>
        public void SetButtonDefault(bool forceSet = false)
        {
            //Initialize Button if needed
            if (button == null)
            {
                InitializeButton();
            }

            if (defaultSprite is null) return;


            buttonBackground.sprite = isPointerOver && hoveredSprite != null && !forceSet ? hoveredSprite : defaultSprite;

            //reset button text to original if changed while hovering
            if (!string.IsNullOrEmpty(alternateHoverText))
            {
                buttonTextMesh.text = originalText;
            }

            isButtonSelected = false;
            if (isHoverAdditive && !isToggle && !isPointerOver)
            {
                hoveredAdditive.SetActive(false);
            }
            if (isClickedAdditive)
            {
                clickedAdditive.SetActive(false);
            }

            ButtonSetToDefault?.Invoke();

        }

        /// <summary>
        /// Sets the interactable field of the <see cref="button"/>
        /// </summary>
        /// <param name="value">The value to set the interactable value to.</param>
        public void SetButtonInteractableTo(bool value)
        {
            //Initialize Button if needed
            if (button == null)
            {
                InitializeButton();
            }

            button.interactable = value;

            //If setting interactble to false reset the button sprite
            if(value == false)
            {
                SetButtonDefault(true);
            }
        }

        #endregion

        #region Private & Protected Methods
        
        /// <summary>
        /// Reset button to default state if <paramref name="_groupId"/> is a match.
        /// </summary>
        /// <param name="_groupId"></param>
        private void ResetButton(string _groupId){
            if(!_groupId.Equals(groupID)){
                return;
            }
            SetButtonDefault();

            //Reset scale
            if (scaleOnHover && !isPointerOver)
            {
                LeanTween.scale(gameObject, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                if (!additiveHoverScale && hoveredAdditive != null)
                {
                    LeanTween.scale(hoveredAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                }
                if (!additiveClickedScale && clickedAdditive != null)
                {
                    LeanTween.scale(clickedAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                }

                foreach (GameObject child in excludedAnimObjects)
                {
                    LeanTween.scale(child, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                }
            }
        }

        /// <summary>
        /// Initializes the button by setting up references.
        /// </summary>
        private void InitializeButton()
        {
            //Set button reference
            button = GetComponent<Button>();
           
            try
            {
                if(alphaHitTestMinimumThreshold != 0){
                    button.image.alphaHitTestMinimumThreshold = alphaHitTestMinimumThreshold;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Setting alphaHitTestMinimumThreshold on {name} failed: {e}");
            }

            AddPointerClickListiner();

            //Set buttonBackground reference
            buttonBackground = button.image;

            //Check if there is an alternate hover text, if yes, set the original text
            if (!string.IsNullOrEmpty(alternateHoverText))
            {
                buttonTextMesh = GetComponentInChildren<TextMeshProUGUI>();
                if (buttonTextMesh is not null)
                {
                    originalText = buttonTextMesh.text;
                }
                else
                {
                    Debug.LogWarning($"No TextMeshProUGUI found for button {name}. Removing alternateHoverText");
                    alternateHoverText = string.Empty;
                }
            }

            if(selectedByDefault){
                SetButtonClicked();
            }
        }

        /// <summary>
        /// Adds the OnPinterClick method to the button button.onClick event. Reordering the inspector assigned method to ensure that the OnPointerClick runs first.
        /// </summary>
        private void AddPointerClickListiner()
        {
            List<StoredUnityAction> storedActions = new List<StoredUnityAction>();

            StoreListeners(ref storedActions);

            RemoveListeners();

            button.onClick.AddListener( OnPointerClick );
            RestoreListeners(ref storedActions);

        }


        /// <summary>
        /// Stores both persistent and runtime listeners from the button.
        /// </summary>
        void StoreListeners(ref List<StoredUnityAction> storedActions)
        {
            StorePersistentListeners(ref storedActions);
            StoreRuntimeListeners(ref storedActions);
        }

        /// <summary>
        /// Uses reflection to capture persistent (Inspector‑assigned) listeners.
        /// </summary>
        void StorePersistentListeners(ref List<StoredUnityAction> storedActions)
{
    // Access the internal persistent calls.
    FieldInfo persistentCallsField = typeof(UnityEventBase)
        .GetField("m_PersistentCalls", BindingFlags.NonPublic | BindingFlags.Instance);
    if (persistentCallsField == null)
    {
        Debug.LogWarning("Could not find m_PersistentCalls field.");
        return;
    }
    object persistentCalls = persistentCallsField.GetValue(button.onClick);
    if (persistentCalls == null)
        return;

    // The persistentCalls object holds a list in m_Calls.
    FieldInfo callsField = persistentCalls.GetType()
        .GetField("m_Calls", BindingFlags.NonPublic | BindingFlags.Instance);
    if (callsField == null)
    {
        Debug.LogWarning("Could not find m_Calls field on persistentCalls.");
        return;
    }
    IList callsList = callsField.GetValue(persistentCalls) as IList;
    if (callsList == null)
        return;

    // Process each persistent call.
    foreach (var call in callsList)
    {
        if (call == null)
            continue;

        Type callType = call.GetType();
        FieldInfo targetField = callType.GetField("m_Target", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo methodNameField = callType.GetField("m_MethodName", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo modeField = callType.GetField("m_Mode", BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo argumentsField = callType.GetField("m_Arguments", BindingFlags.NonPublic | BindingFlags.Instance);

        if (targetField == null || methodNameField == null || modeField == null || argumentsField == null)
            continue;

        object persistentTarget = targetField.GetValue(call);
        string methodName = methodNameField.GetValue(call) as string;
        int modeValue = (int)modeField.GetValue(call);

        // Modes: 0 = EventDefined, 1 = Void, 2 = Object, 3 = Int, 4 = Float, 5 = String, 6 = Bool.
        bool hasParameter = (modeValue >= 2);
        object parameter = null;
        Type parameterType = null;
        
        if (hasParameter)
        {
            object arguments = argumentsField.GetValue(call);
            if (arguments != null)
            {
                Type argumentCacheType = arguments.GetType();
                
                // Get the parameter type from the UnityEvent's PersistentCall
                FieldInfo objectArgumentTypeField = argumentCacheType.GetField("m_ObjectArgumentAssemblyTypeName", BindingFlags.NonPublic | BindingFlags.Instance);
                string typeName = objectArgumentTypeField?.GetValue(arguments) as string;
                
                if (!string.IsNullOrEmpty(typeName))
                {
#if UNITY_6000_7_OR_NEWER
                    parameterType = Type.GetType(typeName, false) ??
                                     UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies()
                                             .SelectMany(a => a.GetTypes())
                                             .FirstOrDefault(t => t.FullName == typeName);
#else
                    parameterType = Type.GetType(typeName, false) ?? 
                                     AppDomain.CurrentDomain.GetAssemblies()
                                             .SelectMany(a => a.GetTypes())
                                             .FirstOrDefault(t => t.FullName == typeName);
#endif
                }
                
                switch (modeValue)
                {
                    case 2: // Object
                        FieldInfo objectArgField = argumentCacheType.GetField("m_ObjectArgument", BindingFlags.NonPublic | BindingFlags.Instance);
                        parameter = objectArgField?.GetValue(arguments);
                        break;
                    case 3: // Int
                        FieldInfo intArgField = argumentCacheType.GetField("m_IntArgument", BindingFlags.NonPublic | BindingFlags.Instance);
                        parameter = intArgField?.GetValue(arguments);
                        parameterType = typeof(int);
                        break;
                    case 4: // Float
                        FieldInfo floatArgField = argumentCacheType.GetField("m_FloatArgument", BindingFlags.NonPublic | BindingFlags.Instance);
                        parameter = floatArgField?.GetValue(arguments);
                        parameterType = typeof(float);
                        break;
                    case 5: // String
                        FieldInfo stringArgField = argumentCacheType.GetField("m_StringArgument", BindingFlags.NonPublic | BindingFlags.Instance);
                        parameter = stringArgField?.GetValue(arguments);
                        parameterType = typeof(string);
                        break;
                    case 6: // Bool
                        FieldInfo boolArgField = argumentCacheType.GetField("m_BoolArgument", BindingFlags.NonPublic | BindingFlags.Instance);
                        parameter = boolArgField?.GetValue(arguments);
                        parameterType = typeof(bool);
                        break;
                }
            }
        }

        if (persistentTarget != null && !string.IsNullOrEmpty(methodName))
        {
            MethodInfo method = null;
            
            if (hasParameter)
            {
                // Try to find the method with the exact parameter type if available
                if (parameterType != null)
                {
                    try
                    {
                        method = persistentTarget.GetType().GetMethod(
                            methodName,
                            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                            null,
                            new Type[] { parameterType },
                            null);
                    }
                    catch (AmbiguousMatchException)
                    {
                        // If there are multiple overloads, try to find the best match
                        foreach (MethodInfo m in persistentTarget.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                        {
                            if (m.Name == methodName && m.GetParameters().Length == 1 && 
                                m.GetParameters()[0].ParameterType == parameterType)
                            {
                                method = m;
                                break;
                            }
                        }
                    }
                }
                
                // If we couldn't find a method with the exact parameter type, try to find a compatible one
                if (method == null)
                {
                    foreach (MethodInfo m in persistentTarget.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (m.Name == methodName && m.GetParameters().Length == 1)
                        {
                            // Check if the parameter type is assignable
                            Type methodParamType = m.GetParameters()[0].ParameterType;
                            
                            if (parameter == null || 
                                (parameterType != null && methodParamType.IsAssignableFrom(parameterType)) ||
                                (parameter != null && methodParamType.IsAssignableFrom(parameter.GetType())))
                            {
                                method = m;
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                try
                {
                    method = persistentTarget.GetType().GetMethod(
                        methodName,
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                        null,
                        Type.EmptyTypes,
                        null);
                }
                catch (AmbiguousMatchException)
                {
                    foreach (MethodInfo m in persistentTarget.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (m.Name == methodName && m.GetParameters().Length == 0)
                        {
                            method = m;
                            break;
                        }
                    }
                }
            }

            if (method != null)
            {
                storedActions.Add(new StoredUnityAction(persistentTarget, method, hasParameter, parameter, parameterType));
            }
            else
            {
                Debug.LogWarning("Could not find method " + methodName + " on " + persistentTarget);
            }
        }
    }
}

        /// <summary>
        /// Uses reflection to capture runtime listeners from the internal call list.
        /// </summary>
        void StoreRuntimeListeners(ref List<StoredUnityAction> storedActions)
        {
            FieldInfo callsField = typeof(UnityEventBase)
                .GetField("m_Calls", BindingFlags.NonPublic | BindingFlags.Instance);
            if (callsField == null)
                return;
            object invokableList = callsField.GetValue(button.onClick);
            if (invokableList == null)
                return;
            FieldInfo runtimeCallsField = invokableList.GetType()
                .GetField("m_RuntimeCalls", BindingFlags.NonPublic | BindingFlags.Instance);
            if (runtimeCallsField == null)
                return;
            IList runtimeCalls = runtimeCallsField.GetValue(invokableList) as IList;
            if (runtimeCalls == null)
                return;

            // Retrieve the internal CachedInvokableCall generic type by name.
            Type cachedInvokableCallGeneric = typeof(UnityEventBase)
                .Assembly
                .GetType("UnityEngine.Events.CachedInvokableCall`1");

            foreach (var call in runtimeCalls)
            {
                if (call == null)
                    continue;
                Type callType = call.GetType();
                if (callType.IsGenericType &&
                    cachedInvokableCallGeneric != null &&
                    callType.GetGenericTypeDefinition() == cachedInvokableCallGeneric)
                {
                    FieldInfo targetField = callType.GetField("m_Target", BindingFlags.NonPublic | BindingFlags.Instance);
                    FieldInfo methodField = callType.GetField("m_Method", BindingFlags.NonPublic | BindingFlags.Instance);
                    FieldInfo argField = callType.GetField("m_Arg1", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (targetField != null && methodField != null && argField != null)
                    {
                        object callTarget = targetField.GetValue(call);
                        MethodInfo callMethod = methodField.GetValue(call) as MethodInfo;
                        object arg = argField.GetValue(call);
                        if (callTarget != null && callMethod != null)
                        {
                            storedActions.Add(new StoredUnityAction(callTarget, callMethod, true, arg));
                        }
                    }
                }
                else
                {
                    // For standard runtime delegates.
                    FieldInfo delegateField = callType.GetField("Delegate", BindingFlags.NonPublic | BindingFlags.Instance);
                    if (delegateField != null)
                    {
                        var del = delegateField.GetValue(call) as Delegate;
                        if (del != null)
                        {
                            foreach (var d in del.GetInvocationList())
                            {
                                storedActions.Add(new StoredUnityAction(d.Target, d.Method, false, null));
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes all onClick listeners from the button.
        /// Since RemoveAllListeners() does not clear persistent listeners, we replace the internal event.
        /// </summary>
        void RemoveListeners()
        {
            button.onClick.RemoveAllListeners();

            FieldInfo onClickField = typeof(Button).GetField("m_OnClick", BindingFlags.NonPublic | BindingFlags.Instance);
            if (onClickField != null)
            {
                onClickField.SetValue(button, new Button.ButtonClickedEvent());
            }
        }

        /// <summary>
        /// Re‑adds all stored listeners to the button's onClick event.
        /// </summary>
        void RestoreListeners(ref List<StoredUnityAction> storedActions)
        {
            foreach (var stored in storedActions)
            {
                // Create a local copy of the stored action to avoid closure issues
                var localStored = stored;
                button.onClick.AddListener(() => localStored.Invoke());
            }
        }
        
        


        /// <summary>
        /// Sets the button image to the hovered sprite image
        /// </summary>
        private void SetButtonHover()
        {
            if (hoveredSprite != null)
            {
                buttonBackground.sprite = hoveredSprite;
            }
            else if (!isButtonSelected)
            {
                buttonBackground.sprite = defaultSprite;
            }

            if (isHoverAdditive)
            {
                hoveredAdditive.SetActive(true);
            }

            //Set hover text if exist
            if (!string.IsNullOrEmpty(alternateHoverText))
            {
                buttonTextMesh.text = alternateHoverText;
            }


        }



        /// <summary>
        /// Slightly vibrates the <i>right</i> controller
        /// </summary>
        private void Vibrate(){
            //throw new NotImplementedException();
        }


        /// <summary>
        /// Disables other buttons of the same <paramref name="_groupId"/> if exist.
        /// </summary>
        /// <param name="_groupId">The group ID of the clicked button.</param>
        /// <param name="clickedButton">The button that was clicked.</param>
        private void ButtonClickedEventHandler(string _groupId, ButtonFeedback clickedButton)
        {
            if (string.IsNullOrEmpty(groupID)) return;

            //Initialize Button if needed
            if (button == null)
            {
                InitializeButton();
            }

            if (_groupId.Equals(groupID) && clickedButton != this)
            {
                SetButtonDefault();

                //Reset scale
                if (scaleOnHover && !isPointerOver)
                {
                    LeanTween.scale(gameObject, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                    if (!additiveHoverScale && hoveredAdditive != null)
                    {
                        LeanTween.scale(hoveredAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                    }
                    if (!additiveClickedScale && clickedAdditive != null)
                    {
                        LeanTween.scale(clickedAdditive, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);
                    }

                    foreach (GameObject child in excludedAnimObjects)
                    {
                        LeanTween.scale(child, Vector3.one, hoverAnimDuration).setDelay(hoverAnimDelay).setEase(hoverExitEasing);

                    }
                }
            }
        }


        #endregion

        #region Event Trigger Methods
        private void OnButtonClicked()
        {
            buttonClickedEvent?.Invoke(groupID, this);
        }
        #endregion

        private class StoredUnityAction
        {
            public object target;
            public MethodInfo method;
            public bool hasParameter;
            public object parameter;
            private Type parameterType; // Store the expected parameter type


            // Constructor for methods without parameters.
            public StoredUnityAction(object target, MethodInfo method)
                : this(target, method, false, null)
            { }

            // Constructor for methods that may have a parameter.
            public StoredUnityAction(object target, MethodInfo method, bool hasParameter, object parameter, Type parameterType = null)
            {
                this.target = target;
                this.method = method;
                this.hasParameter = hasParameter;
                this.parameter = parameter;
                this.parameterType = parameterType ?? 
                                     (hasParameter && method.GetParameters().Length > 0 ? method.GetParameters()[0].ParameterType : null);
            }

            /// <summary>
            /// Invokes the stored method, passing the cached parameter if needed.
            /// </summary>
            public void Invoke()
            {
                try
                {
                    if (hasParameter)
                    {
                        method.Invoke(target, new object[] { parameter });
                    }
                    else
                    {
                        method.Invoke(target, null);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("Error invoking stored action: " + ex);
                }
            }
        }
    }
}
