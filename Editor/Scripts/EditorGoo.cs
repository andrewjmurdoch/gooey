#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.UIElements;

namespace Gooey
{
    [CustomEditor(typeof(Goo)), CanEditMultipleObjects]
    public partial class EditorGoo : Editor
    {
        private Goo _parent = null;

        public void OnEnable()
        {
            EditorApplication.update += Tick;
            
            Goo goo = target as Goo;
            _parent = goo.Parent;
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

            if (_parent != goo.Parent && _inspector != null)
            {
                bool visible = goo.Parent != null;
                if (goo.Parent != null)
                {
                    _inspector.style.display = DisplayStyle.Flex;
                }
                else
                {
                    _inspector.style.display = DisplayStyle.None;
                }

                _parent = goo.Parent;
            }
        }
    }
}
#endif