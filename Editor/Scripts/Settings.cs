#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gooey
{
    public class Settings : ScriptableObject
    {
        public const string PATH = "Packages/com.veryevildemons.gooey/Editor/Resources/Settings.asset";
    
        public Color ColorGoo         = new Color(0.4689f, 0.8867f, 0.1882f, 1.0000f);
        public Color ColorGooChildren = new Color(0.6741f, 0.8490f, 0.1882f, 0.1568f);
        public Color ColorGooSiblings = new Color(0.4616f, 0.8301f, 0.2075f, 0.1568f);
        public Color ColorGooParents  = new Color(0.1626f, 0.8018f, 0.3531f, 0.1568f);

        internal static Settings GetOrCreateSettings()
        {
            Settings settings = AssetDatabase.LoadAssetAtPath<Settings>(PATH);
            if (settings != null)
                return settings;

            settings = CreateInstance<Settings>();
            AssetDatabase.CreateAsset(settings, PATH);
            AssetDatabase.SaveAssets();
            return settings;
        }
    
        public static SerializedObject GetSerializedSettings()
        {
            return new SerializedObject(GetOrCreateSettings());
        }
    }

    class CustomSettingsProvider : SettingsProvider
    {
        
        public const string PATH = "Project/Gooey";

        private SerializedObject _serializedObject;
    
        public CustomSettingsProvider(string path, SettingsScope scope = SettingsScope.Project) : base(path, scope) { }
    
        public override void OnActivate(string searchContext, VisualElement rootElement)
        {
            _serializedObject = Settings.GetSerializedSettings();
        }
    
        public override void OnGUI(string searchContext)
        {
            SerializedProperty colorGoo         = _serializedObject.FindProperty("ColorGoo"        );
            SerializedProperty colorGooChildren = _serializedObject.FindProperty("ColorGooChildren");
            SerializedProperty colorGooSiblings = _serializedObject.FindProperty("ColorGooSiblings");
            SerializedProperty colorGooParent   = _serializedObject.FindProperty("ColorGooParents" );

            GUILayout.Space(20);
            GUILayout.Label("Goo Colors", EditorStyles.boldLabel);
            GUILayout.Space(5);

            EditorGUI.BeginChangeCheck();

            colorGoo        .colorValue = EditorGUILayout.ColorField("Selected Goo Color"         , colorGoo        .colorValue);
            colorGooChildren.colorValue = EditorGUILayout.ColorField("Selected Goo Children Color", colorGooChildren.colorValue);
            colorGooSiblings.colorValue = EditorGUILayout.ColorField("Selected Goo Sibling Color" , colorGooSiblings.colorValue);
            colorGooParent  .colorValue = EditorGUILayout.ColorField("Selected Goo Parent Color"  , colorGooParent  .colorValue);

            if (!EditorGUI.EndChangeCheck())
                return;

            Undo.RecordObject(_serializedObject.targetObject, "Changed Goo Selection Color");

            _serializedObject.ApplyModifiedProperties();
        }
    
        [SettingsProvider]
        public static SettingsProvider CreateMyCustomSettingsProvider()
        {
            return new CustomSettingsProvider(PATH, SettingsScope.Project);
        }
    }

}
#endif