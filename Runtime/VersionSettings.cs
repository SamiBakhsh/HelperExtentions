using UnityEngine;

namespace HelperExtensions{
    [CreateAssetMenu(fileName = "VersionSettings", menuName = "Project/Version Settings")]
    public class VersionSettings : ScriptableObject{

        #region Public Fields

        [Tooltip("Minimum required version for this build.\n" + "Use standard semantic versioning: Major.Minor.Patch[-Label.Number]\n" + "Examples: 2.0.0, 2.0.0-alpha.1, 2.0.0-beta.3, 2.0.0-rc.2")]
        public string minimumRequiredVersion = "1.0.0-alpha.1";

        [HideInInspector] public string currentBuildVersion = "0.0.0";

        public static VersionSettings Instance
        {
            get
            {
                if(_instance == null){
                    _instance = Resources.Load<VersionSettings>("VersionSettings");
                    if(_instance == null){
                        Debug.LogError("VersionSettings.asset not found in Resources folder! Create one via 'Assets → Create → Project → Version Settings' and place it in a Resources folder.");
                    }
                }

                return _instance;
            }
        }

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        private static VersionSettings _instance;

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        #endregion

        #region Public Methods

        #endregion

        #region Private & Protected Methods

        private void OnValidate(){
            if(!VersionChecker.IsValidVersion(minimumRequiredVersion)){
                Debug.LogError($"Invalid minimumRequiredVersion: '{minimumRequiredVersion}' in {name}. " + "It must follow semantic versioning (Major.Minor.Patch[-Label.Number])");
            }
        }

        #endregion

        #region Event Trigger Methods

        #endregion

    }

}