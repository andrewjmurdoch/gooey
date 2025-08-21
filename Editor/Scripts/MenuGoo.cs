#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Gooey
{
    public class MenuGoo
    {
        [MenuItem("GameObject/Goo", false, 70)]
        static void CreateGoo(MenuCommand menuCommand)
        {
            GameObject gameObject = new GameObject("Goo", typeof(Goo));

            GameObjectUtility.SetParentAndAlign(gameObject, menuCommand.context as GameObject);

            Undo.RegisterCreatedObjectUndo(gameObject, "Create Goo");
            Selection.activeObject = gameObject;

            if (!gameObject.TryGetComponent(out Goo goo))
                return;

            goo.Reset();
        }
    }
}
#endif