using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HelperExtensions{
    [CustomEditor(typeof(VersionSettings))]

    public class VersionSettingsEditor : Editor{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        private Texture2D greenCheckIcon;
        private Texture2D redErrorIcon;

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        private void OnEnable(){
            // Try to load built-in icons
            greenCheckIcon = EditorGUIUtility.IconContent("lightMeter/greenLight").image as Texture2D;
            redErrorIcon = EditorGUIUtility.IconContent("console.erroricon").image as Texture2D;

            // Fallback: small colored textures if icons fail
            if(greenCheckIcon == null) greenCheckIcon = CreateColoredTexture(Color.green);
            if(redErrorIcon == null) redErrorIcon = CreateColoredTexture(Color.red);
        }

        private Texture2D CreateColoredTexture(Color color){
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }

        #endregion

        #region Public Methods

        public override void OnInspectorGUI(){
            VersionSettings settings = (VersionSettings) target;

            DrawDefaultInspector();

            // Validate minimumRequiredVersion
            bool minValid = VersionChecker.IsValidVersion(settings.minimumRequiredVersion);
            if(!minValid){
                EditorGUILayout.HelpBox("Invalid minimum version! Use format: Major.Minor.Patch[-Label.Number]\n" + "Examples: 2.0.0, 2.0.0-alpha.1, 2.0.0-beta.3", MessageType.Error);
            }

            // Only check compatibility if minimum version is valid
            if(minValid){
                string currentVersion = Application.version;
                bool isCurrentValid = VersionChecker.IsBuildValid();

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

                // Draw icon
                GUILayout.Label(isCurrentValid ? greenCheckIcon : redErrorIcon, GUILayout.Width(24), GUILayout.Height(24));

                // Add some spacing before text
                GUILayout.Space(4);

                // Draw text
                GUIStyle helpBoxText = new GUIStyle(EditorStyles.label) {wordWrap = true, fontSize = EditorStyles.label.fontSize + 1, fontStyle = FontStyle.Bold,};
                EditorGUILayout.LabelField(isCurrentValid ? $"Current build ({currentVersion}) is compatible with the minimum required version ({settings.minimumRequiredVersion})." : $"Current build ({currentVersion}) semantic not valid or is below the minimum required version ({settings.minimumRequiredVersion})! Upgrade required.", helpBoxText);

                EditorGUILayout.EndHorizontal();
            }
        }

        #endregion

        #region Private & Protected Methods

        #endregion

        #region Event Trigger Methods

        #endregion

    }
}