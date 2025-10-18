#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gooey
{
    public class Settings : ScriptableObject
    {
        public const string PATH = "Packages/com.veryevildemons.gooey/Editor/Resources/Settings.asset";
    
        public Color ColorGoo         = Color.green;
        public Color ColorGooChildren = Color.Lerp(Color.green, Color.yellow, 0.7f) * new Color(1f, 1f, 1f, 0.25f);
        public Color ColorGooSiblings = Color.Lerp(Color.green, Color.yellow, 0.4f) * new Color(1f, 1f, 1f, 0.25f);
        public Color ColorGooParents  = Color.Lerp(Color.green, Color.cyan  , 0.3f) * new Color(1f, 1f, 1f, 0.15f);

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