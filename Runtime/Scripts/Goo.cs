using System;
using System.Collections.Generic;
using TMPro;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif
using UnityEngine;

namespace Gooey
{
    [RequireComponent(typeof(RectTransform))]
    public class Goo : MonoBehaviour
    {
        public RectTransform RectTransform
        {
            get
            {
                return _rectTransform != null
                     ? _rectTransform
                     : _rectTransform = transform as RectTransform;
            }
        }
        [SerializeField, HideInInspector] private RectTransform _rectTransform = null;

        [SerializeField, HideInInspector] public BoxCollider   BoxCollider   = null;
        [SerializeField, HideInInspector] public BoxCollider2D BoxCollider2D = null;

        [SerializeField, HideInInspector] public TextMeshProUGUI TextMeshProUGUI = null;
        [SerializeField, HideInInspector] public TextMeshPro     TextMeshPro     = null;

        public Goo Parent => _parent;
        [SerializeField, HideInInspector] private Goo _parent = null;

        [SerializeField, HideInInspector] public List<Goo> Children = new List<Goo>();

        [Serializable]
        public class InspectorSettings
        {
            public bool FoldoutTransform    = true;
            public bool FoldoutPivot        = false;
            public bool FoldoutPosition     = true;
            public bool FoldoutSize         = true;
            public bool FoldoutSizeMatching = false;
            public bool FoldoutConstraints  = false;
            public bool FoldoutLayout       = false;
        }
        [SerializeField] public InspectorSettings Inspector = new InspectorSettings();

        // goo transform
        private const float SPACER = 20f;
        [Space(SPACER)]
        [Range(-1f, 1f)] public float PivotHorizontal = 0f;
        [Range(-1f, 1f)] public float PivotVertical   = 0f;

        [Space(SPACER)]
        private Goo                         ReferencePositionHorizontal         = null;
        private Goo                         ReferencePositionHorizontalOverride = null;

        [Space(SPACER / 4)]
        private Goo                         ReferencePositionVertical         = null;
        private Goo                         ReferencePositionVerticalOverride = null;

        [Space(SPACER)]
        public AlignmentHorizontal          PositionHorizontalAlignment       = AlignmentHorizontal.CENTRE;
        public Value                        PositionHorizontalValue           = new Value(ValueType.PERCENTAGE, 0f);
        
        [Space(SPACER)]
        public AlignmentVertical            PositionVerticalAlignment         = AlignmentVertical.CENTRE;
        public Value                        PositionVerticalValue             = new Value(ValueType.PERCENTAGE, 0f);

        [Space(SPACER)]
        public PositionConstraintHorizontal PositionConstraintHorizontal      = PositionConstraintHorizontal.NONE;
        public PositionConstraintVertical   PositionConstraintVertical        = PositionConstraintVertical  .NONE;

        [Space(SPACER)]
        public Goo                          ReferenceSizeHorizontal           = null;
        public Goo                          ReferenceSizeHorizontalOverride   = null;

        [Space(SPACER / 4)]
        public Goo                          ReferenceSizeVertical             = null;
        public Goo                          ReferenceSizeVerticalOverride     = null;

        [Space(SPACER)]
        public Size                         SizeHorizontal                    = Gooey.Size.EXPAND;
        public Value                        SizeHorizontalValue               = new Value(ValueType.PERCENTAGE, 50f);
        
        [Space(SPACER)]
        public Size                         SizeVertical                      = Gooey.Size.EXPAND;
        public Value                        SizeVerticalValue                 = new Value(ValueType.PERCENTAGE, 50f);
        
        [Space(SPACER)]
        public SizeMatching                 SizeMatching                      = SizeMatching.NONE;
        public SizeMatching                 SizeDeltaMatching                 = SizeMatching.NONE;
        public SizeChaining                 SizeChaining                      = SizeChaining.NONE;

        [Space(SPACER)]
        public SizeConstraintHorizontal     SizeConstraintHorizontal          = SizeConstraintHorizontal.NONE;
        public SizeConstraintVertical       SizeConstraintVertical            = SizeConstraintVertical  .NONE;

        [Space(SPACER)]
        public Layout                       LayoutHorizontal                  = Layout.NONE;
        public LayoutMode                   LayoutHorizontalMode              = LayoutMode.BOUNDS;
        public AlignmentHorizontal          LayoutHorizontalAlignment         = AlignmentHorizontal.LEFT;
        public Value                        LayoutHorizontalValue             = new Value(ValueType.PERCENTAGE, 0f);
        public bool                         LayoutHorizontalPadEdges          = true;
        
        [Space(SPACER)]
        public Layout                       LayoutVertical                    = Layout.NONE;
        public LayoutMode                   LayoutVerticalMode                = LayoutMode.BOUNDS;
        public AlignmentVertical            LayoutVerticalAlignment           = AlignmentVertical.TOP;
        public Value                        LayoutVerticalValue               = new Value(ValueType.PERCENTAGE, 0f);
        public bool                         LayoutVerticalPadEdges            = true;

        [Space(SPACER)]
        private float _ratioWidth  = 1f;
        private float _ratioHeight = 1f;

        // properties & utilities
        public Vector3 Pivot       => RectTransform.position;
        public Vector3 Centre      => RectTransform.position - (Rightward * PivotHorizontal * (Width / 2f)) - (Upward * PivotVertical * (Height / 2f));
        public Vector2 Size        => RectTransform.rect.size * RectTransform.lossyScale;
        public Vector2 Scale       => RectTransform.lossyScale;
        public Quaternion Rotation => RectTransform.rotation;

        public float Width  => Size.x;
        public float Height => Size.y;

        public Vector3 Rightward =>  RectTransform.right;
        public Vector3 Leftward  => -RectTransform.right;
        public Vector3 Upward    =>  RectTransform.up;
        public Vector3 Downward  => -RectTransform.up;
        public Vector3 Forward   =>  RectTransform.forward;
        public Vector3 Backward  => -RectTransform.forward;

        public Vector3 Left   => Centre + Leftward  * (Width  / 2f);
        public Vector3 Right  => Centre + Rightward * (Width  / 2f);
        public Vector3 Top    => Centre + Upward    * (Height / 2f);
        public Vector3 Bottom => Centre + Downward  * (Height / 2f);

        public Vector3 A => Centre + (Leftward  * (Width / 2f)) + (Upward   * (Height / 2f));
        public Vector3 B => Centre + (Rightward * (Width / 2f)) + (Upward   * (Height / 2f));
        public Vector3 C => Centre + (Rightward * (Width / 2f)) + (Downward * (Height / 2f));
        public Vector3 D => Centre + (Leftward  * (Width / 2f)) + (Downward * (Height / 2f));

        public struct Bounds
        {
            public float HorizontalMin;
            public float HorizontalMax;
            public float VerticalMin;
            public float VerticalMax;
        }

#if UNITY_EDITOR
        public bool InPrefabMode => PrefabStageUtility.GetPrefabStage(gameObject) != null;
#else
        public bool InPrefabMode => false;
#endif

        #region Unity Callbacks
        public void Reset()
        {
            ValidateParent();

            RectTransform.localPosition   = Vector3.zero;
            RectTransform.localScale      = Vector3.one;

            PositionHorizontalAlignment   = AlignmentHorizontal.CENTRE;
            PositionHorizontalValue.Type  = ValueType.PERCENTAGE;
            PositionHorizontalValue.Float = 0;

            PositionVerticalAlignment     = AlignmentVertical.CENTRE;
            PositionVerticalValue.Type    = ValueType.PERCENTAGE;
            PositionVerticalValue.Float   = 0;
                                          
            SizeHorizontal                = Gooey.Size.EXPAND;
            SizeHorizontalValue.Type      = ValueType.PERCENTAGE;
            SizeHorizontalValue.Float     = 50f;
                                          
            SizeVertical                  = Gooey.Size.EXPAND;
            SizeVerticalValue.Type        = ValueType.PERCENTAGE;
            SizeVerticalValue.Float       = 50f;

            SizeDeltaMatching             = SizeMatching.NONE;

            if (Parent == null)
            {
                RectTransform.anchorMin   = Vector3.zero;
                RectTransform.anchorMax   = Vector3.zero;

                SizeHorizontalValue.Type  = ValueType.VALUE;
                SizeHorizontalValue.Float = 1920f;

                SizeVerticalValue.Type    = ValueType.VALUE;
                SizeVerticalValue.Float   = 1080f;

                RectTransform.sizeDelta   = new Vector2(1920f, 1080f);
            }
        }

