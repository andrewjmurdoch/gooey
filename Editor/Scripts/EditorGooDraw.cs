#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Gooey
{
    public partial class EditorGoo : Editor
    {
        private const float ALPHA_THRESHOLD    = 0.05f;
        private const float LINE_THICKNESS     = 2f;
        private const float HANDLE_SCALE_PIVOT = 18.00f;

        private Color ColorChildren => Color.Lerp(Color.green, Color.yellow, 0.7f) * new Color(1f, 1f, 1f, 0.25f);
        private Color ColorParents => Color.Lerp(Color.green, Color.cyan, 0.3f) * new Color(1f, 1f, 1f, 0.15f);

        public void Draw(Goo goo)
        {
            Handles.color = Color.white;
            Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CircleHandleCap(int.MinValue, goo.Pivot, goo.Rotation, HandleUtility.GetHandleSize(goo.Pivot) / HANDLE_SCALE_PIVOT, EventType.Repaint);
            Handles.FreeMoveHandle(goo.Pivot, GetHandleSizePivot(goo), Vector3.zero, capFunctionRender);

            Handles.color = ColorChildren;
            DrawChildren(goo);
            
            Handles.color = ColorParents;
            DrawParents(goo);

            Handles.color = Color.green;
            DrawGoo(goo);
        }

        #region Draw
        private void DrawChildren(Goo goo)
        {
            for (int i = 0; i < goo.Children.Count; i++)
            {
                Goo child = goo.Children[i];
                DrawGoo(child);
            }

            Color color = Handles.color;
            color.a /= 1.15f;
            if (color.a <= ALPHA_THRESHOLD)
                return;

            for (int i = 0; i < goo.Children.Count; i++)
            {
                Handles.color = color;
                DrawChildren(goo.Children[i]);
            }
        }

        private void DrawParents(Goo goo)
        {
            if (goo.Parent == null)
                return;

            DrawGoo(goo.Parent);

            Color color = Handles.color;
            color.a /= 1.15f;
            if (color.a <= ALPHA_THRESHOLD)
                return;

            Handles.color = color;
            DrawParents (goo.Parent);

            Handles.color = color;
            DrawChildren(goo.Parent);
        }

        private void DrawGoo(Goo goo)
        {
            if (goo == null)
                return;

            if (SceneVisibilityManager.instance.IsHidden(goo.gameObject))
                return;

            Handles.DrawLine(goo.A, goo.B, LINE_THICKNESS);
            Handles.DrawLine(goo.B, goo.C, LINE_THICKNESS);
            Handles.DrawLine(goo.C, goo.D, LINE_THICKNESS);
            Handles.DrawLine(goo.D, goo.A, LINE_THICKNESS);
        }

        private float GetHandleSizePivot(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE_PIVOT;
        }
        #endregion
    }
}
#endif