using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HelperExtensions{
    public class VersionSettingsSync{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        #endregion

        #region Constructors

        static VersionSettingsSync(){
            // Run after Unity loads
            EditorApplication.delayCall += SyncVersion;
        }

        #endregion

        #region Unity Methods

        #endregion

        #region Public Methods

        #endregion

        #region Private & Protected Methods

        private static void SyncVersion(){
            var settings = Resources.Load<VersionSettings>("VersionSettings");
            if(settings == null)
                return;

            string playerVersion = PlayerSettings.bundleVersion;

            if(settings.currentBuildVersion != playerVersion){
                settings.currentBuildVersion = playerVersion;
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