        public void Awake()
        {
            Validate();
        }

        void OnTransformParentChanged()
        {
            ValidateParent();
        }
        #endregion

        #region Tick
        public void Update()
        {
            if (Parent != null)
                return;

            Tick();
        }

        public void Tick()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Validate();
            }
#endif
            if (!isActiveAndEnabled)
                return;

            if (Parent == null)
            {
                TickParentless();
                return;
            }

            TickPivot();
            TickSize();
            TickPosition();
            TickConstraintSize();
            TickConstraintPosition();
            TickLayout();

            TickChildren();

            ReTickSize();
            TickBoxColliders();
        }

        private void TickParentless()
        {
            if (InPrefabMode)
                return;

            RectTransform.anchorMin   = Vector3.zero;
            RectTransform.anchorMax   = Vector3.zero;

            TickBoxColliders();
            TickChildren();
        }

        private void TickChildren()
        {
            for (int i = 0; i < Children.Count; i++)
            {
                Children[i].Tick();
            }
        }
        #endregion

        #region Validation
        public void Validate()
        {
            ValidateParent();
            ValidateChildren();
            ValidateReferences();
            ValidateBoxCollider();
            ValidateBoxCollider2D();
            ValidateTextMeshPro();
            ValidateTextMeshProUGUI();
        }

        private void ValidateParent()
        {
            Transform parent = RectTransform.parent;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                // no parent transform, no parent goo
                if (parent == null)
                {
                    _parent = null;
                    return;
                }

                // no parent goo, try to find one
                if (_parent == null)
                {
                    _parent = parent.GetComponent<Goo>();
                    return;
                }

                // outdated parent goo, update
                if (_parent.RectTransform != parent)
                {
                    _parent = parent.GetComponent<Goo>();
                    return;
                }

                return;
            }
