#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace Gooey
{
    [EditorTool("Goo Size", typeof(Goo))]
    public class ToolGooSize: EditorTool
    {
        private struct Group
        {
            public List<Member> Members;
            public Goo Reference;
            public float Width;
            public float Height;

            public struct Member
            {
                public Goo Goo;
                public float Width;
                public float Height;
                public float Horizontal;
                public float Vertical;
                public float X;
                public float Y;

                public Member(Goo goo, float width, float height, float x, float y, float horizontal, float vertical)
                {
                    Goo        = goo;
                    Width      = width;
                    Height     = height;
                    X          = x;
                    Y          = y;
                    Horizontal = horizontal;
                    Vertical   = vertical;

                    if (goo.SizeHorizontalValue.Type == ValueType.DELTA && goo.GetReferenceSizeHorizontal(out Goo referenceHorizontal))
                        Width = referenceHorizontal.RectTransform.rect.width + width;
                    
                    if (goo.SizeVerticalValue.Type == ValueType.DELTA && goo.GetReferenceSizeVertical(out Goo referenceVertical))
                        Height = referenceVertical.RectTransform.rect.height + height;
                }
            }

            public Group(List<Goo> goo, Goo reference)
            {
                Reference = reference;

                Vector3 position = Vector3.zero;
                for (int i = 0; i < goo.Count; i++)
                    position += goo[i].Centre;
                position /= Mathf.Max(goo.Count, 1);

                Members = new List<Member>();
                for (int i = 0; i < goo.Count; i++)
                {
                    Vector3 difference = goo[i].Pivot - position;

                    Vector3 differenceHorizontal = Vector3.Project(difference, reference.Rightward);
                    float signHorizontal = differenceHorizontal.normalized == reference.Rightward ? 1f : -1f;

                    Vector3 differenceVertical = Vector3.Project(difference, reference.Upward);
                    float signVertical = differenceVertical.normalized == reference.Upward ? 1f : -1f;

                    Members.Add(new Member(goo[i],
                        goo[i].SizeHorizontalValue    .Float,
                        goo[i].SizeVerticalValue      .Float,
                        goo[i].PositionHorizontalValue.Float,
                        goo[i].PositionVerticalValue  .Float,
                        signHorizontal * differenceHorizontal.magnitude,
                        signVertical   * differenceVertical  .magnitude)
                        );
                }

                Width  = 0f;
                Height = 0f;

                Goo.Bounds bounds = GetBounds(reference, this, position);
                Width  = Mathf.Abs(bounds.HorizontalMax - bounds.HorizontalMin);
                Height = Mathf.Abs(bounds.VerticalMax   - bounds.VerticalMin  );
            }
        }

        private const float HANDLE_SCALE             = 10.00f;
        private const float HANDLE_SCALE_DOTTED_LINE = 04.00f;
        private const float PADDING = 0.1f;

        private List<Group> _groups = new List<Group>();

        public override GUIContent toolbarIcon => new GUIContent(Resources.Load<Texture>("goo_icon_size"), "Goo Size Tool");

        [MenuItem("Goo/Set Active Tool Goo Size #R", validate = false)]
        public static void SetActiveTool()
        {
            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                if (!Selection.gameObjects[i].TryGetComponent(out Goo goo))
                    continue;

                ToolManager.SetActiveTool(typeof(ToolGooSize));
                return;
            }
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
            _groups = new List<Group>();
            while (gooToGroup.Count > 0)
            {
                List<Goo> group = new List<Goo>();

                gooToGroup[0].GetReferenceSizeHorizontal(out Goo referenceHorizontal);
                gooToGroup[0].GetReferenceSizeVertical  (out Goo referenceVertical  );

                for (int i = gooToGroup.Count - 1; i >= 0; i--)
                {
                    gooToGroup[i].GetReferenceSizeHorizontal(out Goo otherReferenceHorizontal);
                    gooToGroup[i].GetReferenceSizeVertical  (out Goo otherReferenceVertical  );

                    if (   otherReferenceHorizontal.Rightward != referenceHorizontal.Rightward
                        || otherReferenceVertical  .Upward    != referenceVertical  .Upward)
                        continue;

                    group.Add(gooToGroup[i]);
                    gooToGroup.RemoveAt(i);
                }

                _groups.Add(new Group(group, referenceHorizontal));
            }
        }

        public override void OnToolGUI(EditorWindow window)
        {
            for (int i = 0; i < _groups.Count; i++)
                HandleSizeChange(_groups[i]);
        }

        private void HandleSizeChange(Group group)
        {
            if (group.Members.Count <= 1)
            {
                HandleSizeChangeSingle(group);
                return;
            }

            Vector3 position = Vector3.zero;
            for (int i = 0; i < group.Members.Count; i++)
                position += group.Members[i].Goo.Centre;
            position /= Mathf.Max(group.Members.Count, 1);

            Goo.Bounds bounds = DrawBoundsReference(group.Reference, group, position);

            Vector3 directionHorizontal = group.Reference.Rightward;
            Vector3 directionVertical   = group.Reference.Upward;
            Vector3 positionHorizontal  = position + (directionHorizontal * bounds.HorizontalMax) + (directionHorizontal * PADDING);
            Vector3 positionVertical    = position + (directionVertical   * bounds.VerticalMax  ) + (directionVertical   * PADDING);

            Handles.color = Color.white;
            Handles.DrawDottedLine(position, positionHorizontal, HANDLE_SCALE_DOTTED_LINE);
            Handles.DrawDottedLine(position, positionVertical  , HANDLE_SCALE_DOTTED_LINE);

            bool tick = false;
            tick |= HandleSizeChangeHorizontalGroup(group, position, positionHorizontal, directionHorizontal);
            tick |= HandleSizeChangeVerticalGroup  (group, position, positionVertical  , directionVertical  );

            if (!tick)
                return;

            for (int i = 0; i < group.Members.Count; i++)
                group.Members[i].Goo.Root.Tick();

        }

        private void HandleSizeChangeSingle(Group group)
        {
            bool tick = false;
            tick |= HandleSizeChangeHorizontalSingle(group);
            tick |= HandleSizeChangeVerticalSingle  (group);

            if (!tick)
                return;

            group.Members[0].Goo.Root.Tick();
        }

        private bool HandleSizeChangeHorizontalGroup(Group group, Vector3 centre, Vector3 position, Vector3 direction)
        {
            Handles.color = Handles.xAxisColor;

            EditorGUI.BeginChangeCheck();

            int controlID = GUIUtility.GetControlID("SliderHash".GetHashCode(), FocusType.Passive);
            Handles.CapFunction capFunctionLayout = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(controlID   , position, group.Reference.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Layout );
            Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(int.MinValue, position, group.Reference.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Repaint);

            Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionRender,
                0f);

            Vector3 nextPosition = Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionLayout,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            for (int i = 0; i < group.Members.Count; i++)
                group.Members[i].Goo.Dirty = true;

            Undo.RecordObjects(group.Members.Select(member => member.Goo).ToArray(), "Changed Goo Size");

            Vector3 difference = (nextPosition - (direction * PADDING)) - centre;
            float width = Vector2.Angle(difference.normalized, direction) < 90f ? difference.magnitude * 2f : 0f;

            for (int i = 0; i < group.Members.Count; i++)
                HandleSizeChangeHorizontalGroup(group, group.Members[i], width);

            return true;
        }

        private void HandleSizeChangeHorizontalGroup(Group group, Group.Member member, float width)
        {
            if (!member.Goo.GetReferencePositionHorizontal(out Goo reference))
                return;

            if (member.Goo.SizeHorizontalValue.Type == ValueType.DELTA)
                member.Goo.SizeHorizontalValue.Float = ((member.Width / group.Width) * width) - reference.RectTransform.rect.width;
            else
                member.Goo.SizeHorizontalValue.Float = (member.Width / group.Width) * width;

            float horizontal = (member.Horizontal / group.Width) * width;

            // prevent NaN zero divisions
            float r = reference.RectTransform.rect.width != 0 ? reference.RectTransform.rect.width : 1f;
            float s = member.Goo.Scale.x != 0 ? member.Goo.Scale.x : 1f;
            
            float d = (horizontal - member.Horizontal) / s;

            switch (member.Goo.PositionHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: member.Goo.PositionHorizontalValue.Float = member.X + ((d / r) * 100f); break;
                case ValueType.VALUE     : member.Goo.PositionHorizontalValue.Float = member.X + d               ; break;
            }
        }

        private bool HandleSizeChangeHorizontalSingle(Group group)
        {
            Goo goo = group.Members[0].Goo;
            if (!goo.GetReferenceSizeHorizontal(out Goo reference))
                return false;

            Vector3 position  = goo.PivotHorizontal > 0 ?  goo.Left      : goo.Right;
            Vector3 direction = goo.PivotHorizontal > 0 ? -goo.Rightward : goo.Rightward;

            Handles.color = Color.white;
            Handles.DrawDottedLine(goo.Centre, position, HANDLE_SCALE_DOTTED_LINE);

            Handles.color = Handles.xAxisColor;

            EditorGUI.BeginChangeCheck();

            int controlID = GUIUtility.GetControlID("SliderHash".GetHashCode(), FocusType.Passive);
            Handles.CapFunction capFunctionLayout = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(controlID   , position, goo.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Layout );
            Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(int.MinValue, position, goo.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Repaint);

            Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionRender,
                0f);

            Vector3 nextPosition = Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionLayout,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            goo.DirtySizeHorizontal = true;

            Undo.RecordObject(goo, "Changed Goo Size");

            Vector3 origin = goo.RectTransform.position - (goo.Upward * goo.PivotVertical * (goo.Height / 2f));
            Vector3 difference = nextPosition - origin;

            float x = 1f - Mathf.Abs(goo.PivotHorizontal);
            float d = (x / (2f - x));

            //Debug.DrawLine(origin, origin + difference, Color.green, Time.deltaTime);
            //Debug.DrawLine(origin, origin + ((-difference.normalized) * (d * difference.magnitude)), Color.magenta, Time.deltaTime);

            float width = Vector2.Angle(difference.normalized, direction) < 90f
                ? difference.magnitude + (d * difference.magnitude)
                : 0f;

            float r = reference.RectTransform.rect.width != 0 ? reference.RectTransform.rect.width : 1f;
            float s = goo.Scale.x != 0 ? goo.Scale.x : 1f;
            float w = width / s;
            float m = -(reference.Width / reference.Scale.x);

            switch (goo.SizeHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = Mathf.Max(0f, ((w / r) * 100f)); break;
                case ValueType.VALUE     : goo.SizeHorizontalValue.Float = Mathf.Max(0f, w               ); break;
                case ValueType.DELTA     : goo.SizeHorizontalValue.Float = Mathf.Max(m    , w - r           ); break;
            }

            return true;
        }

        private bool HandleSizeChangeVerticalGroup(Group group, Vector3 centre, Vector3 position, Vector3 direction)
        {
            Handles.color = Handles.yAxisColor;

            EditorGUI.BeginChangeCheck();

            int controlID = GUIUtility.GetControlID("SliderHash".GetHashCode(), FocusType.Passive);
            Handles.CapFunction capFunctionLayout = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(controlID   , position, group.Reference.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Layout );
            Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(int.MinValue, position, group.Reference.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Repaint);

            Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionRender,
                0f);

            Vector3 nextPosition = Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionLayout,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            for (int i = 0; i < group.Members.Count; i++)
                group.Members[i].Goo.Dirty = true;

            Undo.RecordObjects(group.Members.Select(member => member.Goo).ToArray(), "Changed Goo Size");

            Vector3 difference = (nextPosition - (direction * PADDING)) - centre;
            float height = Vector2.Angle(difference.normalized, direction) < 90f ? difference.magnitude * 2f : 0f;

            for (int i = 0; i < group.Members.Count; i++)
                HandleSizeChangeVerticalGroup(group, group.Members[i], height);

            return true;
        }

        private void HandleSizeChangeVerticalGroup(Group group, Group.Member member, float height)
        {
            if (!member.Goo.GetReferencePositionVertical(out Goo reference))
                return;

            if (member.Goo.SizeVerticalValue.Type == ValueType.DELTA)
                member.Goo.SizeVerticalValue.Float = ((member.Height / group.Height) * height) - reference.RectTransform.rect.height;
            else
                member.Goo.SizeVerticalValue.Float = (member.Height / group.Height) * height;

            float vertical = (member.Vertical / group.Height) * height;

            // prevent NaN zero divisions
            float r = reference.RectTransform.rect.height != 0 ? reference.RectTransform.rect.height : 1f;
            float s = member.Goo.Scale.y != 0 ? member.Goo.Scale.y : 1f;
            
            float d = (vertical - member.Vertical) / s;

            switch (member.Goo.PositionVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: member.Goo.PositionVerticalValue.Float = member.Y + ((d / r) * 100f); break;
                case ValueType.VALUE     : member.Goo.PositionVerticalValue.Float = member.Y + d               ; break;
            }
        }

        private bool HandleSizeChangeVerticalSingle(Group group)
        {
            Goo goo = group.Members[0].Goo;
            if (!goo.GetReferenceSizeVertical(out Goo reference))
                return false;

            Vector3 position  = goo.PivotVertical > 0 ?  goo.Bottom : goo.Top;
            Vector3 direction = goo.PivotVertical > 0 ? -goo.Upward : goo.Upward;

            Handles.color = Color.white;
            Handles.DrawDottedLine(goo.Centre, position, HANDLE_SCALE_DOTTED_LINE);

            Handles.color = Handles.yAxisColor;

            EditorGUI.BeginChangeCheck();

            int controlID = GUIUtility.GetControlID("SliderHash".GetHashCode(), FocusType.Passive);
            Handles.CapFunction capFunctionLayout = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(controlID   , position, goo.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Layout );
            Handles.CapFunction capFunctionRender = (controlID, position, rotation, size, eventType) => Handles.CubeHandleCap(int.MinValue, position, goo.Rotation, HandleUtility.GetHandleSize(position) / HANDLE_SCALE, EventType.Repaint);

            Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionRender,
                0f);

            Vector3 nextPosition = Handles.Slider(
                position,
                direction,
                HandleUtility.GetHandleSize(position) / HANDLE_SCALE,
                capFunctionLayout,
                0f);

            if (!EditorGUI.EndChangeCheck())
                return false;

            goo.DirtySizeVertical = true;

            Undo.RecordObject(goo, "Changed Goo Size");

            Vector3 origin = goo.RectTransform.position - (goo.Rightward * goo.PivotHorizontal * (goo.Width/ 2f));
            Vector3 difference = nextPosition - origin;

            float x = 1f - Mathf.Abs(goo.PivotVertical);
            float d = (x / (2f - x));

            //Debug.DrawLine(origin, origin + difference, Color.green, Time.deltaTime);
            //Debug.DrawLine(origin, origin + ((-difference.normalized) * (d * difference.magnitude)), Color.magenta, Time.deltaTime);

            float height = Vector2.Angle(difference.normalized, direction) < 90f
                ? difference.magnitude + (d * difference.magnitude)
                : 0f;

            float r = reference.RectTransform.rect.height != 0 ? reference.RectTransform.rect.height : 1f;
            float s = goo.Scale.y != 0 ? goo.Scale.y : 1f;
            float h = height / s;
            float m = -(reference.Height / reference.Scale.y);

            switch (goo.SizeVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = Mathf.Max(0f, ((h / r) * 100f)); break;
                case ValueType.VALUE     : goo.SizeVerticalValue.Float = Mathf.Max(0f, h               ); break;
                case ValueType.DELTA     : goo.SizeVerticalValue.Float = Mathf.Max(m    , h - r           ); break;
            }
            return true;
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

        private Goo.Bounds DrawBoundsReference(Goo reference, Group group, Vector3 position)
        {
            Goo.Bounds bounds = GetBounds(reference, group, position);

            Vector3 tl = (position + (reference.Rightward * bounds.HorizontalMin) - (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMax) + (reference.Upward * PADDING));
            Vector3 tr = (position + (reference.Rightward * bounds.HorizontalMax) + (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMax) + (reference.Upward * PADDING));
            Vector3 br = (position + (reference.Rightward * bounds.HorizontalMax) + (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMin) - (reference.Upward * PADDING));
            Vector3 bl = (position + (reference.Rightward * bounds.HorizontalMin) - (reference.Rightward * PADDING) + (reference.Upward * bounds.VerticalMin) - (reference.Upward * PADDING));

            Handles.color = Color.yellow;
            Handles.DrawLine(tl, tr, 0.35f);
            Handles.DrawLine(tr, br, 0.35f);
            Handles.DrawLine(br, bl, 0.35f);
            Handles.DrawLine(bl, tl, 0.35f);

            return bounds;
        }

        private static Goo.Bounds GetBounds(Goo goo, Vector3 cameraPosition, Vector3 position, Vector3 forward, Vector3 rightward, Vector3 upward)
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

        private static Goo.Bounds GetBounds(Goo reference, Group group, Vector3 position)
        {
            List<Goo.Bounds> groupBounds = new List<Goo.Bounds>();
            for (int i = 0; i < group.Members.Count; i++)
                groupBounds.Add(GetBounds(reference, group.Members[i].Goo, position));

            Goo.Bounds bounds = groupBounds[0];
            for (int i = 1; i < groupBounds.Count; i++)
            {
                bounds.HorizontalMin = Mathf.Min(bounds.HorizontalMin, groupBounds[i].HorizontalMin);
                bounds.HorizontalMax = Mathf.Max(bounds.HorizontalMax, groupBounds[i].HorizontalMax);
                bounds.VerticalMin   = Mathf.Min(bounds.VerticalMin  , groupBounds[i].VerticalMin  );
                bounds.VerticalMax   = Mathf.Max(bounds.VerticalMax  , groupBounds[i].VerticalMax  );
            }

            return bounds;
        }

        private static Goo.Bounds GetBounds(Goo remote, Goo local, Vector3 position)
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