using System.Collections.Generic;
using CancerGame.Audio;
using CancerGame.Core;
using CancerGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CancerGame.Editor
{
    public static class PolishSetupM8
    {
        private const string ScenesDir = "Assets/_Project/Scenes";

        [MenuItem("CancerGame/M8 Finalize Polish & Audit All 7 Scenes")]
        public static string FinalizeAndAudit()
        {
            string[] allScenes =
            {
                $"{ScenesDir}/{SceneNames.BootAndMenu}.unity",
                $"{ScenesDir}/{SceneNames.OutsideHub}.unity",
                $"{ScenesDir}/{SceneNames.MG1_PillRiver}.unity",
                $"{ScenesDir}/{SceneNames.MG2_DrugRunner}.unity",
                $"{ScenesDir}/{SceneNames.MG3_CellSort}.unity",
                $"{ScenesDir}/{SceneNames.MG4_MirrorLight}.unity",
                $"{ScenesDir}/{SceneNames.MG5_BeamGrid}.unity"
            };

            // 1. Attach AudioManager & SceneFadeTransition to GameManager in 00_BootAndMenu
            EditorSceneManager.OpenScene(allScenes[0], OpenSceneMode.Single);
            var gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                if (gm.GetComponent<AudioManager>() == null)
                    gm.gameObject.AddComponent<AudioManager>();
                if (gm.GetComponent<SceneFadeTransition>() == null)
                    gm.gameObject.AddComponent<SceneFadeTransition>();
                EditorUtility.SetDirty(gm.gameObject);
            }
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());

            // 2. Ensure exact Build Settings order 00..06
            SceneBuilderM2.UpdateBuildSettings(allScenes);

            // 3. Final v1.1 Release PlayerSettings (Android Portrait + Windows Portrait Windowed 9:16)
            PlayerSettings.bundleVersion = "1.1.0";
            PlayerSettings.Android.bundleVersionCode = 2;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // 4. Audit all 7 scenes for missing scripts / missing references
            int missingTotal = 0;
            var auditLines = new List<string>();
            foreach (string path in allScenes)
            {
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int sceneMissing = 0;
                foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    foreach (Transform tr in root.GetComponentsInChildren<Transform>(true))
                    {
                        var comps = tr.GetComponents<Component>();
                        foreach (var comp in comps)
                        {
                            if (comp == null) sceneMissing++;
                        }
                    }
                }
                missingTotal += sceneMissing;
                auditLines.Add($"{System.IO.Path.GetFileNameWithoutExtension(path)}:missingScripts={sceneMissing}");
            }

            // Re-open 00_BootAndMenu as default starting scene in Editor
            EditorSceneManager.OpenScene(allScenes[0], OpenSceneMode.Single);
            AssetDatabase.SaveAssets();

            return $"Audited {allScenes.Length} scenes | totalMissingScripts={missingTotal} | " + string.Join(", ", auditLines);
        }
    }
}