#endif
            if (_parent != null)
                _parent.Children.Remove(this);

            if (parent == null)
            {
                _parent = null;
                return;
            }

            _parent = parent.GetComponent<Goo>();
            if (_parent == null)
                return;

            _parent.Children.Add(this);
        }

        private void ValidateChildren()
        {
            Children.Clear();
            for (int i = 0; i < RectTransform.childCount; i++)
            {
                Transform child = RectTransform.GetChild(i);
                if (!child.gameObject.activeInHierarchy || !child.TryGetComponent(out Goo childGoo))
                    continue;

                Children.Add(childGoo);
            }
        }

        private void ValidateBoxCollider()
        {
            if (BoxCollider != null)
                return;

            if (!TryGetComponent(out BoxCollider))
                return;
        }

        private void ValidateBoxCollider2D()
        {
            if (BoxCollider2D != null)
                return;

            if (!TryGetComponent(out BoxCollider2D))
                return;
        }

        private void ValidateTextMeshPro()
        {
            if (TextMeshPro != null)
                return;

            if (!TryGetComponent(out TextMeshPro))
                return;
        }

        private void ValidateTextMeshProUGUI()
        {
            if (TextMeshProUGUI != null)
                return;

            if (!TryGetComponent(out TextMeshProUGUI))
                return;
        }
        #endregion

        #region Pivot
        private void TickPivot()
        {
            PivotHorizontal = Mathf.Clamp(PivotHorizontal, -1f, 1f);
            PivotVertical   = Mathf.Clamp(PivotVertical  , -1f, 1f);
            RectTransform.pivot = new Vector2((PivotHorizontal + 1f) / 2f, (PivotVertical + 1f) / 2f);
        }
        #endregion

        #region Reference
        private void ValidateReferences()
        {
            ValidateReferenceHorizontal();
            ValidateReferenceVertical  ();
        }

        private void ValidateReferenceHorizontal()
        {
            FindReferenceHorizontal(out Goo reference);

            ReferencePositionHorizontal = reference;
            ReferenceSizeHorizontal     = reference;

            if (Children.Contains(ReferencePositionHorizontalOverride))
                ReferencePositionHorizontalOverride = null;

            if (Children.Contains(ReferenceSizeHorizontalOverride))
                ReferenceSizeHorizontalOverride = null;
        }

        public bool FindReferenceHorizontal(out Goo reference)
        {
            reference = Parent;

            if (reference == null)
                return false;

            if (reference.SizeHorizontal == Gooey.Size.SHRINK)
                return reference.FindReferenceHorizontal(out reference);

            return true;
        }

        private void ValidateReferenceVertical()
        {
            FindReferenceVertical(out Goo reference);

            ReferencePositionVertical = reference;
            ReferenceSizeVertical     = reference;

            if (Children.Contains(ReferencePositionVerticalOverride))
                ReferencePositionVerticalOverride = null;

            if (Children.Contains(ReferenceSizeVerticalOverride))
                ReferenceSizeVerticalOverride = null;
        }

        public bool FindReferenceVertical(out Goo reference)
        {
            reference = Parent;

            if (reference == null)
                return false;

            if (reference.SizeVertical == Gooey.Size.SHRINK)
                return reference.FindReferenceVertical(out reference);

            return true;
        }

        public bool GetReferencePositionHorizontal(out Goo reference)
        {
            if (ReferencePositionHorizontalOverride != null)
            {
                reference = ReferencePositionHorizontalOverride;
                return true;
            }

            reference = ReferencePositionHorizontal;
            return reference != null;
        }

        public bool GetReferencePositionVertical(out Goo reference)
        {
            if (ReferencePositionVerticalOverride != null)
            {
                reference = ReferencePositionVerticalOverride;
                return true;
            }

            reference = ReferencePositionVertical;
            return reference != null;
        }

        public bool GetReferenceSizeHorizontal(out Goo reference)
        {
            if (ReferenceSizeHorizontalOverride != null)
            {
                reference = ReferenceSizeHorizontalOverride;
                return true;
            }

            reference = ReferenceSizeHorizontal;
            return reference != null;
        }

        public bool GetReferenceSizeVertical(out Goo reference)
        {
            if (ReferenceSizeVerticalOverride != null)
            {
                reference = ReferenceSizeVerticalOverride;
                return true;
            }

            reference = ReferenceSizeVertical;
            return reference != null;
        }
        #endregion

        #region Size
        private void TickSize()
        {
            RectTransform.anchorMin = Vector3.zero;
            RectTransform.anchorMax = Vector3.one;

            if (SizeHorizontal == Gooey.Size.EXPAND) TickSizeHorizontalExpand();
            if (SizeVertical   == Gooey.Size.EXPAND) TickSizeVerticalExpand  ();
            
            if (   SizeHorizontal == Gooey.Size.SHRINK
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            TickSizeMatching();
        }

        private void ReTickSize()
        {
            if (   SizeHorizontal != Gooey.Size.SHRINK
                && SizeVertical   != Gooey.Size.SHRINK)
                return;

            RectTransform.anchorMin = Vector3.zero;
            RectTransform.anchorMax = Vector3.one;

            if (SizeHorizontal == Gooey.Size.SHRINK) TickSizeHorizontalShrink();
            if (SizeVertical   == Gooey.Size.SHRINK) TickSizeVerticalShrink  ();

            TickSizeMatching();

            TickChildren();
        }

        private void TickSizeMatching()
        {
            switch (SizeDeltaMatching)
            {
                case SizeMatching.NONE: break;
                case SizeMatching.HORIZONTAL: TickSizeDeltaMatchingHorizontal(); break;
                case SizeMatching.VERTICAL  : TickSizeDeltaMatchingVertical  (); break;
                case SizeMatching.MIN       : TickSizeDeltaMatchingMin       (); break;
                case SizeMatching.MAX       : TickSizeDeltaMatchingMax       (); break;
            }

            switch (SizeMatching)
            {
                case SizeMatching.NONE: break;
                case SizeMatching.HORIZONTAL: TickSizeMatchingHorizontal(); break;
                case SizeMatching.VERTICAL  : TickSizeMatchingVertical  (); break;
                case SizeMatching.MIN       : TickSizeMatchingMin       (); break;
                case SizeMatching.MAX       : TickSizeMatchingMax       (); break;
            }

            switch (SizeChaining)
            {
                case SizeChaining.NONE      : TickSizeChainingNone      (); break;
                case SizeChaining.HORIZONTAL: TickSizeChainingHorizontal(); break;
                case SizeChaining.VERTICAL  : TickSizeChainingVertical  (); break;
            }
        }

        private void TickSizeHorizontalExpand()
        {
            switch (SizeHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: SetWidthPercentage(SizeHorizontalValue.Float); break;
                case ValueType.VALUE     : SetWidthValue     (SizeHorizontalValue.Float); break;
            }
        }

        private void TickSizeHorizontalShrink()
        {
            float left  = 0f;
            float right = 0f;

            float s = Scale.x != 0 ? Scale.x : 1f;

            void GetHierarchyBounds(Goo goo)
            {
                for (int i = 0; i < goo.Children.Count; i++)
                {
                    Bounds bounds = goo.Children[i].GetBoundsRemote(this);
                    left  = Mathf.Min(left , bounds.HorizontalMin / s);
                    right = Mathf.Max(right, bounds.HorizontalMax / s);

                    GetHierarchyBounds(goo.Children[i]);
                }
            }
            GetHierarchyBounds(this);

            if (TextMeshPro != null)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshPro);
                left  = Mathf.Min(left , bounds.HorizontalMin / s);
                right = Mathf.Max(right, bounds.HorizontalMax / s);
            }

            if (TextMeshProUGUI != null)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshProUGUI);
                left  = Mathf.Min(left , bounds.HorizontalMin / s);
                right = Mathf.Max(right, bounds.HorizontalMax / s);
            }

            float GetWidthValueCentre()
            {
                left = Mathf.Abs(left);

                right = right / Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, PivotHorizontal));
                left  = left  / Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, PivotHorizontal));

                return Mathf.Max(right, left) * 2f;
            }

            float GetWidthValueLeft()
            {
                return Mathf.Max(0f, right);
            }

            float GetWidthValueRight()
            {
                return Mathf.Abs(Mathf.Min(0f, left));
            }

            switch (PivotHorizontal)
            {
                case  1f: SetWidthValue(GetWidthValueRight ()); break;
                case -1f: SetWidthValue(GetWidthValueLeft  ()); break;
                default : SetWidthValue(GetWidthValueCentre()); break;
            }
        }

        private void TickSizeVerticalExpand()
        {
            switch (SizeVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: SetHeightPercentage(SizeVerticalValue.Float); break;
                case ValueType.VALUE     : SetHeightValue     (SizeVerticalValue.Float); break;
            }
        }

        private void TickSizeVerticalShrink()
        {
            float bottom  = 0f;
            float top = 0f;

            float s = Scale.y != 0 ? Scale.y : 1f;

            void GetHierarchyBounds(Goo goo)
            {
                for (int i = 0; i < goo.Children.Count; i++)
                {
                    Bounds bounds = goo.Children[i].GetBoundsRemote(this);
                    bottom = Mathf.Min(bottom, bounds.VerticalMin / s);
                    top    = Mathf.Max(top   , bounds.VerticalMax / s);

                    GetHierarchyBounds(goo.Children[i]);
                }
            }
            GetHierarchyBounds(this);

            if (TextMeshPro != null)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshPro);
                bottom  = Mathf.Min(bottom, bounds.VerticalMin / s);
                top     = Mathf.Max(top   , bounds.VerticalMax / s);
            }

            if (TextMeshProUGUI != null)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshProUGUI);
                bottom  = Mathf.Min(bottom, bounds.VerticalMin / s);
                top     = Mathf.Max(top   , bounds.VerticalMax / s);
            }

            float GetHeightValueCentre()
            {
                bottom = Mathf.Abs(bottom);
                 
                top    = top    / Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, PivotVertical));
                bottom = bottom / Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, PivotVertical));

                return Mathf.Max(top, bottom) * 2f;
            }

            float GetHeightValueBottom()
            {
                return Mathf.Max(0f, top);
            }

            float GetHeightValueTop()
            {
                return Mathf.Abs(Mathf.Min(0f, bottom));
            }

            switch (PivotVertical)
            {
                case  1f: SetHeightValue(GetHeightValueTop   ()); break;
                case -1f: SetHeightValue(GetHeightValueBottom()); break;
                default : SetHeightValue(GetHeightValueCentre()); break;
            }
        }

        private void TickSizeMatchingHorizontal()
        {
            if (SizeVertical == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            sizeDelta.y = (Width / xL) - (Parent.Height / yR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingVertical()
        {
            if (SizeHorizontal == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;

            sizeDelta.x = (Height / yL) - (Parent.Width / xR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingMin()
        {
            if (   SizeHorizontal == Gooey.Size.SHRINK 
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            if (Width > Height)
            {
                sizeDelta.x = (Height / yL) - (Parent.Width / xR);
                RectTransform.sizeDelta = sizeDelta;
                return;
            }

            sizeDelta.y = (Width / xL) - (Parent.Height / yR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingMax()
        {
            if (   SizeHorizontal == Gooey.Size.SHRINK 
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            if (Width < Height)
            {
                sizeDelta.x = (Height / yL) - (Parent.Width / xR);
                RectTransform.sizeDelta = sizeDelta;
                return;
            }

            sizeDelta.y = (Width / xL) - (Parent.Height / yR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingHorizontal()
        {
            if (SizeVertical == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            sizeDelta.y = Mathf.Max(-(Parent.Height / yR), (Width / xL) - (Parent.Width / xR));
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingVertical()
        {
            if (SizeHorizontal == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            sizeDelta.x = Mathf.Max(-(Parent.Width / xR), (Height / yL) - (Parent.Height / yR));
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingMin()
        {
            if (   SizeHorizontal == Gooey.Size.SHRINK 
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            float width  = (Width  / xL) - (Parent.Width  / xR);
            float height = (Height / yL) - (Parent.Height / yR);
            float min = Mathf.Min(width, height);

            sizeDelta.x = Mathf.Max(-(Parent.Width  / xR), min);
            sizeDelta.y = Mathf.Max(-(Parent.Height / yR), min);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingMax()
        {
            if (   SizeHorizontal == Gooey.Size.SHRINK 
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            float width  = (Width  / xL) - (Parent.Width  / xR);
            float height = (Height / yL) - (Parent.Height / yR);
            float max = Mathf.Max(width, height);

            sizeDelta.x = max;
            sizeDelta.y = max;
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeChainingNone()
        {
            _ratioWidth  = Width  / (Height != 0 ? Height : 1f);
            _ratioHeight = Height / (Width  != 0 ? Width  : 1f);
        }

        private void TickSizeChainingHorizontal()
        {
            if (SizeVertical == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yR = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;

            sizeDelta.y = (_ratioHeight * (Width / xL)) - (Parent.Height / yR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeChainingVertical()
        {
            if (SizeHorizontal == Gooey.Size.SHRINK)
                return;

            Vector2 sizeDelta = RectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;

            sizeDelta.x = (_ratioWidth * (Height / yL)) - (Parent.Width / xR);
            RectTransform.sizeDelta = sizeDelta;
        }

        private void SetWidthPercentage(float width)
        {
            if (!GetReferenceSizeHorizontal(out Goo reference))
                return;

            SetWidthValue((width / 100f) * reference.RectTransform.rect.width);
        }

        private void SetWidthValue(float width)
        {
            float reference = Parent.RectTransform.rect.width;
            Vector2 sizeDelta = RectTransform.sizeDelta;

            sizeDelta.x = width - reference;
            RectTransform.sizeDelta = sizeDelta;
        }

        private void SetHeightPercentage(float height)
        {
            if (!GetReferenceSizeVertical(out Goo reference))
                return;

            SetHeightValue((height / 100f) * reference.RectTransform.rect.height);
        }

        private void SetHeightValue(float height)
        {
            float reference = Parent.RectTransform.rect.height;
            Vector2 sizeDelta = RectTransform.sizeDelta;

            sizeDelta.y = height - reference;
            RectTransform.sizeDelta = sizeDelta;
        }
        #endregion

        #region Position
        private void TickPosition()
        {
            TickPositionHorizontal();
            TickPositionVertical  ();
        }

        private void TickPositionHorizontal()
        {
            if (!GetReferencePositionHorizontal(out Goo reference))
                return;

            float x = 0f;

            switch (PositionHorizontalValue.Type)
            {
                case ValueType.VALUE      : x =  PositionHorizontalValue.Float; break;
                case ValueType.PERCENTAGE : x = (PositionHorizontalValue.Float / 100f) * reference.RectTransform.rect.width; break;
            }

            switch (PositionHorizontalAlignment)
            {
                case AlignmentHorizontal.LEFT  : x = -(reference.RectTransform.rect.width / 2f) + x; break;
                case AlignmentHorizontal.RIGHT : x =  (reference.RectTransform.rect.width / 2f) - x; break;
            }

            float s = Parent.Scale.x != 0f ? Parent.Scale.x : 1f;
            x -= Parent.PivotHorizontal * (Parent.RectTransform.rect.width / 2f);
            x -= (Parent.Centre - reference.Centre).x / s;

            RectTransform.localPosition = new Vector3(x, RectTransform.localPosition.y, RectTransform.localPosition.z);
        }

        private void TickPositionVertical()
        {
            if (!GetReferencePositionVertical(out Goo reference))
                return;

            float y = 0f;

            switch (PositionVerticalValue.Type)
            {
                case ValueType.VALUE      : y =  PositionVerticalValue.Float; break;
                case ValueType.PERCENTAGE : y = (PositionVerticalValue.Float / 100f) * reference.RectTransform.rect.height; break;
            }

            switch (PositionVerticalAlignment)
            {
                case AlignmentVertical.BOTTOM: y = -(reference.RectTransform.rect.height / 2f) + y; break;
                case AlignmentVertical.TOP   : y =  (reference.RectTransform.rect.height / 2f) - y; break;
            }

            float s = Parent.Scale.y != 0f ? Parent.Scale.y : 1f;
            y -= Parent.PivotVertical * (Parent.RectTransform.rect.height / 2f);
            y -= (Parent.Centre - reference.Centre).y / s;

            RectTransform.localPosition = new Vector3(RectTransform.localPosition.x, y, RectTransform.localPosition.z);
        }
        #endregion

        #region Constraint
        private void TickConstraintSize()
        {
            if (    SizeConstraintHorizontal != SizeConstraintHorizontal.NONE
                 && SizeConstraintVertical   != SizeConstraintVertical  .NONE)
            {
                TickConstraintSizeBoth();
                return;
            }

            if (SizeConstraintHorizontal != SizeConstraintHorizontal.NONE) TickConstraintSizeHorizontal();
            if (SizeConstraintVertical   != SizeConstraintVertical  .NONE) TickConstraintSizeVertical  ();
        }

        private void TickConstraintSizeBoth()
        {
            if (   SizeHorizontal == Gooey.Size.SHRINK
                || SizeVertical   == Gooey.Size.SHRINK)
                return;

            if (!GetReferenceSizeHorizontal(out Goo referenceHorizontal))
                return;

            if (!GetReferenceSizeVertical(out Goo referenceVertical))
                return;

            if (referenceHorizontal != referenceVertical)
            {
                TickConstraintSizeHorizontal();
                TickConstraintSizeVertical  ();
                return;
            }

            Goo reference = referenceHorizontal;

            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(A, reference.Forward);
            Vector3 b = Vector3.ProjectOnPlane(B, reference.Forward);
            Vector3 c = Vector3.ProjectOnPlane(C, reference.Forward);
            Vector3 d = Vector3.ProjectOnPlane(D, reference.Forward);

            // localize projected corners
            Vector3 aL = a - reference.Pivot;
            Vector3 bL = b - reference.Pivot;
            Vector3 cL = c - reference.Pivot;
            Vector3 dL = d - reference.Pivot;

            // find bounds
            Bounds bounds = GetBoundsRemote(reference);

            float referenceRight  = (reference.Width  / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, reference.PivotHorizontal));
            float referenceLeft   = (reference.Width  / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, reference.PivotHorizontal));
            float referenceTop    = (reference.Height / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, reference.PivotVertical  ));
            float referenceBottom = (reference.Height / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, reference.PivotVertical  ));

            float outwithRight  = Mathf.Max(0f,           bounds.HorizontalMax  - referenceRight );
            float outwithLeft   = Mathf.Max(0f, Mathf.Abs(bounds.HorizontalMin) - referenceLeft  );
            float outwithTop    = Mathf.Max(0f,           bounds.VerticalMax    - referenceTop   );
            float outwithBottom = Mathf.Max(0f, Mathf.Abs(bounds.VerticalMin  ) - referenceBottom);

            Vector3 pivotToRight  = (reference.Pivot + (reference.Rightward * bounds.HorizontalMax)) - Pivot;
            Vector3 pivotToLeft   = (reference.Pivot + (reference.Rightward * bounds.HorizontalMin)) - Pivot;
            Vector3 pivotToTop    = (reference.Pivot + (reference.Upward    * bounds.VerticalMax  )) - Pivot;
            Vector3 pivotToBottom = (reference.Pivot + (reference.Upward    * bounds.VerticalMin  )) - Pivot;
            pivotToRight  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToRight , reference.Forward), reference.Upward   );
            pivotToLeft   = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToLeft  , reference.Forward), reference.Upward   );
            pivotToTop    = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToTop   , reference.Forward), reference.Rightward);
            pivotToBottom = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToBottom, reference.Forward), reference.Rightward);

            float scaleRight  = Mathf.Max(0f, 1f - (outwithRight  / pivotToRight .magnitude));
            float scaleLeft   = Mathf.Max(0f, 1f - (outwithLeft   / pivotToLeft  .magnitude));
            float scaleTop    = Mathf.Max(0f, 1f - (outwithTop    / pivotToTop   .magnitude));
            float scaleBottom = Mathf.Max(0f, 1f - (outwithBottom / pivotToBottom.magnitude));

            float scaleHorizontal = Mathf.Min(scaleLeft, scaleRight);
            float scaleVertical   = Mathf.Min(scaleTop , scaleBottom);

            switch (SizeConstraintHorizontal)
            {
                case SizeConstraintHorizontal.LEFT : scaleHorizontal = scaleLeft; break;
                case SizeConstraintHorizontal.RIGHT: scaleHorizontal = scaleRight; break;
            }

            switch (SizeConstraintVertical)
            {
                case SizeConstraintVertical.TOP   : scaleVertical = scaleTop;    break;
                case SizeConstraintVertical.BOTTOM: scaleVertical = scaleBottom; break;
            }

            float scale = Mathf.Min(scaleHorizontal, scaleVertical);

            // scale localized points
            aL = aL * scale;
            bL = bL * scale;
            cL = cL * scale;
            dL = dL * scale;

            // apply scaling
            Vector3 left  = Vector3.Lerp(dL, aL, 0.5f);
            Vector3 right = Vector3.Lerp(bL, cL, 0.5f);
            float magnitudeHorizontal = (right - left).magnitude;

            float s = Scale.x != 0 ? Scale.x : 1f;
            SetWidthValue (Mathf.Max(0f, (magnitudeHorizontal / s)));

            Vector3 top    = Vector3.Lerp(aL, bL, 0.5f);
            Vector3 bottom = Vector3.Lerp(cL, dL, 0.5f);
            float magnitudeVertical = (top - bottom).magnitude;

            s = Scale.y != 0 ? Scale.y : 1f;
            SetHeightValue(Mathf.Max(0f, (magnitudeVertical / s)));
        }

        private void TickConstraintSizeHorizontal()
        {
            if (SizeHorizontal == Gooey.Size.SHRINK)
                return;

            if (!GetReferenceSizeHorizontal(out Goo reference))
                return;

            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(A, reference.Forward);
            Vector3 b = Vector3.ProjectOnPlane(B, reference.Forward);
            Vector3 c = Vector3.ProjectOnPlane(C, reference.Forward);
            Vector3 d = Vector3.ProjectOnPlane(D, reference.Forward);

            // localize projected corners
            Vector3 aL = a - reference.Pivot;
            Vector3 bL = b - reference.Pivot;
            Vector3 cL = c - reference.Pivot;
            Vector3 dL = d - reference.Pivot;

            // find bounds
            Bounds bounds = GetBoundsRemote(reference);

            float referenceRight = (reference.Width / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, reference.PivotHorizontal));
            float referenceLeft  = (reference.Width / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, reference.PivotHorizontal));

            float outwithRight = Mathf.Max(0f,           bounds.HorizontalMax  - referenceRight);
            float outwithLeft  = Mathf.Max(0f, Mathf.Abs(bounds.HorizontalMin) - referenceLeft );

            Vector3 pivotToRight = (reference.Pivot + (reference.Rightward * bounds.HorizontalMax)) - Pivot;
            Vector3 pivotToLeft  = (reference.Pivot + (reference.Rightward * bounds.HorizontalMin)) - Pivot;
            pivotToRight = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToRight, reference.Forward), reference.Upward);
            pivotToLeft  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToLeft , reference.Forward), reference.Upward);

            float sR = pivotToRight.magnitude != 0f ? pivotToRight.magnitude : 1f;
            float sL = pivotToLeft .magnitude != 0f ? pivotToLeft .magnitude : 1f;

            float scaleRight = Mathf.Max(0f, 1f - (outwithRight / sR));
            float scaleLeft  = Mathf.Max(0f, 1f - (outwithLeft  / sL));
            float scale      = Mathf.Min(scaleRight, scaleLeft);

            switch (SizeConstraintHorizontal)
            {
                case SizeConstraintHorizontal.LEFT : scale = scaleLeft; break;
                case SizeConstraintHorizontal.RIGHT: scale = scaleRight; break;
            }

            // scale localized points
            aL = aL * scale;
            bL = bL * scale;
            cL = cL * scale;
            dL = dL * scale;

            // apply scaling
            Vector3 left  = Vector3.Lerp(dL, aL, 0.5f);
            Vector3 right = Vector3.Lerp(bL, cL, 0.5f);
            float magnitudeHorizontal = (right - left).magnitude;

            float s = Scale.x != 0 ? Scale.x : 1f;
            SetWidthValue (Mathf.Max(0f, (magnitudeHorizontal / s)));

            Vector3 top    = Vector3.Lerp(aL, bL, 0.5f);
            Vector3 bottom = Vector3.Lerp(cL, dL, 0.5f);
            float magnitudeVertical = (top - bottom).magnitude;

            s = Scale.y != 0 ? Scale.y : 1f;
            SetHeightValue(Mathf.Max(0f, (magnitudeVertical / s)));
        }

        private void TickConstraintSizeVertical()
        {
            if (SizeVertical == Gooey.Size.SHRINK)
                return;

            if (!GetReferenceSizeVertical(out Goo reference))
                return;

            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(A, reference.Forward);
            Vector3 b = Vector3.ProjectOnPlane(B, reference.Forward);
            Vector3 c = Vector3.ProjectOnPlane(C, reference.Forward);
            Vector3 d = Vector3.ProjectOnPlane(D, reference.Forward);

            // localize projected corners
            Vector3 aL = a - reference.Pivot;
            Vector3 bL = b - reference.Pivot;
            Vector3 cL = c - reference.Pivot;
            Vector3 dL = d - reference.Pivot;

            // find bounds
            Bounds bounds = GetBoundsRemote(reference);

            float referenceTop    = (reference.Height / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, reference.PivotVertical));
            float referenceBottom = (reference.Height / 2f) * Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, reference.PivotVertical));

            float outwithTop    = Mathf.Max(0f,           bounds.VerticalMax  - referenceTop);
            float outwithBottom = Mathf.Max(0f, Mathf.Abs(bounds.VerticalMin) - referenceBottom);

            Vector3 pivotToTop    = (reference.Pivot + (reference.Upward * bounds.VerticalMax)) - Pivot;
            Vector3 pivotToBottom = (reference.Pivot + (reference.Upward * bounds.VerticalMin)) - Pivot;
            pivotToTop    = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToTop   , reference.Forward), reference.Rightward);
            pivotToBottom = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(pivotToBottom, reference.Forward), reference.Rightward);

            float sT = pivotToTop   .magnitude != 0f ? pivotToTop  .magnitude : 1f;
            float sB = pivotToBottom.magnitude != 0f ? pivotToBottom.magnitude : 1f;

            float scaleTop    = Mathf.Max(0f, 1f - (outwithTop    / sT));
            float scaleBottom = Mathf.Max(0f, 1f - (outwithBottom / sB));
            float scale = Mathf.Min(scaleTop, scaleBottom);

            switch (SizeConstraintVertical)
            {
                case SizeConstraintVertical.TOP   : scale = scaleTop;    break;
                case SizeConstraintVertical.BOTTOM: scale = scaleBottom; break;
            }

            // scale localized points
            aL = aL * scale;
            bL = bL * scale;
            cL = cL * scale;
            dL = dL * scale;

            // apply scaling
            Vector3 left  = Vector3.Lerp(dL, aL, 0.5f);
            Vector3 right = Vector3.Lerp(bL, cL, 0.5f);
            float magnitudeHorizontal = (right - left).magnitude;

            float s = Scale.x != 0 ? Scale.x : 1f;
            SetWidthValue (Mathf.Max(0f, (magnitudeHorizontal / s)));

            Vector3 top    = Vector3.Lerp(aL, bL, 0.5f);
            Vector3 bottom = Vector3.Lerp(cL, dL, 0.5f);
            float magnitudeVertical = (top - bottom).magnitude;

            s = Scale.y != 0 ? Scale.y : 1f;
            SetHeightValue(Mathf.Max(0f, (magnitudeVertical / s)));
        }

        private void TickConstraintPosition()
        {
            if (PositionConstraintHorizontal != PositionConstraintHorizontal.NONE) TickConstraintPositionHorizontal();
            if (PositionConstraintVertical   != PositionConstraintVertical  .NONE) TickConstraintPositionVertical  ();
        }

        private void TickConstraintPositionHorizontal()
        {
            if (SizeHorizontal == Gooey.Size.SHRINK)
                return;

            if (!GetReferencePositionHorizontal(out Goo reference))
                return;

            Vector3 GetConstraintLeft()
            { 
                Bounds bounds = GetBoundsRemote(reference);

                float size = reference.Width * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(-1f, 1f, reference.PivotHorizontal));

                Vector3 leftmost   = reference.Pivot + (reference.Rightward * bounds.HorizontalMin);
                Vector3 left       = reference.Pivot + (reference.Leftward  * size);
                Vector3 difference = leftmost - left;

                if (difference.normalized == reference.Rightward)
                    return Vector3.zero;

                return -difference;
            }

            Vector3 GetConstraintRight()
            {
                Bounds bounds = GetBoundsRemote(reference);

                float size = reference.Width * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(1f, -1f, reference.PivotHorizontal));

                Vector3 rightmost  = reference.Pivot + (reference.Rightward * bounds.HorizontalMax);
                Vector3 right      = reference.Pivot + (reference.Rightward * size);
                Vector3 difference = rightmost - right;

                if (difference.normalized == reference.Leftward)
                    return Vector3.zero;

                return -difference;
            }

            void ConstrainPositionLeft()
            {
                RectTransform.position += GetConstraintLeft();
            }

            void ConstrainPositionRight()
            {
                RectTransform.position += GetConstraintRight();
            }

            void ConstrainPositionBoth()
            {
                Vector3 constraintLeft  = GetConstraintLeft();
                Vector3 constraintRight = GetConstraintRight();

                if (   constraintLeft  == Vector3.zero 
                    && constraintRight == Vector3.zero)
                    return;

                if (constraintLeft == Vector3.zero)
                {
                    RectTransform.position += constraintRight;
                    RectTransform.position += (GetConstraintLeft() / 2f);
                    return;
                }

                RectTransform.position += constraintLeft;
                RectTransform.position += (GetConstraintRight() / 2f);
                return;
            }

            switch (PositionConstraintHorizontal)
            {
                case PositionConstraintHorizontal.LEFT : ConstrainPositionLeft (); break;
                case PositionConstraintHorizontal.RIGHT: ConstrainPositionRight(); break;
                case PositionConstraintHorizontal.BOTH : ConstrainPositionBoth (); break;
            }
        }

        private void TickConstraintPositionVertical()
        {
            if (SizeVertical == Gooey.Size.SHRINK)
                return;

            if (!GetReferencePositionVertical(out Goo reference))
                return;

            Vector3 GetConstraintBottom()
            {
                Bounds bounds = GetBoundsRemote(reference);

                float size = reference.Height * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(-1f, 1f, reference.PivotVertical));

                Vector3 bottommost = reference.Pivot + (reference.Upward   * bounds.VerticalMin);
                Vector3 bottom     = reference.Pivot + (reference.Downward * size);
                Vector3 difference = bottommost - bottom;

                if (difference.normalized == reference.Upward)
                    return Vector3.zero;

                return -difference;
            }

            Vector3 GetConstraintTop()
            {
                Bounds bounds = GetBoundsRemote(reference);

                float size = reference.Height * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(1f, -1f, reference.PivotVertical));

                Vector3 topmost    = reference.Pivot + (reference.Upward * bounds.VerticalMax);
                Vector3 top        = reference.Pivot + (reference.Upward * size);
                Vector3 difference = topmost - top;

                if (difference.normalized == reference.Downward)
                    return Vector3.zero;

                return -difference;
            }

            void ConstrainPositionBottom()
            {
                RectTransform.position += GetConstraintBottom();
            }

            void ConstrainPositionTop()
            {
                RectTransform.position += GetConstraintTop();
            }

            void ConstrainPositionBoth()
            {
                Vector3 constraintBottom = GetConstraintBottom();
                Vector3 constraintTop = GetConstraintTop();

                if (constraintBottom == Vector3.zero
                    && constraintTop == Vector3.zero)
                    return;

                if (constraintBottom == Vector3.zero)
                {
                    RectTransform.position += constraintTop;
                    RectTransform.position += (GetConstraintBottom() / 2f);
                    return;
                }

                RectTransform.position += constraintBottom;
                RectTransform.position += (GetConstraintTop() / 2f);
                return;
            }

            switch (PositionConstraintVertical)
            {
                case PositionConstraintVertical.BOTTOM: ConstrainPositionBottom(); break;
                case PositionConstraintVertical.TOP   : ConstrainPositionTop   (); break;
                case PositionConstraintVertical.BOTH  : ConstrainPositionBoth  (); break;
            }
        }
        #endregion

        #region Layout
        private void TickLayout()
        {
            TickLayoutHorizontal();
            TickLayoutVertical  ();
        }

        private void TickLayoutHorizontal()
        {
            LayoutHorizontalValue.Float = Mathf.Max(0, LayoutHorizontalValue.Float);
            switch (LayoutHorizontal)
            {
                case Layout.NONE  : break;
                case Layout.SHRINK: TickLayoutHorizontalShrink(); break;
                case Layout.EXPAND: TickLayoutHorizontalExpand(); break;
            }
        }

        private void TickLayoutHorizontalShrink()
        {
            if (Children.Count <= 0)
                return;
            
            int countPadding = LayoutHorizontalPadEdges 
                ? Children.Count + 1 
                : Children.Count - 1;
            
            float widthPadding;
            switch (LayoutHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (LayoutHorizontalValue.Float / 100f) * Width; break;
                case ValueType.VALUE     : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
                default                  : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
            }
            widthPadding = Mathf.Min(widthPadding, Width / countPadding);
            
            float offset = LayoutHorizontalPadEdges
                ? widthPadding
                : 0f;
            
            float widthChild = Mathf.Max(0, (Width - (widthPadding * countPadding)) / Children.Count);
            
            for (int i = 0; i < Children.Count; i++)
            {
                Goo child = Children[i];

                float r = Width != 0 ? Width : 1f;

                float s = widthChild;
                s = (s / r) * 100f;

                child.SizeHorizontal = Gooey.Size.EXPAND;
                child.SizeHorizontalValue = new Value(ValueType.PERCENTAGE, s);

                float x = offset + (widthChild / 2f);
                x += child.PivotHorizontal * (child.Width / 2f);
                x = ((-(Width / 2f) + x) / r) * 100f;
            
                child.PositionHorizontalAlignment = AlignmentHorizontal.CENTRE;
                child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);
            
                offset += widthChild + widthPadding;
            }
        }

        private void TickLayoutHorizontalExpand()
        {
            switch (LayoutHorizontalMode)
            {
                case LayoutMode.BOUNDS: TickLayoutHorizontalExpandBounds(); break;
                case LayoutMode.PIVOT : TickLayoutHorizontalExpandPivot (); break;
            }
        }

        private void TickLayoutHorizontalExpandPivot()
        {
            float widthPadding;
            switch (LayoutHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (LayoutHorizontalValue.Float / 100f) * Width; break;
                case ValueType.VALUE     : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
                default                  : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
            }

            void TickLayoutHorizontalExpandCentre()
            {
                float offset = 0f;
                float[] positions = new float[Children.Count];

                // find relative positions
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    positions[i] = offset;
                    offset += widthPadding;
                }

                float width = positions[^1];
                    
                // using total width, set position with relative position + total width offset
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float r = Width != 0 ? Width : 1f;
                    float x = positions[i] - (width / 2f);
                    x = (x/ r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.CENTRE;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);
                }
            }

            void TickLayoutHorizontalExpandLeft()
            {
                float offset = LayoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float r = Width != 0 ? Width : 1f;
                    float x = offset;
                    x = (x/ r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.LEFT;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);

                    offset += widthPadding;
                }
            }

            void TickLayoutHorizontalExpandRight()
            {
                float offset = LayoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float r = Width != 0 ? Width : 1f;
                    float x = offset;
                    x = (x/ r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.RIGHT;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);

                    offset += widthPadding;
                }
            }


            switch (LayoutHorizontalAlignment)
            {
                case AlignmentHorizontal.CENTRE: TickLayoutHorizontalExpandCentre(); break;
                case AlignmentHorizontal.LEFT  : TickLayoutHorizontalExpandLeft  (); break;
                case AlignmentHorizontal.RIGHT : TickLayoutHorizontalExpandRight (); break;
            }
        }

        private void TickLayoutHorizontalExpandBounds()
        {
            float widthPadding;
            switch (LayoutHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (LayoutHorizontalValue.Float / 100f) * Width; break;
                case ValueType.VALUE     : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
                default                  : widthPadding =  LayoutHorizontalValue.Float * Scale.x;       break;
            }

            void TickLayoutHorizontalExpandCentre()
            {
                float offset = 0f;

                float r = Width != 0 ? Width : 1f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Rightward ? 1f : -1f;

                    float width = Mathf.Abs(bounds.HorizontalMax - bounds.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);
                    float x = (centre / r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.CENTRE;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);

                    offset += width + widthPadding;
                }

                offset -= widthPadding;
                for (int i = 0; i < Children.Count; i++)
                {
                    Children[i].PositionHorizontalValue.Float -= ((offset / 2f) / r) * 100f;
                }
            }

            void TickLayoutHorizontalExpandLeft()
            {
                float offset = LayoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Rightward ? 1f : -1f;

                    float width = Mathf.Abs(bounds.HorizontalMax - bounds.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);
                    float r = Width != 0 ? Width : 1f;
                    float x = (centre / r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.LEFT;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);

                    offset += width + widthPadding;
                }
            }

            void TickLayoutHorizontalExpandRight()
            {
                float offset = LayoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);

                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Leftward ? 1f : -1f;

                    float width = Mathf.Abs(bounds.HorizontalMax - bounds.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);
                    float r = Width != 0 ? Width : 1f;
                    float x = (centre / r) * 100f;

                    child.PositionHorizontalAlignment = AlignmentHorizontal.RIGHT;
                    child.PositionHorizontalValue     = new Value(ValueType.PERCENTAGE, x);

                    offset += width + widthPadding;
                }
            }


            switch (LayoutHorizontalAlignment)
            {
                case AlignmentHorizontal.CENTRE: TickLayoutHorizontalExpandCentre(); break;
                case AlignmentHorizontal.LEFT  : TickLayoutHorizontalExpandLeft  (); break;
                case AlignmentHorizontal.RIGHT : TickLayoutHorizontalExpandRight (); break;
            }
        }

        private void TickLayoutVertical()
        {
            LayoutVerticalValue.Float = Mathf.Max(0, LayoutVerticalValue.Float);
            switch (LayoutVertical)
            {
                case Layout.NONE  : break;
                case Layout.SHRINK: TickLayoutVerticalShrink(); break;
                case Layout.EXPAND: TickLayoutVerticalExpand(); break;
            }
        }

        private void TickLayoutVerticalShrink()
        {
            if (Children.Count <= 0)
                return;
            
            int countPadding = LayoutVerticalPadEdges 
                ? Children.Count + 1 
                : Children.Count - 1;
            
            float heightPadding;
            switch (LayoutVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (LayoutVerticalValue.Float / 100f) * Height; break;
                case ValueType.VALUE     : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
                default                  : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
            }
            heightPadding = Mathf.Min(heightPadding, Height / countPadding);
            
            float offset = LayoutVerticalPadEdges
                ? heightPadding
                : 0f;
            
            float heightChild = Mathf.Max(0, (Height - (heightPadding * countPadding)) / Children.Count);
            
            for (int i = 0; i < Children.Count; i++)
            {
                Goo child = Children[i];
            
                float r = Height != 0 ? Height : 1f;

                float s = heightChild;
                s = (s / r) * 100f;

                child.SizeVertical = Gooey.Size.EXPAND;
                child.SizeVerticalValue = new Value(ValueType.PERCENTAGE, s);

                float y = offset + (heightChild / 2f);
                y += child.PivotVertical * (child.Height / 2f);
                y = ((-(Height / 2f) + y) / r) * 100f;
            
                child.PositionVerticalAlignment = AlignmentVertical.CENTRE;
                child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);
            
                offset += heightChild + heightPadding;
            }
        }

        private void TickLayoutVerticalExpand()
        {
            switch (LayoutVerticalMode)
            {
                case LayoutMode.BOUNDS: TickLayoutVerticalExpandBounds(); break;
                case LayoutMode.PIVOT : TickLayoutVerticalExpandPivot (); break;
            }
        }

        private void TickLayoutVerticalExpandPivot()
        {
            float heightPadding;
            switch (LayoutVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (LayoutVerticalValue.Float / 100f) * Height; break;
                case ValueType.VALUE     : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
                default                  : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
            }
            
            void TickLayoutVerticalExpandCentre()
            {
                float offset = 0f;
                float[] positions = new float[Children.Count];
            
                // find relative positions
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
            
                    positions[i] = offset;
                    offset += heightPadding;
                }
            
                float height = positions[^1];
            
                // using total height, set position with relative position + total height offset
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float r = Height != 0 ? Height : 1f;
                    float y = positions[i] - (height / 2f);
                    y = (y / r) * 100f;

                    child.PositionVerticalAlignment = AlignmentVertical.CENTRE;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);
                }
            }
            
            void TickLayoutVerticalExpandBottom()
            {
                float offset = LayoutVerticalPadEdges
                ? heightPadding
                : 0f;
            
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
            
                    float r = Height != 0 ? Height : 1f;
                    float y = offset;
                    y = (y / r) * 100f;
            
                    child.PositionVerticalAlignment = AlignmentVertical.BOTTOM;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);
            
                    offset += heightPadding;
                }
            }
            
            void TickLayoutVerticalExpandTop()
            {
                float offset = LayoutVerticalPadEdges
                ? heightPadding
                : 0f;
            
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
            
                    float r = Height != 0 ? Height : 1f;
                    float y = offset;
                    y = (y / r) * 100f;

                    child.PositionVerticalAlignment = AlignmentVertical.TOP;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);
            
                    offset += heightPadding;
                }
            }
            
            switch (LayoutVerticalAlignment)
            {
                case AlignmentVertical.CENTRE: TickLayoutVerticalExpandCentre(); break;
                case AlignmentVertical.TOP   : TickLayoutVerticalExpandTop   (); break;
                case AlignmentVertical.BOTTOM: TickLayoutVerticalExpandBottom(); break;
            }
        }
        
        private void TickLayoutVerticalExpandBounds()
        {
            float heightPadding;
            switch (LayoutVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (LayoutVerticalValue.Float / 100f) * Height; break;
                case ValueType.VALUE     : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
                default                  : heightPadding =  LayoutVerticalValue.Float * Scale.y;        break;
            }

            void TickLayoutVerticalExpandCentre()
            {
                float offset = 0f;

                float r = Height != 0 ? Height : 1f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Upward ? 1f : -1f;

                    float height = Mathf.Abs(bounds.VerticalMax - bounds.VerticalMin);
                    float centre = offset + (height / 2f) + (sign * difference.magnitude);
                    float y = (centre / r) * 100f;

                    child.PositionVerticalAlignment = AlignmentVertical.CENTRE;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);

                    offset += height + heightPadding;
                }

                offset -= heightPadding;
                for (int i = 0; i < Children.Count; i++)
                {
                    Children[i].PositionVerticalValue.Float -= ((offset / 2f) / r) * 100f;
                }
            }

            void TickLayoutVerticalExpandBottom()
            {
                float offset = LayoutVerticalPadEdges
                ? heightPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Upward ? 1f : -1f;

                    float height = Mathf.Abs(bounds.VerticalMax - bounds.VerticalMin);
                    float centre = offset + (height / 2f) + (sign * difference.magnitude);
                    float r = Height != 0 ? Height : 1f;
                    float y = (centre / r) * 100f;

                    child.PositionVerticalAlignment = AlignmentVertical.BOTTOM;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);

                    offset += height + heightPadding;
                }
            }

            void TickLayoutVerticalExpandTop()
            {
                float offset = LayoutVerticalPadEdges
                ? heightPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    Bounds bounds = child.GetBoundsRemote(this);

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);

                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Downward ? 1f : -1f;

                    float height = Mathf.Abs(bounds.VerticalMax - bounds.VerticalMin);
                    float centre = offset + (height / 2f) + (sign * difference.magnitude);
                    float r = Height != 0 ? Height : 1f;
                    float y = (centre / r) * 100f;

                    child.PositionVerticalAlignment = AlignmentVertical.TOP;
                    child.PositionVerticalValue     = new Value(ValueType.PERCENTAGE, y);

                    offset += height + heightPadding;
                }
            }


            switch (LayoutVerticalAlignment)
            {
                case AlignmentVertical.CENTRE: TickLayoutVerticalExpandCentre(); break;
                case AlignmentVertical.BOTTOM: TickLayoutVerticalExpandBottom(); break;
                case AlignmentVertical.TOP   : TickLayoutVerticalExpandTop   (); break;
            }
        }
        #endregion

        #region Bounds
        // project local goo onto remote goo to find bounds
        public Bounds GetBoundsRemote(Goo remote)
        {
            Bounds bounds;

            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(A, remote.Forward);
            Vector3 b = Vector3.ProjectOnPlane(B, remote.Forward);
            Vector3 c = Vector3.ProjectOnPlane(C, remote.Forward);
            Vector3 d = Vector3.ProjectOnPlane(D, remote.Forward);

            // localize projected corners
            Vector3 aL = Vector3.ProjectOnPlane(a - remote.Pivot, remote.Forward);
            Vector3 bL = Vector3.ProjectOnPlane(b - remote.Pivot, remote.Forward);
            Vector3 cL = Vector3.ProjectOnPlane(c - remote.Pivot, remote.Forward);
            Vector3 dL = Vector3.ProjectOnPlane(d - remote.Pivot, remote.Forward);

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

            bounds.HorizontalMin = -GetBound(remote.Upward   , remote.Leftward );
            bounds.HorizontalMax =  GetBound(remote.Upward   , remote.Rightward);
            bounds.VerticalMin   = -GetBound(remote.Rightward, remote.Downward );
            bounds.VerticalMax   =  GetBound(remote.Rightward, remote.Upward   );

            //Vector3 tl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMax);
            //Vector3 tr =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMax);
            //Vector3 br =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMin);
            //Vector3 bl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMin);
            //Debug.DrawLine(tl, tr, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(tr, br, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(br, bl, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(bl, tl, Color.yellow, Time.deltaTime);

            return bounds;
        }

        // project remote goo onto local goo to find bounds
        public Bounds GetBoundsLocal(Goo remote)
        {
            Bounds bounds;

            // get projected corners
            Vector3 a = Vector3.ProjectOnPlane(remote.A, Forward);
            Vector3 b = Vector3.ProjectOnPlane(remote.B, Forward);
            Vector3 c = Vector3.ProjectOnPlane(remote.C, Forward);
            Vector3 d = Vector3.ProjectOnPlane(remote.D, Forward);

            // localize projected corners
            Vector3 aL = Vector3.ProjectOnPlane(a - Pivot, Forward);
            Vector3 bL = Vector3.ProjectOnPlane(b - Pivot, Forward);
            Vector3 cL = Vector3.ProjectOnPlane(c - Pivot, Forward);
            Vector3 dL = Vector3.ProjectOnPlane(d - Pivot, Forward);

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

            bounds.HorizontalMin = -GetBound(Upward   , Leftward );
            bounds.HorizontalMax =  GetBound(Upward   , Rightward);
            bounds.VerticalMin   = -GetBound(Rightward, Downward );
            bounds.VerticalMax   =  GetBound(Rightward, Upward   );

            //Vector3 tl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMax);
            //Vector3 tr =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMax);
            //Vector3 br =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMin);
            //Vector3 bl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMin);
            //Debug.DrawLine(tl, tr, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(tr, br, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(br, bl, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(bl, tl, Color.yellow, Time.deltaTime);

            return bounds;
        }

        private Bounds GetBoundsTextMeshPro(TMP_Text tmp)
        {
            Bounds bounds;

            //TextMeshPro.ForceMeshUpdate();
            UnityEngine.Bounds boundsTextMeshPro = tmp.textBounds;

            if (tmp.text == string.Empty)
                return new Bounds()
                {
                    HorizontalMin = 0f,
                    HorizontalMax = 0f,
                    VerticalMin   = 0f,
                    VerticalMax   = 0f
                };

            Vector3 centre  = boundsTextMeshPro.center  * Scale;
            Vector3 extents = boundsTextMeshPro.extents * Scale;

            Vector3 A = Pivot + (Rotation * centre) - (Rightward * extents.x) + (Upward * extents.y);
            Vector3 B = Pivot + (Rotation * centre) + (Rightward * extents.x) + (Upward * extents.y);
            Vector3 C = Pivot + (Rotation * centre) + (Rightward * extents.x) - (Upward * extents.y);
            Vector3 D = Pivot + (Rotation * centre) - (Rightward * extents.x) - (Upward * extents.y);

            //Debug.DrawLine(A, B, Color.magenta, Time.deltaTime);
            //Debug.DrawLine(B, C, Color.magenta, Time.deltaTime);
            //Debug.DrawLine(C, D, Color.magenta, Time.deltaTime);
            //Debug.DrawLine(D, A, Color.magenta, Time.deltaTime);

            // localize projected corners
            Vector3 aL = Vector3.ProjectOnPlane(A - Pivot, Forward);
            Vector3 bL = Vector3.ProjectOnPlane(B - Pivot, Forward);
            Vector3 cL = Vector3.ProjectOnPlane(C - Pivot, Forward);
            Vector3 dL = Vector3.ProjectOnPlane(D - Pivot, Forward);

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
            
            bounds.HorizontalMin = -GetBound(Upward   , Leftward );
            bounds.HorizontalMax =  GetBound(Upward   , Rightward);
            bounds.VerticalMin   = -GetBound(Rightward, Downward );
            bounds.VerticalMax   =  GetBound(Rightward, Upward   );

            //Vector3 tl =  Pivot + (Rightward * bounds.HorizontalMin) + (Upward * bounds.VerticalMax);
            //Vector3 tr =  Pivot + (Rightward * bounds.HorizontalMax) + (Upward * bounds.VerticalMax);
            //Vector3 br =  Pivot + (Rightward * bounds.HorizontalMax) + (Upward * bounds.VerticalMin);
            //Vector3 bl =  Pivot + (Rightward * bounds.HorizontalMin) + (Upward * bounds.VerticalMin);
            //Debug.DrawLine(tl, tr, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(tr, br, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(br, bl, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(bl, tl, Color.yellow, Time.deltaTime);

            return bounds;
        }
        #endregion

        #region BoxColliders
        private void TickBoxColliders()
        {
            TickBoxCollider();
            TickBoxCollider2D();
        }

        private void TickBoxCollider()
        {
            if (BoxCollider == null)
                return;

            BoxCollider.center = Centre - Pivot;
            BoxCollider.size = new Vector3(RectTransform.rect.size.x, RectTransform.rect.size.y, BoxCollider.size.z);
        }

        private void TickBoxCollider2D()
        {
            if (BoxCollider2D == null)
                return;

            BoxCollider2D.offset = Centre - Pivot;
            BoxCollider2D.size = RectTransform.rect.size;
        }
        #endregion
    }
}