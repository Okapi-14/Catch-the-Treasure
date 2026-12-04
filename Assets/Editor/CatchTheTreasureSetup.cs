using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CatchTheTreasure.EditorTools
{
    /// <summary>
    /// Menu « Catch The Treasure » dans la barre de Unity :
    /// crée la scène prête à jouer en un clic, et règle le projet en mobile portrait.
    /// </summary>
    public static class CatchTheTreasureSetup
    {
        const string Root = "Assets/CatchTheTreasure";
        const string ScenePath = Root + "/Scenes/CatchTheTreasure.unity";
        const string MaterialPath = Root + "/Materials/SpriteUnlit.mat";

        [MenuItem("Catch The Treasure/1. Créer la scène de jeu")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EnsureFolder(Root + "/Scenes");
            EnsureFolder(Root + "/Materials");
            Material mat = GetOrCreateMaterial();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                Object.DestroyImmediate(light.gameObject);

            var cam = Camera.main;
            if (cam)
            {
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Palette.Sea;
            }

            var game = new GameObject("Game");
            var gm = game.AddComponent<GameManager>();
            gm.spriteMaterial = mat;

            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();

            EditorUtility.DisplayDialog("Catch The Treasure",
                "Scène créée : " + ScenePath +
                "\n\nMets la vue Game en résolution portrait (ex. 1080x1920) puis appuie sur Play." +
                "\nDans l'éditeur : clic/glisser pour le joystick, ou ZQSD / flèches.", "OK");
        }

        [MenuItem("Catch The Treasure/2. Régler le projet en mobile portrait")]
        public static void SetPortrait()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            EditorUtility.DisplayDialog("Catch The Treasure",
                "Orientation par défaut : Portrait.\nPense à passer la plateforme sur Android ou iOS dans Build Profiles.", "OK");
        }

        [MenuItem("Catch The Treasure/3. Créer le .exe Windows")]
        public static void BuildWindows()
        {
            if (!System.IO.File.Exists(ScenePath))
            {
                EditorUtility.DisplayDialog("Catch The Treasure",
                    "La scène n'existe pas encore. Utilise d'abord « 1. Créer la scène de jeu ».", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // Fenêtre verticale façon téléphone sur PC.
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.resizableWindow = true;

            string exePath = "Builds/Windows/CatchTheTreasure.exe";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                EditorUtility.RevealInFinder(exePath);
                EditorUtility.DisplayDialog("Catch The Treasure",
                    "C'est prêt ! Le jeu est dans le dossier Builds/Windows de ton projet.\n" +
                    "Double-clique sur CatchTheTreasure.exe pour jouer.\n" +
                    "Garde tout le dossier ensemble : le .exe a besoin des fichiers à côté.", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Catch The Treasure",
                    "Le build a échoué. Regarde la Console pour voir l'erreur.\n" +
                    "Si Unity dit que Windows n'est pas installé, ajoute le module « Windows Build Support » dans Unity Hub.", "OK");
            }
        }

        [MenuItem("Catch The Treasure/4. Remettre la progression à zéro")]
        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey("ctt_level");
            PlayerPrefs.Save();
            Debug.Log("Catch The Treasure : progression remise au niveau 1.");
        }

        static Material GetOrCreateMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat) return mat;

            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (!shader) shader = Shader.Find("Sprites/Default");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, MaterialPath);
            AssetDatabase.SaveAssets();
            return mat;
        }

        static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
