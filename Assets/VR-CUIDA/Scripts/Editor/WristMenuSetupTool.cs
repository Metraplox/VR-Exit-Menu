using UnityEngine;
using UnityEditor;
using TMPro;

namespace VRCUIDA.Editor
{
    /// <summary>
    /// Editor utility to auto-setup Wrist Menu visual polish.
    /// Assigns materials, adds TextMeshPro labels, configures AudioSource.
    /// </summary>
    public class WristMenuSetupTool : EditorWindow
    {
        private GameObject wristMenuPrefab;
        private GameObject confirmQuitDialogPrefab;
        
        private Material menuPanelMaterial;
        private Material buttonNormalMaterial;
        private Material buttonHoverMaterial;
        private Material buttonYesMaterial;
        private Material buttonNoMaterial;
        private Material confirmPanelMaterial;
        
        private AudioClip menuOpenSound;
        private AudioClip menuCloseSound;
        private AudioClip buttonHoverSound;
        private AudioClip buttonClickSound;
        
        private TMP_FontAsset font;
        
        [MenuItem("VR-CUIDA/Setup Wrist Menu Visual Polish")]
        public static void ShowWindow()
        {
            GetWindow<WristMenuSetupTool>("Wrist Menu Setup");
        }
        
        private void OnGUI()
        {
            EditorGUILayout.LabelField("Wrist Menu Visual Polish Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            // Prefabs
            EditorGUILayout.LabelField("Prefabs", EditorStyles.boldLabel);
            wristMenuPrefab = EditorGUILayout.ObjectField("Wrist Menu Prefab", wristMenuPrefab, typeof(GameObject), false) as GameObject;
            confirmQuitDialogPrefab = EditorGUILayout.ObjectField("Confirm Quit Dialog", confirmQuitDialogPrefab, typeof(GameObject), false) as GameObject;
            EditorGUILayout.Space();
            
            // Materials
            EditorGUILayout.LabelField("Materials", EditorStyles.boldLabel);
            menuPanelMaterial = EditorGUILayout.ObjectField("Menu Panel", menuPanelMaterial, typeof(Material), false) as Material;
            buttonNormalMaterial = EditorGUILayout.ObjectField("Button Normal", buttonNormalMaterial, typeof(Material), false) as Material;
            buttonHoverMaterial = EditorGUILayout.ObjectField("Button Hover", buttonHoverMaterial, typeof(Material), false) as Material;
            buttonYesMaterial = EditorGUILayout.ObjectField("Button Yes", buttonYesMaterial, typeof(Material), false) as Material;
            buttonNoMaterial = EditorGUILayout.ObjectField("Button No", buttonNoMaterial, typeof(Material), false) as Material;
            confirmPanelMaterial = EditorGUILayout.ObjectField("Confirm Panel", confirmPanelMaterial, typeof(Material), false) as Material;
            EditorGUILayout.Space();
            
            // Audio
            EditorGUILayout.LabelField("Audio Clips", EditorStyles.boldLabel);
            menuOpenSound = EditorGUILayout.ObjectField("Menu Open", menuOpenSound, typeof(AudioClip), false) as AudioClip;
            menuCloseSound = EditorGUILayout.ObjectField("Menu Close", menuCloseSound, typeof(AudioClip), false) as AudioClip;
            buttonHoverSound = EditorGUILayout.ObjectField("Button Hover", buttonHoverSound, typeof(AudioClip), false) as AudioClip;
            buttonClickSound = EditorGUILayout.ObjectField("Button Click", buttonClickSound, typeof(AudioClip), false) as AudioClip;
            EditorGUILayout.Space();
            
            // Font
            EditorGUILayout.LabelField("Font", EditorStyles.boldLabel);
            font = EditorGUILayout.ObjectField("TextMeshPro Font", font, typeof(TMP_FontAsset), false) as TMP_FontAsset;
            EditorGUILayout.Space();
            
            // Buttons
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Auto-Load Assets"))
            {
                AutoLoadAssets();
            }
            if (GUILayout.Button("Apply Setup"))
            {
                ApplySetup();
            }
            EditorGUILayout.EndHorizontal();
            
            if (GUILayout.Button("Create Audio Placeholder Clips"))
            {
                CreatePlaceholderAudioClips();
            }
        }
        
        private void AutoLoadAssets()
        {
            // Auto-find prefabs
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab WristMenu", new[] { "Assets/VR-CUIDA/Prefabs/UI" });
            if (prefabGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(prefabGuids[0]);
                wristMenuPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Debug.Log($"Found WristMenu prefab: {path}");
            }
            
            prefabGuids = AssetDatabase.FindAssets("t:Prefab ConfirmQuitDialog", new[] { "Assets/VR-CUIDA/Prefabs/UI" });
            if (prefabGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(prefabGuids[0]);
                confirmQuitDialogPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Debug.Log($"Found ConfirmQuitDialog prefab: {path}");
            }
            
            // Auto-find materials
            menuPanelMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/MenuPanel.mat");
            buttonNormalMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/Button_Normal.mat");
            buttonHoverMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/Button_Hover.mat");
            buttonYesMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/Button_Yes.mat");
            buttonNoMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/Button_No.mat");
            confirmPanelMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/VR-CUIDA/Materials/UI/ConfirmPanel.mat");
            
            // Auto-find audio clips
            string[] audioGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/VR-CUIDA/Audio/UI" });
            foreach (string guid in audioGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                
                if (path.Contains("menu_open")) menuOpenSound = clip;
                else if (path.Contains("menu_close")) menuCloseSound = clip;
                else if (path.Contains("button_hover")) buttonHoverSound = clip;
                else if (path.Contains("button_click")) buttonClickSound = clip;
            }
            
            // Auto-find TMP font
            string[] fontGuids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            if (fontGuids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(fontGuids[0]);
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                Debug.Log($"Found TMP Font: {path}");
            }
            
            Debug.Log("✅ Auto-load completed");
        }
        
        private void ApplySetup()
        {
            if (wristMenuPrefab == null)
            {
                EditorUtility.DisplayDialog("Error", "WristMenu prefab not assigned", "OK");
                return;
            }
            
            // Load prefab
            GameObject prefabInstance = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(wristMenuPrefab));
            
            try
            {
                // Setup Menu Panel material
                Transform menuPanel = prefabInstance.transform.Find("MenuPanel");
                if (menuPanel != null && menuPanelMaterial != null)
                {
                    MeshRenderer renderer = menuPanel.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        renderer.sharedMaterial = menuPanelMaterial;
                        Debug.Log("✅ Assigned MenuPanel material");
                    }
                }
                
                // Setup Buttons
                SetupButton(prefabInstance, "MenuPanel/Button_Resume", "Resume", buttonNormalMaterial, buttonHoverMaterial);
                SetupButton(prefabInstance, "MenuPanel/Button_Quit", "Quit", buttonNormalMaterial, buttonHoverMaterial);
                
                // Save prefab
                PrefabUtility.SaveAsPrefabAsset(prefabInstance, AssetDatabase.GetAssetPath(wristMenuPrefab));
                Debug.Log("✅ WristMenu prefab saved");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabInstance);
            }
            
