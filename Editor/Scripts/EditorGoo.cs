#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Gooey
{
    [CustomEditor(typeof(Goo)), CanEditMultipleObjects]
    public partial class EditorGoo : Editor
    {
        private Goo[] _goo    = null;
        private Goo[] _parent = null;

        public void OnEnable()
        {
            EditorApplication.update += Tick;

            List<Goo> goo = new List<Goo>();
            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                if (!Selection.gameObjects[i].TryGetComponent(out Goo selection))
                    continue;
                goo.Add(selection);
            }
            _goo = goo.ToArray();

            _parent = new Goo[_goo.Length];
            for (int i = 0; i < _goo.Length; i++)
            {
                _parent[i] = _goo[i].Parent;
            }
        }

        public void OnDisable()
        {
            EditorApplication.update -= Tick;
        }

        public void OnSceneGUI()
        {
            Tick();
            for (int i = 0; i < _goo.Length; i++)
                Draw(_goo[i]);
        }

        private void Tick()
        {
            bool dirty = false;
            for (int i = 0; i < _goo.Length; i++)
            {
                if (_goo[i].Parent == _parent[i])
                    continue;

                dirty = true;
                _parent[i] = _goo[i].Parent;
            }

            if (!dirty || _inspector == null)
                return;

            for (int i = 0; i < _parent.Length; i++)
            {
                if (_parent[i] == null)
                    continue;

                _inspector.style.display = DisplayStyle.Flex;
                return;
            }

            _inspector.style.display = DisplayStyle.None;
        }
    }
}
#endif