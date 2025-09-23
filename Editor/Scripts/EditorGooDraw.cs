#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gooey
{
    public partial class EditorGoo : Editor
    {
        private bool _draw = true;

        private const float LINE_THICKNESS     = 2f;
        private const float HANDLE_SCALE_PIVOT = 18.00f;
        private const float ALPHA_RANGE        = 5f;
        private const float ALPHA_MAX          = 0.4f;

        private Color Color => Color.green;
        private Color ColorChildren => Color.Lerp(Color.green, Color.yellow, 0.7f) * new Color(1f, 1f, 1f, 0.25f);
        private Color ColorSiblings => Color.Lerp(Color.green, Color.yellow, 0.4f) * new Color(1f, 1f, 1f, 0.25f);
        private Color ColorParents  => Color.Lerp(Color.green, Color.cyan, 0.3f) * new Color(1f, 1f, 1f, 0.15f);

        private struct Drawn
        {
            public Goo Goo;
            public Color Color;
            public float Alpha;

            public Drawn(Goo goo, Color color, float alpha)
            {
                Goo = goo;
                Color = color;
                Alpha = alpha;
            }
        }
        private List<Drawn> _drawn = new List<Drawn>();

        private List<Drawn> GetDrawn(Goo root)
        {
            if (root == null)
                return new List<Drawn>();

            int minDepth = int.MaxValue, maxDepth = 0;

            void GetDepth(Goo goo, int depth)
            {
                if (_goo.Contains(goo))
                {
                    minDepth = Math.Min(minDepth, depth);
                    maxDepth = Math.Max(maxDepth, depth);
                }

                for (int i = 0; i < goo.Children.Count; i++)
                    GetDepth(goo.Children[i], depth + 1);
            }
            GetDepth(root, 0);

            Color GetColor(Goo goo, int depth)
            {
                if (depth < minDepth)
                    return ColorParents;

                if (depth > maxDepth)
                    return ColorChildren;

                if (!_goo.Contains(goo))
                    return ColorSiblings;

                return Color;
            }

            float GetAlpha(Goo goo, int depth)
            {
                if (depth < minDepth)
                    return Mathf.Lerp(ALPHA_MAX, 0f, ((float)minDepth - (float)depth) / ALPHA_RANGE);

                if (depth > maxDepth)
                    return Mathf.Lerp(ALPHA_MAX, 0f, ((float)depth - (float)maxDepth) / ALPHA_RANGE);

                if (!_goo.Contains(goo))
                    return ALPHA_MAX;

                return 1f;
            }

            List<Drawn> drawn = new List<Drawn>();
            void GetDrawn(Goo goo, int depth)
            {
                drawn.Add(new Drawn(goo, GetColor(goo, depth), GetAlpha(goo, depth)));

                for (int i = 0; i < goo.Children.Count; i++)
                    GetDrawn(goo.Children[i], depth + 1);                
            }
            GetDrawn(root, 0);

            return drawn;
        }

        public void Draw()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (!_draw)
                return;
            _draw = false;

            void Draw(Drawn drawn)
            {
                if (SceneVisibilityManager.instance.IsHidden(drawn.Goo.gameObject))
                    return;

                Color color = drawn.Color;
                color.a = drawn.Alpha;
                Handles.color = color;

                Handles.DrawLine(drawn.Goo.A, drawn.Goo.B, LINE_THICKNESS);
                Handles.DrawLine(drawn.Goo.B, drawn.Goo.C, LINE_THICKNESS);
                Handles.DrawLine(drawn.Goo.C, drawn.Goo.D, LINE_THICKNESS);
                Handles.DrawLine(drawn.Goo.D, drawn.Goo.A, LINE_THICKNESS);
            }

            // draw all goo
            for (int i = 0; i < _drawn.Count; i++)
                Draw(_drawn[i]);

            // drawn selected goo pivots
            Handles.color = Color.white;
            for (int i = 0; i < _goo.Length; i++)
            {
                Goo goo = _goo[i];
                Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CircleHandleCap(int.MinValue, goo.Pivot, goo.Rotation, HandleUtility.GetHandleSize(goo.Pivot) / HANDLE_SCALE_PIVOT, EventType.Repaint);
                Handles.FreeMoveHandle(goo.Pivot, GetHandleSizePivot(goo), Vector3.zero, capFunctionRender);
            }
        }

        private float GetHandleSizePivot(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE_PIVOT;
        }
    }
}
#endif