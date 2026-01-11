#if UNITY_EDITOR
using System.Collections.Generic;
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

        private const float PADDING = 0.1f;

        private List<List<Goo>> _groups = new List<List<Goo>>();

        public override GUIContent toolbarIcon => new GUIContent(Resources.Load<Texture>("goo_icon_position"), "Goo Position Tool");

        [MenuItem("Goo/Set Active Tool Goo Position #W", validate = false)]
        public static void SetActiveTool()
        {
            ToolManager.SetActiveTool(typeof(ToolGooPosition));
        }

        public override void OnActivated()
        {
            ValidateSelection();

            Selection.selectionChanged -= ValidateSelection;
            Selection.selectionChanged += ValidateSelection;
        }

        public override void OnWillBeDeactivated()
        {
            Selection.selectionChanged -= ValidateSelection;
        }

        public void ValidateSelection()
        {
            List<Goo> goo = new List<Goo>();
            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                if (!Selection.gameObjects[i].TryGetComponent(out Goo selection))
                    continue;
                goo.Add(selection);
            }

            // remove all goo which have a parent selected, or no parents
            List<int> indices = new List<int>();
            for (int i = goo.Count - 1; i >= 0; i--)
            {
                if (goo[i].Parent != null && !goo.Contains(goo[i].Parent))
                    continue;

                indices.Add(i);
            }
            for (int i = 0; i < indices.Count; i++)
                goo.RemoveAt(indices[i]);

            // group based on reference up/right
            List<Goo> gooToGroup = new List<Goo>(goo);
            _groups = new List<List<Goo>>();
            while (gooToGroup.Count > 0)
            {
                List<Goo> group = new List<Goo>();

                gooToGroup[0].GetReferencePositionHorizontal(out Goo referenceHorizontal);
                gooToGroup[0].GetReferencePositionVertical  (out Goo referenceVertical  );

                for (int i = gooToGroup.Count - 1; i >= 0; i--)
                {
                    gooToGroup[i].GetReferencePositionHorizontal(out Goo otherReferenceHorizontal);
                    gooToGroup[i].GetReferencePositionVertical  (out Goo otherReferenceVertical  );

                    if (   otherReferenceHorizontal.Rightward != referenceHorizontal.Rightward
                        || otherReferenceVertical  .Upward    != referenceVertical  .Upward)
                        continue;

                    group.Add(gooToGroup[i]);
                    gooToGroup.RemoveAt(i);
                }

                _groups.Add(group);
            }
        }

        public override void OnToolGUI(EditorWindow window)
        {
            for (int i = 0; i < _groups.Count; i++)
                HandlePositionChange(_groups[i]);
        }

        private void HandlePositionChange(List<Goo> group)
        {
            if (!group[0].GetReferencePositionHorizontal(out Goo reference))
                return;

            Vector3 position = Vector3.zero;
            for (int i = 0; i < group.Count; i++)
                position += group[i].RectTransform.position;
            position /= Mathf.Max(group.Count, 1);

            if (group.Count > 1)
                DrawBoundsReference(reference, group, position);

            bool tick = false;
            tick |= HandlePositionChangeHorizontal(group, position);
            tick |= HandlePositionChangeVertical  (group, position);
            tick |= HandlePositionChangeBoth      (group, position);

            if (!tick)
                return;

            for (int i = 0; i < group.Count; i++)
                    group[i].Root.Tick();
        }

        private bool HandlePositionChangeHorizontal(List<Goo> group, Vector3 position)
        {
            if (!group[0].GetReferencePositionHorizontal(out Goo reference))
                return false;

            Handles.color = Handles.xAxisColor;

            EditorGUI.BeginChangeCheck();

            Vector3 nextPosition = Handles.Slider(position,
                reference.Rightward,
                GetHandleSizeArrow(position),
                Handles.ArrowHandleCap,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            for (int i = 0; i < group.Count; i++)
                group[i].DirtyPositionHorizontal = true;

            Undo.RecordObjects(group.ToArray(), "Changed Goo Position");

            Vector3 difference = nextPosition - position;
            for (int i = 0; i < group.Count; i++)
                HandlePositionChangeHorizontal(group[i], group[i].RectTransform.position + difference);

            return true;
        }

        private void HandlePositionChangeHorizontal(Goo goo, Vector3 position)
        {
            if (!goo.GetReferencePositionHorizontal(out Goo reference))
                return;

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

        private bool HandlePositionChangeVertical(List<Goo> group, Vector3 position)
        {
            if (!group[0].GetReferencePositionVertical(out Goo reference))
                return false;

            Handles.color = Handles.yAxisColor;

            EditorGUI.BeginChangeCheck();

             Vector3 nextPosition = Handles.Slider(position,
                reference.Upward,
                GetHandleSizeArrow(position),
                Handles.ArrowHandleCap,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            for (int i = 0; i < group.Count; i++)
                group[i].DirtyPositionVertical = true;

            Undo.RecordObjects(group.ToArray(), "Changed Goo Position");

            Vector3 difference = nextPosition - position;
            for (int i = 0; i < group.Count; i++)
                HandlePositionChangeVertical(group[i], group[i].RectTransform.position + difference);

            return true;
        }

        private void HandlePositionChangeVertical(Goo goo, Vector3 position)
        {
            if (!goo.GetReferencePositionHorizontal(out Goo reference))
                return;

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
        
        private bool HandlePositionChangeBoth(List<Goo> group, Vector3 position)
        {
            if (!group[0].GetReferencePositionHorizontal(out Goo referenceHorizontal))
                return false;

            if (!group[0].GetReferencePositionVertical(out Goo referenceVertical))
                return false;

            Handles.color = Color.green;

            EditorGUI.BeginChangeCheck();

            Vector3 nextPosition = Handles.FreeMoveHandle(position, GetHandleSizeCircle(position), Vector3.zero, Handles.CircleHandleCap);

            if (!EditorGUI.EndChangeCheck())
                return false;

            for (int i = 0; i < group.Count; i++)
            {
                group[i].DirtyPositionHorizontal = true;
                group[i].DirtyPositionVertical   = true;
            }

            Undo.RecordObjects(group.ToArray(), "Changed Goo Position");

            Vector3 difference = nextPosition - position;

            for (int i = 0; i < group.Count; i++)
            {
                HandlePositionChangeHorizontal(group[i], group[i].RectTransform.position + difference);
                HandlePositionChangeVertical  (group[i], group[i].RectTransform.position + difference);
            }

            return true;
        }
        
        private float GetHandleSizeArrow(Vector3 position)
        {
            return HandleUtility.GetHandleSize(position) / HANDLE_SCALE_ARROW;
        }

        private float GetHandleSizeCircle(Vector3 position)
        {
            return HandleUtility.GetHandleSize(position) / HANDLE_SCALE_CIRCLE;
        }

        private void DrawBoundsCamera(List<Goo> group, Vector3 position)
        {
            Camera camera = SceneView.currentDrawingSceneView.camera;
            Vector3 forward   = camera.transform.forward;
            Vector3 rightward = camera.transform.right;
            Vector3 upward    = camera.transform.up;

            List<Goo.Bounds> groupBounds = new List<Goo.Bounds>();
            for (int i = 0; i < group.Count; i++)
                groupBounds.Add(GetBounds(group[i], camera.transform.position, position, forward, rightward, upward));

            Goo.Bounds bounds = groupBounds[0];
            for (int i = 1; i < groupBounds.Count; i++)
            {
                bounds.HorizontalMin = Mathf.Min(bounds.HorizontalMin, groupBounds[i].HorizontalMin);
                bounds.HorizontalMax = Mathf.Max(bounds.HorizontalMax, groupBounds[i].HorizontalMax);
                bounds.VerticalMin   = Mathf.Min(bounds.VerticalMin  , groupBounds[i].VerticalMin);
                bounds.VerticalMax   = Mathf.Max(bounds.VerticalMax  , groupBounds[i].VerticalMax);
            }

            Vector3 tl = (position + (rightward * bounds.HorizontalMin) - (rightward * PADDING) + (upward * bounds.VerticalMax) + (upward * PADDING));
            Vector3 tr = (position + (rightward * bounds.HorizontalMax) + (rightward * PADDING) + (upward * bounds.VerticalMax) + (upward * PADDING));
            Vector3 br = (position + (rightward * bounds.HorizontalMax) + (rightward * PADDING) + (upward * bounds.VerticalMin) - (upward * PADDING));
            Vector3 bl = (position + (rightward * bounds.HorizontalMin) - (rightward * PADDING) + (upward * bounds.VerticalMin) - (upward * PADDING));

            Handles.color = Color.yellow;
            Handles.DrawLine(tl, tr, 0.35f);
            Handles.DrawLine(tr, br, 0.35f);
            Handles.DrawLine(br, bl, 0.35f);
            Handles.DrawLine(bl, tl, 0.35f);
        }

        private void DrawBoundsReference(Goo reference, List<Goo> group, Vector3 position)
        {
            List<Goo.Bounds> groupBounds = new List<Goo.Bounds>();
            for (int i = 0; i < group.Count; i++)
                groupBounds.Add(GetBounds(reference, group[i], position));

            Goo.Bounds bounds = groupBounds[0];
            for (int i = 1; i < groupBounds.Count; i++)
            {
                bounds.HorizontalMin = Mathf.Min(bounds.HorizontalMin, groupBounds[i].HorizontalMin);
                bounds.HorizontalMax = Mathf.Max(bounds.HorizontalMax, groupBounds[i].HorizontalMax);
                bounds.VerticalMin   = Mathf.Min(bounds.VerticalMin  , groupBounds[i].VerticalMin  );
                bounds.VerticalMax   = Mathf.Max(bounds.VerticalMax  , groupBounds[i].VerticalMax  );
            }

            Vector3 tl = (position + (reference.Rightward * bounds.HorizontalMin) - (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMax) + (reference.Upward * PADDING));
            Vector3 tr = (position + (reference.Rightward * bounds.HorizontalMax) + (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMax) + (reference.Upward * PADDING));
            Vector3 br = (position + (reference.Rightward * bounds.HorizontalMax) + (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMin) - (reference.Upward * PADDING));
            Vector3 bl = (position + (reference.Rightward * bounds.HorizontalMin) - (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMin) - (reference.Upward * PADDING));

            Handles.color = Color.yellow;
            Handles.DrawLine(tl, tr, 0.35f);
            Handles.DrawLine(tr, br, 0.35f);
            Handles.DrawLine(br, bl, 0.35f);
            Handles.DrawLine(bl, tl, 0.35f);
        }

        public Goo.Bounds GetBounds(Goo goo, Vector3 cameraPosition, Vector3 position, Vector3 forward, Vector3 rightward, Vector3 upward)
        {
            Plane plane = new Plane(-forward, position);

            Vector3 directionA = (goo.A - cameraPosition).normalized;
            Vector3 directionB = (goo.B - cameraPosition).normalized;
            Vector3 directionC = (goo.C - cameraPosition).normalized;
            Vector3 directionD = (goo.D - cameraPosition).normalized;

            Ray rayA = new Ray(cameraPosition, directionA);
            Ray rayB = new Ray(cameraPosition, directionB);
            Ray rayC = new Ray(cameraPosition, directionC);
            Ray rayD = new Ray(cameraPosition, directionD);

            plane.Raycast(rayA, out float distanceA);
            plane.Raycast(rayB, out float distanceB);
            plane.Raycast(rayC, out float distanceC);
            plane.Raycast(rayD, out float distanceD);

            Vector3 a = cameraPosition + (directionA * distanceA);
            Vector3 b = cameraPosition + (directionB * distanceB);
            Vector3 c = cameraPosition + (directionC * distanceC);
            Vector3 d = cameraPosition + (directionD * distanceD);

            // localize projected corners
            Vector3 aL = Vector3.ProjectOnPlane(a - position, forward);
            Vector3 bL = Vector3.ProjectOnPlane(b - position, forward);
            Vector3 cL = Vector3.ProjectOnPlane(c - position, forward);
            Vector3 dL = Vector3.ProjectOnPlane(d - position, forward);

            float GetBound(Vector3 normal, Vector3 direction)
            {
                Vector3 aP = Vector3.ProjectOnPlane(aL, normal);
                Vector3 bP = Vector3.ProjectOnPlane(bL, normal);
                Vector3 cP = Vector3.ProjectOnPlane(cL, normal);
                Vector3 dP = Vector3.ProjectOnPlane(dL, normal);

                bool Directionward(Vector3 v) => (v).normalized == direction;

                float max = -1f;
                if (Directionward(aP)) max = Mathf.Max(max, aP.magnitude);
                if (Directionward(bP)) max = Mathf.Max(max, bP.magnitude);
                if (Directionward(cP)) max = Mathf.Max(max, cP.magnitude);
                if (Directionward(dP)) max = Mathf.Max(max, dP.magnitude);

                if (max < 0)
                    return -Mathf.Min(aP.magnitude, bP.magnitude, cP.magnitude, dP.magnitude);

                return max;
            }

            return new Goo.Bounds()
            {
                HorizontalMin = -GetBound(upward   , -rightward),
                HorizontalMax =  GetBound(upward   ,  rightward),
                VerticalMin   = -GetBound(rightward, -upward   ),
                VerticalMax   =  GetBound(rightward,  upward   )
            };
        }

        public Goo.Bounds GetBounds(Goo remote, Goo local, Vector3 position)
        {
            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(local.A, remote.Forward);
            Vector3 b = Vector3.ProjectOnPlane(local.B, remote.Forward);
            Vector3 c = Vector3.ProjectOnPlane(local.C, remote.Forward);
            Vector3 d = Vector3.ProjectOnPlane(local.D, remote.Forward);

            // localize projected corners
            Vector3 aL = Vector3.ProjectOnPlane(a - position, remote.Forward);
            Vector3 bL = Vector3.ProjectOnPlane(b - position, remote.Forward);
            Vector3 cL = Vector3.ProjectOnPlane(c - position, remote.Forward);
            Vector3 dL = Vector3.ProjectOnPlane(d - position, remote.Forward);

            float GetBound(Vector3 normal, Vector3 direction)
            {
                Vector3 aP = Vector3.ProjectOnPlane(aL, normal);
                Vector3 bP = Vector3.ProjectOnPlane(bL, normal);
                Vector3 cP = Vector3.ProjectOnPlane(cL, normal);
                Vector3 dP = Vector3.ProjectOnPlane(dL, normal);

                bool Directionward(Vector3 v) => (v).normalized == direction;

                float max = -1f;
                if (Directionward(aP)) max = Mathf.Max(max, aP.magnitude);
                if (Directionward(bP)) max = Mathf.Max(max, bP.magnitude);
                if (Directionward(cP)) max = Mathf.Max(max, cP.magnitude);
                if (Directionward(dP)) max = Mathf.Max(max, dP.magnitude);

                if (max < 0)
                    return -Mathf.Min(aP.magnitude, bP.magnitude, cP.magnitude, dP.magnitude);

                return max;
            }

            return new Goo.Bounds()
            { 
                HorizontalMin = -GetBound(remote.Upward   , remote.Leftward ),
                HorizontalMax =  GetBound(remote.Upward   , remote.Rightward),
                VerticalMin   = -GetBound(remote.Rightward, remote.Downward ),
                VerticalMax   =  GetBound(remote.Rightward, remote.Upward   )
            };
        }
    }
}
#endif