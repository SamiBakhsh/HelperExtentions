using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace HelperExtensions{
    public static class VersionChecker{

        #region Public Methods

        public static bool IsBuildValid(){
            if(!IsValidVersion(Application.version) || !IsValidVersion(VersionSettings.Instance.minimumRequiredVersion)){
                return false;
            }
            var current = new SemVer(Application.version);
            var minimum = new SemVer(VersionSettings.Instance.minimumRequiredVersion);

            return current.CompareTo(minimum) >= 0;
        }
    
        public static bool IsValidVersion(string version)
        {
            // Regex matches semantic versioning with optional pre-release
            string pattern = @"^\d+\.\d+\.\d+(-[a-zA-Z]+(\.\d+)?)?$";
            return Regex.IsMatch(version, pattern);
        }

        #endregion

    }
}