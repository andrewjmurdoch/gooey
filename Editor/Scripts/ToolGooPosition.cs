#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace Gooey
{
    [EditorTool("Goo Position", typeof(Goo))]
    public class ToolGooPosition : EditorTool
    {
        private const float HANDLE_SCALE_ARROW  = 01.50f;
        private const float HANDLE_SCALE_CIRCLE = 07.00f;

        public override GUIContent toolbarIcon => new GUIContent(Resources.Load<Texture>("goo_icon_position"), "Goo Position Tool");

        [MenuItem("Goo/Set Active Tool Goo Position #W", validate = false)]
        public static void SetActiveTool()
        {
            if (Selection.transforms.Length != 1)
                return;

            if (!Selection.transforms[0].TryGetComponent(out Goo goo))
                return;

            ToolManager.SetActiveTool(typeof(ToolGooPosition));
        }

        public override void OnActivated()
        {
        }

        public override void OnWillBeDeactivated()
        {
        }

        public override void OnToolGUI(EditorWindow window)
        {
            Goo goo = target as Goo;

            HandlePositionChange(goo);
        }

        private void HandlePositionChange(Goo goo)
        {
            if (goo.Parent == null)
                return;

            HandlePositionChangeHorizontal(goo);
            HandlePositionChangeVertical  (goo);

            HandlePositionChangeBoth(goo);

            goo.Root.Tick();
        }

        private void HandlePositionChangeHorizontal(Goo goo)
        {
            if (!goo.GetReferencePositionHorizontal(out Goo reference))
                return;

            Handles.color = Handles.xAxisColor;

            EditorGUI.BeginChangeCheck();
            Vector3 position = Handles.Slider(goo.Pivot,
                reference.Rightward,
                GetHandleSizeArrow(goo),
                Handles.ArrowHandleCap,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return;
            Undo.RecordObject(goo, "Changed Position");

            HandlePositionChangeHorizontal(goo, reference, position);
            goo.Dirty = true;
        }

        private void HandlePositionChangeHorizontal(Goo goo, Goo reference, Vector3 position)
        {
            // prevent NaN zero divisions
            float r = reference.Width != 0 ? reference.Width : 1f;
            float s = goo.Scale.x  != 0 ? goo.Scale.x  : 1f;

            void HandlePositionChangeHorizontalCentre()
            {
                Vector3 difference = position - reference.Centre;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Upward);

                float sign = projected.normalized == reference.Rightward ? 1f : -1f;

                float w = (sign * projected.magnitude);
                float xv = w / s;
                float xp = (w / r) * 100f;

                switch (goo.PositionHorizontalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionHorizontalValue.Float = xp; break;
                    case ValueType.VALUE     : goo.PositionHorizontalValue.Float = xv; break;
                }
            }

            void HandlePositionChangeHorizontalLeft()
            {
                Vector3 difference = position - reference.Left;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Upward);

                float sign = projected.normalized == reference.Rightward ? 1f : -1f;

                float w = sign * projected.magnitude;
                float xv = w / s;
                float xp = (w / r) * 100f;
                
                switch (goo.PositionHorizontalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionHorizontalValue.Float = xp; break;
                    case ValueType.VALUE     : goo.PositionHorizontalValue.Float = xv; break;
                }
            }

            void HandlePositionChangeHorizontalRight()
            {
                Vector3 difference = position - reference.Right;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Upward);

                float sign = projected.normalized == reference.Rightward ? -1f : 1f;

                float w = sign * projected.magnitude;
                float xv = w / s;
                float xp = (w / r) * 100f;
                
                switch (goo.PositionHorizontalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionHorizontalValue.Float = xp; break;
                    case ValueType.VALUE     : goo.PositionHorizontalValue.Float = xv; break;
                }
            }

            switch (goo.PositionHorizontalAlignment)
            {
                case AlignmentHorizontal.CENTRE: HandlePositionChangeHorizontalCentre(); break;
                case AlignmentHorizontal.LEFT  : HandlePositionChangeHorizontalLeft  (); break;
                case AlignmentHorizontal.RIGHT : HandlePositionChangeHorizontalRight (); break;
            }
        }

        private void HandlePositionChangeVertical(Goo goo)
        {
            if (!goo.GetReferencePositionVertical(out Goo reference))
                return;

            Handles.color = Handles.yAxisColor;

            EditorGUI.BeginChangeCheck();
            Vector3 position = Handles.Slider(goo.Pivot,
                reference.Upward,
                GetHandleSizeArrow(goo),
                Handles.ArrowHandleCap,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return;
            Undo.RecordObject(goo, "Changed Position");

            HandlePositionChangeVertical(goo, reference, position);
            goo.Dirty = true;
        }

        private void HandlePositionChangeVertical(Goo goo, Goo reference, Vector3 position)
        {
            // prevent NaN zero divisions
            float r = reference.Height != 0 ? reference.Height : 1f;
            float s = goo.Scale.y      != 0 ? goo.Scale.y      : 1f;

            void HandlePositionChangeVerticalCentre()
            {
                Vector3 difference = position - reference.Centre;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Rightward);

                float sign = projected.normalized == reference.Upward ? 1f : -1f;

                float h = sign * projected.magnitude;
                float yv = h / s;
                float yp = (h / r) * 100f;

                switch (goo.PositionVerticalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionVerticalValue.Float = yp; break;
                    case ValueType.VALUE     : goo.PositionVerticalValue.Float = yv; break;
                }
            }

            void HandlePositionChangeVerticalBottom()
            {
                Vector3 difference = position - reference.Bottom;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Rightward);

                float sign = projected.normalized == reference.Upward ? 1f : -1f;

                float h = sign * projected.magnitude;
                float yv = h / s;
                float yp = (h / r) * 100f;
                
                switch (goo.PositionVerticalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionVerticalValue.Float = yp; break;
                    case ValueType.VALUE     : goo.PositionVerticalValue.Float = yv; break;
                }
            }

            void HandlePositionChangeVerticalTop()
            {
                Vector3 difference = position - reference.Top;
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Rightward);

                float sign = projected.normalized == reference.Upward ? -1f : 1f;

                float h = sign * projected.magnitude;
                float yv = h / s;
                float yp = (h / r) * 100f;
                
                switch (goo.PositionVerticalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.PositionVerticalValue.Float = yp; break;
                    case ValueType.VALUE     : goo.PositionVerticalValue.Float = yv; break;
                }
            }

            switch (goo.PositionVerticalAlignment)
            {
                case AlignmentVertical.CENTRE: HandlePositionChangeVerticalCentre(); break;
                case AlignmentVertical.BOTTOM: HandlePositionChangeVerticalBottom(); break;
                case AlignmentVertical.TOP   : HandlePositionChangeVerticalTop   (); break;
            }
        }
        
        private void HandlePositionChangeBoth(Goo goo)
        {
            if (!goo.GetReferencePositionHorizontal(out Goo referenceHorizontal))
                return;

            if (!goo.GetReferencePositionVertical(out Goo referenceVertical))
                return;

            Handles.color = Color.green;

            EditorGUI.BeginChangeCheck();

            Vector3 position = Handles.FreeMoveHandle(goo.Pivot, GetHandleSizeCircle(goo), Vector3.zero, Handles.CircleHandleCap);

            if (!EditorGUI.EndChangeCheck())
                return;
            Undo.RecordObject(goo, "Changed Position");

            HandlePositionChangeHorizontal(goo, referenceHorizontal, position);
            HandlePositionChangeVertical  (goo, referenceVertical  , position);
            goo.Dirty = true;
        }

        private float GetHandleSizeArrow(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE_ARROW;
        }

        private float GetHandleSizeCircle(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE_CIRCLE;
        }
    }
}
#endif