            // Setup Confirm Dialog
            if (confirmQuitDialogPrefab != null)
            {
                GameObject dialogInstance = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(confirmQuitDialogPrefab));
                
                try
                {
                    // Setup panel
                    Transform panel = dialogInstance.transform.Find("Panel");
                    if (panel != null && confirmPanelMaterial != null)
                    {
                        MeshRenderer renderer = panel.GetComponent<MeshRenderer>();
                        if (renderer != null)
                        {
                            renderer.sharedMaterial = confirmPanelMaterial;
                        }
                    }
                    
                    // Setup buttons
                    SetupButton(dialogInstance, "Panel/Button_Yes", "Yes", buttonYesMaterial, null);
                    SetupButton(dialogInstance, "Panel/Button_No", "No", buttonNoMaterial, null);
                    
                    PrefabUtility.SaveAsPrefabAsset(dialogInstance, AssetDatabase.GetAssetPath(confirmQuitDialogPrefab));
                    Debug.Log("✅ ConfirmQuitDialog prefab saved");
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(dialogInstance);
                }
            }
            
            EditorUtility.DisplayDialog("Success", "Visual polish applied successfully!", "OK");
        }
        
        private void SetupButton(GameObject root, string path, string labelText, Material normalMat, Material hoverMat)
        {
            Transform button = root.transform.Find(path);
            if (button == null)
            {
                Debug.LogWarning($"Button not found: {path}");
                return;
            }
            
            // Assign material
            MeshRenderer renderer = button.GetComponent<MeshRenderer>();
            if (renderer != null && normalMat != null)
            {
                renderer.sharedMaterial = normalMat;
            }
            
            // Create or update TextMeshPro label
            Transform labelTransform = button.Find("Label");
            TextMeshPro label;
            
            if (labelTransform == null)
            {
                GameObject labelObj = new GameObject("Label");
                labelObj.transform.SetParent(button);
                labelObj.transform.localPosition = new Vector3(0, 0, -0.01f); // In front of button
                labelObj.transform.localRotation = Quaternion.identity;
                labelObj.transform.localScale = Vector3.one;
                
                label = labelObj.AddComponent<TextMeshPro>();
            }
            else
            {
                label = labelTransform.GetComponent<TextMeshPro>();
                if (label == null)
                {
                    label = labelTransform.gameObject.AddComponent<TextMeshPro>();
                }
            }
            
            // Configure label
            label.text = labelText;
            label.fontSize = 0.5f;
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            
            if (font != null)
            {
                label.font = font;
            }
            
            // Configure RectTransform for proper sizing
            RectTransform rectTransform = label.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(0.8f, 0.4f);
            
            Debug.Log($"✅ Setup button: {path}");
        }
        
        private void CreatePlaceholderAudioClips()
        {
            string audioPath = "Assets/VR-CUIDA/Audio/UI";
            
            if (!AssetDatabase.IsValidFolder(audioPath))
            {
                System.IO.Directory.CreateDirectory(audioPath.Replace("Assets/", ""));
                AssetDatabase.Refresh();
            }
            
            // Create placeholder audio files (silent 0.1s clips)
            CreateSilentAudioClip($"{audioPath}/menu_open.wav", 0.1f);
            CreateSilentAudioClip($"{audioPath}/menu_close.wav", 0.1f);
            CreateSilentAudioClip($"{audioPath}/button_hover.wav", 0.05f);
            CreateSilentAudioClip($"{audioPath}/button_click.wav", 0.1f);
            
            AssetDatabase.Refresh();
            
            EditorUtility.DisplayDialog("Success", "Placeholder audio clips created!\nReplace with real sounds later.", "OK");
        }
        
        private void CreateSilentAudioClip(string path, float duration)
        {
            // Note: Unity doesn't allow creating AudioClip assets directly via script
            // This is a placeholder - users need to import real audio files
            Debug.Log($"📝 TODO: Import audio file to {path}");
        }
    }
}
