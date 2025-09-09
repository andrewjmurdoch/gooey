#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace Gooey
{
    [EditorTool("Goo Size", typeof(Goo))]
    public class ToolGooSize: EditorTool
    {
        private const float HANDLE_SCALE             = 07.00f;
        private const float HANDLE_SCALE_PIVOT       = 18.00f;
        private const float HANDLE_SCALE_DOTTED_LINE = 04.00f;

        public override GUIContent toolbarIcon => new GUIContent(Resources.Load<Texture>("goo_icon_size"), "Goo Size Tool");

        [MenuItem("Goo/Set Active Tool Goo Size #R", validate = false)]
        public static void SetActiveTool()
        {
            if (Selection.transforms.Length != 1)
                return;

            if (!Selection.transforms[0].TryGetComponent(out Goo goo))
                return;

            ToolManager.SetActiveTool(typeof(ToolGooSize));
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

            HandleSizeChange(goo);
        }

        private void HandleSizeChange(Goo goo)
        {
            if (goo.Parent == null)
                return;

            //Handles.color = Color.white;
            //Handles.FreeMoveHandle(goo.Pivot, GetHandleSizePivot(goo), Vector3.zero, Handles.CircleHandleCap);

            HandleSizeChangeVertical  (goo);
            HandleSizeChangeHorizontal(goo);

            goo.Root.Tick();
        }

        private void HandleSizeChangeHorizontal(Goo goo)
        {
            Handles.color = Color.white;
            Handles.DrawDottedLine(goo.Centre, goo.PivotHorizontal > 0
                ? goo.Left
                : goo.Right
                , HANDLE_SCALE_DOTTED_LINE);

            Handles.color = Handles.xAxisColor;

            EditorGUI.BeginChangeCheck();

            Vector3 position = Handles.FreeMoveHandle(
                goo.PivotHorizontal > 0
                    ? goo.Left
                    : goo.Right,
                GetHandleSize(goo),
                Vector3.zero,
                Handles.CircleHandleCap);

            if (!EditorGUI.EndChangeCheck())
                return;
            Undo.RecordObject(goo, "Changed Size");

            HandleSizeChangeHorizontal(goo, position);
            goo.Dirty = true;
        }

        private void HandleSizeChangeHorizontal(Goo goo, Vector3 position)
        {
            if (!goo.GetReferenceSizeHorizontal(out Goo reference))
                return;

            // prevent NaN zero divisions
            float r = reference.RectTransform.rect.width != 0 ? reference.RectTransform.rect.width : 1f;
            float s = goo.Scale.x  != 0 ? goo.Scale.x  : 1f;

            void HandleSizeChangeHorizontalLeft()
            {
                Vector3 difference = Quaternion.Inverse(goo.Rotation) * (position - goo.Left);
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Upward);

                if (projected.normalized == reference.Leftward)
                    projected = Vector3.zero;

                float w = projected.magnitude;
                float xv = w / s;
                float xp = ((w / r) / s) * 100f;
                float xd = xv - r;

                switch (goo.SizeHorizontalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = xp; break;
                    case ValueType.VALUE     : goo.SizeHorizontalValue.Float = xv; break;
                    case ValueType.DELTA     : goo.SizeHorizontalValue.Float = xd; break;
                }
            }

            void HandleSizeChangeHorizontalRight()
            {
                Handles.DrawDottedLine(goo.Centre, goo.Pivot, 4f);

                Vector3 difference = Quaternion.Inverse(goo.Rotation) * (position - goo.Right);
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Upward);

                if (projected.normalized == reference.Rightward)
                    projected = Vector3.zero;

                float w = projected.magnitude;
                float xv = w / s;
                float xp = ((w / r) / s) * 100f;
                float xd = xv - r;

                switch (goo.SizeHorizontalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = xp; break;
                    case ValueType.VALUE     : goo.SizeHorizontalValue.Float = xv; break;
                    case ValueType.DELTA     : goo.SizeHorizontalValue.Float = xd; break;
                }
            }

            switch (goo.PivotHorizontal)
            {
                case <= 0: HandleSizeChangeHorizontalLeft (); break;
                case >  0: HandleSizeChangeHorizontalRight(); break;
            }
        }

        private void HandleSizeChangeVertical(Goo goo)
        {
            Handles.color = Color.white;
            Handles.DrawDottedLine(goo.Centre, goo.PivotVertical > 0
                ? goo.Bottom
                : goo.Top
                , HANDLE_SCALE_DOTTED_LINE);

            Handles.color = Handles.yAxisColor;

            EditorGUI.BeginChangeCheck();

            Vector3 position = Handles.FreeMoveHandle(
                goo.PivotVertical > 0
                    ? goo.Bottom
                    : goo.Top,
                GetHandleSize(goo),
                Vector3.zero,
                Handles.CircleHandleCap);

            if (!EditorGUI.EndChangeCheck())
                return;
            Undo.RecordObject(goo, "Changed Size");

            HandleSizeChangeVertical(goo, position);
            goo.Dirty = true;
        }

        private void HandleSizeChangeVertical(Goo goo, Vector3 position)
        {
            if (!goo.GetReferenceSizeVertical(out Goo reference))
                return;

            // prevent NaN zero divisions
            float r = reference.RectTransform.rect.height != 0 ? reference.RectTransform.rect.height : 1f;
            float s = goo.Scale.y   != 0 ? goo.Scale.y   : 1f;

            void HandleSizeChangeVerticalBottom()
            {
                Vector3 difference = Quaternion.Inverse(goo.Rotation) * (position - goo.Bottom);
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Rightward);

                if (projected.normalized == reference.Downward)
                    projected = Vector3.zero;

                float h = projected.magnitude;
                float yv = h / s;
                float yp = ((h / r) / s) * 100f;
                float yd = yv - r;

                switch (goo.SizeVerticalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = yp; break;
                    case ValueType.VALUE     : goo.SizeVerticalValue.Float = yv; break;
                    case ValueType.DELTA     : goo.SizeVerticalValue.Float = yd; break;
                }
            }

            void HandleSizeChangeVerticalTop()
            {
                Vector3 difference = Quaternion.Inverse(goo.Rotation) * (position - goo.Top);
                Vector3 projected = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(difference, reference.Forward), reference.Rightward);

                if (projected.normalized == reference.Upward)
                    projected = Vector3.zero;

                float h = projected.magnitude;
                float yv = h / s;
                float yp = ((h / r) / s) * 100f;
                float yd = yv - r;

                switch (goo.SizeVerticalValue.Type)
                {
                    case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = yp; break;
                    case ValueType.DELTA     : goo.SizeVerticalValue.Float = yd; break;
                    case ValueType.VALUE     : goo.SizeVerticalValue.Float = yv; break;
                }
            }

            switch (goo.PivotVertical)
            {
                case <= 0: HandleSizeChangeVerticalBottom(); break;
                case >  0: HandleSizeChangeVerticalTop   (); break;
            }
        }

        private float GetHandleSize(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE;
        }

        private float GetHandleSizePivot(Goo goo)
        {
            return HandleUtility.GetHandleSize(goo.Centre) / HANDLE_SCALE_PIVOT;
        }
    }
}
#endif