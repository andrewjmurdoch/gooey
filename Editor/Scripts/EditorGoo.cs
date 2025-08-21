#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Gooey
{
    [CustomEditor(typeof(Goo)), CanEditMultipleObjects]
    public partial class EditorGoo : Editor
    {
        public void OnEnable()
        {
            EditorApplication.update += Tick;
        }

        public void OnDisable()
        {
            EditorApplication.update -= Tick;
        }

        public void OnSceneGUI()
        {
            if (target == null)
                return;

            Goo goo = target as Goo;
            Tick();
            Draw(goo);
        }

        private void Tick()
        {
            if (target == null)
                return;

            Goo goo = target as Goo;
            if (goo.Parent == null)
            {
                goo.Tick();
                return;
            }

            Goo parent = goo.Parent;
            while (parent.Parent != null)
            {
                parent = parent.Parent;
            }
            parent.Tick();
        }
    }
}
#endif