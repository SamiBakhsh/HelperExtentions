using System.IO;
using UnityEditor;
using UnityEngine;

namespace HelperExtensions{
    [InitializeOnLoad]
    public class VersioningTool{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        private static string baseProductName = "HelperExtensions"; //<---- Your application name here

        private static string lastBaseVersion = "";

        private static bool IsToolEnabled;
        #endregion

        #region Constructors

        static VersioningTool(){

            IsToolEnabled = EditorPrefs.GetBool("IsToolEnabled", false);
            
            // Runs automatically in editor to detect base version changes
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
        }

        #endregion

        #region Unity Methods

        #endregion

        #region Menu Items
        [MenuItem("Tools/VersioningTool/Enable Versioning Tool",priority=0)]
        private static void MenuEnableVersioningTool(){
            IsToolEnabled = !IsToolEnabled;
            EditorPrefs.SetBool("IsToolEnabled", IsToolEnabled);

            //If the tool is enabled, check for versioning settings asset. If it dose not exist create one.
            if(IsToolEnabled){
                CreateVersionSettingsAsset();
            }
            
            Menu.SetChecked($"Tools/VersioningTool/Enable Versioning Tool", IsToolEnabled);
            //Disable checks
            if(!IsToolEnabled){
                Menu.SetChecked($"Tools/VersioningTool/Alpha Version", false);
                Menu.SetChecked($"Tools/VersioningTool/Beta Version", false);
                Menu.SetChecked($"Tools/VersioningTool/Release Candidate Version", false);
                Menu.SetChecked($"Tools/VersioningTool/Release Version", false);
            } else{
                ValidateMenuItem("Alpha Version", "alpha");
                ValidateMenuItem("Beta Version", "beta");
                ValidateMenuItem("Release Candidate Version", "rc");
                ValidateMenuItem("Release Version", "");
            }
           
            
        }

        /// <summary>
        /// Ensures that a <c>VersionSettings</c> asset exists in the Resources folder.
        /// <para>If the asset is not found, this method creates a new one at <c>Assets/Resources/VersionSettings.asset</c>.</para>
        /// <para>Also ensures that the <c>Resources</c> folder exists before creating the asset.</para>
        /// </summary>
        private static void CreateVersionSettingsAsset(){

            var versionSettings = Resources.Load<VersionSettings>("VersionSettings");
            if(versionSettings == null){
                // Ensure the Resources folder exists
                string resourcesPath = "Assets/Resources";
                if (!Directory.Exists(resourcesPath))
                {
                    Directory.CreateDirectory(resourcesPath);
                    AssetDatabase.Refresh();
                }
                    
                // Path where asset will be created
                string assetPath = Path.Combine(resourcesPath, "VersionSettings.asset");

                VersionSettings asset = ScriptableObject.CreateInstance<VersionSettings>();
                AssetDatabase.CreateAsset(asset, assetPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                Debug.Log("VersionSettings asset created at " + assetPath);

                // Select it in Project window
                EditorUtility.FocusProjectWindow();
                Selection.activeObject = asset;
            }
        }

        [MenuItem("Tools/VersioningTool/Alpha Version")]
        private static void MenuAlphaVersion(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return;
            }
            SetAlphaVersion();
        }

        [MenuItem("Tools/VersioningTool/Beta Version")]
        private static void MenuBetaVersion(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return;
            }
            SetBetaVersion();
        }

        [MenuItem("Tools/VersioningTool/Release Candidate Version")]
        private static void MenuRCVersion(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return;
            }
            SetRCVersion();
        }

        [MenuItem("Tools/VersioningTool/Release Version")]
        private static void MenuReleaseVersion(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return;
            }
            SetReleaseVersion();
        }

        #endregion

        #region Menu Validation (for checkmarks)

        [MenuItem("Tools/VersioningTool/Alpha Version", true)]
        private static bool ValidateAlpha(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return false;
            }
            return ValidateMenuItem("Alpha Version", "alpha");
        }

        [MenuItem("Tools/VersioningTool/Beta Version", true)]
        private static bool ValidateBeta(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return false;
            }
            return ValidateMenuItem("Beta Version", "beta");
        }

        [MenuItem("Tools/VersioningTool/Release Candidate Version", true)]
        private static bool ValidateRC(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return false;
            }
            return ValidateMenuItem("Release Candidate Version", "rc");
        }

        [MenuItem("Tools/VersioningTool/Release Version", true)]
        private static bool ValidateRelease(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return false;
            }
            return ValidateMenuItem("Release Version", "");
        }

// Helper method to handle checkmarks
        private static bool ValidateMenuItem(string menuName, string type){
            string currentType = GetPreReleaseLabel(PlayerSettings.bundleVersion);
            Menu.SetChecked($"Tools/VersioningTool/{menuName}", currentType == type);
            return true;
        }

