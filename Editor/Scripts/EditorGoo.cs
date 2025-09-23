#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace Gooey
{
    [CustomEditor(typeof(Goo)), CanEditMultipleObjects]
    public partial class EditorGoo : Editor
    {
        private Goo[] _goo     = null;
        private Goo[] _parents = null;
        private Goo[] _roots   = null;

        public void OnEnable()
        {
            EditorApplication.update += Tick;
            EditorApplication.update += Redraw;

            List<Goo> goo = new List<Goo>();
            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                if (!Selection.gameObjects[i].TryGetComponent(out Goo selection))
                    continue;

                goo.Add(selection);
            }
            _goo = goo.ToArray();

            _parents = new Goo[_goo.Length];
            for (int i = 0; i < _goo.Length; i++)
            {
                _parents[i] = _goo[i].Parent;
            }

            List<Goo> roots = new List<Goo>();
            for (int i = 0; i < _goo.Length; i++)
            {
                if (roots.Contains(_goo[i].Root))
                    continue;

                roots.Add(_goo[i].Root);
            }
            _roots = roots.ToArray();


            _drawn = new List<Drawn>();
            for (int i = 0; i < _roots.Length; i++)
                _drawn.AddRange(GetDrawn(_roots[i]));
        }

        public void OnDisable()
        {
            EditorApplication.update -= Tick;
            EditorApplication.update -= Redraw;
        }

        public void OnSceneGUI()
        {
            Tick();
            Draw();
        }

        private void Tick()
        {
            bool dirty = false;
            for (int i = 0; i < _goo.Length; i++)
            {
                if (_goo[i].Parent == _parents[i])
                    continue;

                dirty = true;
                _parents[i] = _goo[i].Parent;
            }

            if (!dirty || _inspector == null)
                return;

            for (int i = 0; i < _parents.Length; i++)
            {
                if (_parents[i] == null)
                    continue;

                _inspector.style.display = DisplayStyle.Flex;
                return;
            }

            _inspector.style.display = DisplayStyle.None;
        }

        private void Redraw()
        {
            _draw = true;
        }
    }
}
#endif