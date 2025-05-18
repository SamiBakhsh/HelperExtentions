using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HelperExtensions
{
    /// <summary>
    /// The LoadingCircle ia a class that controls the rotation of a UI element.
    /// </summary>
    /// <remarks>
    /// First, make the background image. Create a new UI Image object (Gameobject > UI > Image) call it �Loading Circle�. On the Image Component set the Source Image to the circle ring image .
    ///Once you have done that you will duplicate it. Rename the duplicated gameobject to �Progress�, make it a child of the �Loading Circle� gameobject and change its anchor points to stretch on both the X & Y axis. Change it�s colour to something you want.
    ///On the �Progress� gameobject change the Image Type on the Image Component to �Filled�, set the Fill Amount as 0.1, and ensure Fill Method is �Radial 360�.
    ///All you need to do now is assign this script to the �Progress� gameobject and you should have a working animation.
    /// </remarks>
    public class LoadingCircleAnimation : MonoBehaviour
    {

        #region Public Fields
        private RectTransform rectComponent;
        #endregion

        #region Serialized Fields
        [SerializeField]private float rotateSpeed = 200f;

        #endregion

        #region Private & Protected Fields

        #endregion


        #region Constructors

        #endregion

        #region Unity Methods
        private void Start()
        {
            rectComponent = GetComponent<RectTransform>();
        }

        private void Update()
        {
            rectComponent.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);
        }
        #endregion


        #region Public Methods

        #endregion

        #region Private & Protected Methods

        #endregion


        #region Event Trigger Methods

        #endregion

    }
}