// Extracts pre-release label from bundle version: "2.0.0-alpha.3" -> "alpha"
        private static string GetPreReleaseLabel(string version){
            if(string.IsNullOrEmpty(version)) return "";
            string[] parts = version.Split('-');
            if(parts.Length < 2) return "";
            string[] labelParts = parts[1].Split('.');
            return labelParts[0].ToLower();
        }

        #endregion

        #region Public Methods

// ----------------- Version Setters -----------------

        public static string SetAlphaVersion(){
            int buildCount = EditorPrefs.GetInt("AlphaBuildCount", 0) + 1;
            EditorPrefs.SetInt("AlphaBuildCount", buildCount);

            string version = $"{GetBaseVersion()}-alpha.{buildCount}";
            PlayerSettings.bundleVersion = version;
            UpdateProductName();

            //Reset counters
            EditorPrefs.SetInt("BetaBuildCount", 0);
            EditorPrefs.SetInt("RCBuildCount", 0);

            Debug.Log($"[VersioningTool] Set version to {version} | Product name updated to {PlayerSettings.productName} Click 'Alpha Version' again to increment Alpha version");
            return version;
        }

        public static string SetBetaVersion(){
            int buildCount = EditorPrefs.GetInt("BetaBuildCount", 0) + 1;
            EditorPrefs.SetInt("BetaBuildCount", buildCount);

            string version = $"{GetBaseVersion()}-beta.{buildCount}";
            PlayerSettings.bundleVersion = version;
            UpdateProductName();

            //Reset counters
            EditorPrefs.SetInt("AlphaBuildCount", 0);
            EditorPrefs.SetInt("RCBuildCount", 0);

            Debug.Log($"[VersioningTool] Set version to {version} | Product name updated to {PlayerSettings.productName} Click 'Beta Version' again to increment Beta version");
            return version;
        }

        public static string SetRCVersion(){
            int buildCount = EditorPrefs.GetInt("RCBuildCount", 0) + 1;
            EditorPrefs.SetInt("RCBuildCount", buildCount);

            string version = $"{GetBaseVersion()}-rc.{buildCount}";
            PlayerSettings.bundleVersion = version;
            UpdateProductName();

            //Reset counters
            EditorPrefs.SetInt("AlphaBuildCount", 0);
            EditorPrefs.SetInt("BetaBuildCount", 0);

            Debug.Log($"[VersioningTool] Set version to {version} | Product name updated to {PlayerSettings.productName} Click 'Release Candidate Version' again to increment Release Candidate version");
            return version;
        }

        public static string SetReleaseVersion(){
            string version = GetBaseVersion();
            PlayerSettings.bundleVersion = version;
            UpdateProductName();

            //Reset counters
            EditorPrefs.SetInt("AlphaBuildCount", 0);
            EditorPrefs.SetInt("BetaBuildCount", 0);
            EditorPrefs.SetInt("RCBuildCount", 0);

            Debug.Log($"[VersioningTool] Set version to {version} | Product name updated to {PlayerSettings.productName}");
            return version;
        }

        #endregion

        #region Private & Protected Methods

        private static void Update(){
            if(!IsToolEnabled){
                //If Tool is not enabled return
                return;
            }
            string currentBase = GetBaseVersion();

            if(!VersionChecker.IsValidVersion(currentBase)){
                Debug.LogError($"Invalid bundleVersion: '{currentBase}'" + " It must follow semantic versioning (Major.Minor.Patch[-Label.Number])\n" + " Examples: 2.0.0, 2.0.0-alpha.1, 2.0.0-beta.3");
            }

            if(lastBaseVersion != currentBase){
                // Base version changed, reset counters
                EditorPrefs.SetInt("AlphaBuildCount", 0);
                EditorPrefs.SetInt("BetaBuildCount", 0);
                EditorPrefs.SetInt("RCBuildCount", 0);
                lastBaseVersion = currentBase;

                UpdateProductName();
                Debug.Log($"[VersioningTool] Base version is set to {currentBase}");
                Debug.Log("💡 To change pre-release label, use Tools → Build → Set Alpha, Beta, Release Candidate, or Release Version.");

            }
        }

        private static string GetBaseVersion(){
            string version = PlayerSettings.bundleVersion;
            string[] parts = version.Split('-'); // Handles string like "2.0.0-alpha.3"
            return parts[0];                     // returns "2.0.0"
        }

        private static void UpdateProductName(){
            // Replace dots with underscores and hyphens with underscores
            string sanitizedVersion = PlayerSettings.bundleVersion.Replace('.', '_');

            PlayerSettings.productName = $"{baseProductName}({sanitizedVersion})";
        }

        #endregion

        #region Event Trigger Methods

        #endregion

    }
}