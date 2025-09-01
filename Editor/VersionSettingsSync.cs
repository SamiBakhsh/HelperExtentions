using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HelperExtensions{
    [InitializeOnLoad]
    public class VersionSettingsSync{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        private static VersionSettings settings;
        #endregion

        #region Constructors

        static VersionSettingsSync(){
            // Run after Unity loads
            EditorApplication.update -= SyncVersion;
            EditorApplication.update += SyncVersion;
        }

        #endregion

        #region Unity Methods

        #endregion

        #region Public Methods

        #endregion

        #region Private & Protected Methods

        private static void SyncVersion(){
            settings ??= Resources.Load<VersionSettings>("VersionSettings");
            if (settings == null)
                return;

            string playerVersion = PlayerSettings.bundleVersion;
            
            if(settings.buildVersion != playerVersion){
                settings.buildVersion = playerVersion;
                EditorUtility.SetDirty(settings);
                AssetDatabase.SaveAssets();

                Debug.Log($"[Version Sync] Synced VersionSettings with PlayerSettings version: {playerVersion}");
            }
        }

        #endregion

        #region Event Trigger Methods

        #endregion

    }
}