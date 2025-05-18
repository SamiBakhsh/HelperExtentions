#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

[InitializeOnLoad]
public static class LeanTweenDefineChecker
{
    private const string DefineSymbol = "LEANTWEEN_PRESENT";
    private const string LeanTweenAssemblyName = "LeanTween";

    static LeanTweenDefineChecker()
    {
        // Delay call to ensure all assemblies are loaded
        EditorApplication.delayCall += CheckAndAddDefine;
    }

    private static void CheckAndAddDefine()
    {
        bool leanTweenExists = false;

        foreach (var asm in CompilationPipeline.GetAssemblies())
        {
            if (asm.name == LeanTweenAssemblyName)
            {
                leanTweenExists = true;
                break;
            }
        }

        var buildTarget = EditorUserBuildSettings.selectedBuildTargetGroup;
        string currentDefines = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTarget);

        bool alreadyDefined = currentDefines.Contains(DefineSymbol);

        if (leanTweenExists && !alreadyDefined)
        {
            PlayerSettings.SetScriptingDefineSymbolsForGroup(
                buildTarget,
                string.IsNullOrEmpty(currentDefines)
                    ? DefineSymbol
                    : $"{currentDefines};{DefineSymbol}"
            );
            Debug.Log($"[HelperExtensions] Added scripting define symbol: {DefineSymbol}");
        }
    }
}
#endif
