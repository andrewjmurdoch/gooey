using System;
using System.Collections.Generic;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
using UnityEngine;
using UnityEngine.Serialization;

namespace Gooey
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Goo")]
    public class Goo : MonoBehaviour
    {
        #region Variables & Properties
        public RectTransform RectTransform => _rectTransform;
        [SerializeField, HideInInspector] private RectTransform _rectTransform = null;

        [SerializeField, HideInInspector] public BoxCollider   BoxCollider   = null;
        [SerializeField, HideInInspector] public BoxCollider2D BoxCollider2D = null;

        [SerializeField, HideInInspector] public TextMeshProUGUI TextMeshProUGUI = null;
        [SerializeField, HideInInspector] public TextMeshPro     TextMeshPro     = null;

        public Goo Parent => _parent;
        [SerializeField, HideInInspector] private Goo _parent = null;

        public Goo Root => _root;
        [SerializeField, HideInInspector] private Goo _root = null;

        [SerializeField, HideInInspector] public List<Goo> Children = new List<Goo>();

        [HideInInspector] public static bool FoldoutPivot         = false;
        [HideInInspector] public static bool FoldoutPosition      = false;
        [HideInInspector] public static bool FoldoutSize          = false;
        [HideInInspector] public static bool FoldoutSizeMatching  = false;
        [HideInInspector] public static bool FoldoutConstraints   = false;
        [HideInInspector] public static bool FoldoutLayout        = false;

        public bool Dirty
        {
            get
            {
                return DirtyPositionHorizontal
                    || DirtyPositionVertical
                    || DirtySizeHorizontal
                    || DirtySizeVertical
                    || DirtyLayoutHorizontal
                    || DirtyLayoutVertical;
            }

            set
            {
                DirtyPositionHorizontal = value;
                DirtyPositionVertical   = value;
                DirtySizeHorizontal     = value;
                DirtySizeVertical       = value;
                DirtyLayoutHorizontal   = value;
                DirtyLayoutVertical     = value;
            }
        }

        [HideInInspector] public bool DirtyPositionHorizontal { get => _dirtyPositionHorizontal; set { if (!value) { _dirtyPositionHorizontal = false; return; }; if (_dirtyPositionHorizontal) { return; } SendDirtPositionHorizontal(); } }
        [HideInInspector] public bool DirtyPositionVertical   { get => _dirtyPositionVertical  ; set { if (!value) { _dirtyPositionVertical   = false; return; }; if (_dirtyPositionVertical  ) { return; } SendDirtPositionVertical  (); } }
        [HideInInspector] public bool DirtySizeHorizontal     { get => _dirtySizeHorizontal    ; set { if (!value) { _dirtySizeHorizontal     = false; return; }; if (_dirtySizeHorizontal    ) { return; } SendDirtSizeHorizontal    (); } }
        [HideInInspector] public bool DirtySizeVertical       { get => _dirtySizeVertical      ; set { if (!value) { _dirtySizeVertical       = false; return; }; if (_dirtySizeVertical      ) { return; } SendDirtSizeVertical      (); } }
        [HideInInspector] public bool DirtyLayoutHorizontal   { get => _dirtyLayoutHorizontal  ; set { if (!value) { _dirtyLayoutHorizontal   = false; return; }; if (_dirtyLayoutHorizontal  ) { return; } SendDirtLayoutHorizontal  (); } }
        [HideInInspector] public bool DirtyLayoutVertical     { get => _dirtyLayoutVertical    ; set { if (!value) { _dirtyLayoutVertical     = false; return; }; if (_dirtyLayoutVertical    ) { return; } SendDirtLayoutVertical    (); } }

        private bool _dirtyPositionHorizontal = true;
        private bool _dirtyPositionVertical   = true;
        private bool _dirtySizeHorizontal     = true;
        private bool _dirtySizeVertical       = true;
        private bool _dirtyLayoutHorizontal   = true;
        private bool _dirtyLayoutVertical     = true;

        private Vector3    _localPosition = Vector3.zero;
        private Vector3    _localScale    = Vector3.one;
        private Quaternion _rotation      = Quaternion.identity;
        private Vector3    _sizeDelta     = Vector2.zero;

        [SerializeField, HideInInspector]
        private Vector2 _sizeLiteral = Vector2.zero;

        public float PivotHorizontal 
        {
            get { return _pivotHorizontal; } 
            set 
            { 
                DirtyPositionHorizontal = true;
                _pivotHorizontal        = value;
                
                ValidateChildReferencesHorizontal();
            }
        }

        public float PivotVertical
        {
            get { return _pivotVertical; } 
            set 
            { 
                DirtyPositionVertical = true;
                _pivotVertical        = value;

                ValidateChildReferencesVertical();
            }
        }

        private const float SPACER = 20f;
        [Space(SPACER)]
        [SerializeField, Range(-1f, 1f)] private float _pivotHorizontal = 0f;
        [SerializeField, Range(-1f, 1f)] private float _pivotVertical   = 0f;
        
        public Goo ReferencePositionHorizontalOverride { get { return _referencePositionHorizontalOverride; } set { DirtyPositionHorizontal |= _referencePositionHorizontalOverride != value; _referencePositionHorizontalOverride = value; } }
        public Goo ReferencePositionVerticalOverride   { get { return _referencePositionVerticalOverride;   } set { DirtyPositionVertical   |= _referencePositionVerticalOverride   != value; _referencePositionVerticalOverride   = value; } }

        [Space(SPACER)]
        [SerializeField] private Goo _referencePositionHorizontal         = null;
        [SerializeField] private Goo _referencePositionHorizontalOverride = null;
                                     
        [Space(SPACER / 4)]          
        [SerializeField] private Goo _referencePositionVertical           = null;
        [SerializeField] private Goo _referencePositionVerticalOverride   = null;

        public AlignmentHorizontal PositionAlignmentHorizontal { get { return _positionHorizontalAlignment; } set { DirtyPositionHorizontal |= _positionHorizontalAlignment != value; _positionHorizontalAlignment = value; ValidateReferenceHorizontal(); } }
        public AlignmentVertical   PositionAlignmentVertical   { get { return _positionVerticalAlignment;   } set { DirtyPositionVertical   |= _positionVerticalAlignment   != value; _positionVerticalAlignment   = value; ValidateReferenceVertical  (); } }
        public Value PositionHorizontal { get { return _positionHorizontalValue; } set { DirtyPositionHorizontal |= _positionHorizontalValue != value; _positionHorizontalValue = value; } }
        public Value PositionVertical   { get { return _positionVerticalValue;   } set { DirtyPositionVertical   |= _positionVerticalValue   != value; _positionVerticalValue = value;   } }

        [Space(SPACER)]
        [SerializeField] private AlignmentHorizontal _positionHorizontalAlignment = AlignmentHorizontal.CENTRE;
        [SerializeField] private Value               _positionHorizontalValue     = new Value(ValueType.PERCENTAGE, 0f);
                                                                                  
        [Space(SPACER)]                                                           
        [SerializeField] private AlignmentVertical   _positionVerticalAlignment   = AlignmentVertical.CENTRE;
        [SerializeField] private Value               _positionVerticalValue       = new Value(ValueType.PERCENTAGE, 0f);

        public PositionConstraintHorizontal PositionConstraintHorizontal { get { return _positionConstraintHorizontal; } set { DirtyPositionHorizontal |= _positionConstraintHorizontal != value; _positionConstraintHorizontal = value; } }
        public PositionConstraintVertical   PositionConstraintVertical   { get { return _positionConstraintVertical;   } set { DirtyPositionVertical   |= _positionConstraintVertical   != value; _positionConstraintVertical   = value; } }

        [Space(SPACER)]
        [SerializeField] private PositionConstraintHorizontal _positionConstraintHorizontal = PositionConstraintHorizontal.NONE;
        [SerializeField] private PositionConstraintVertical   _positionConstraintVertical   = PositionConstraintVertical  .NONE;

        public Goo ReferenceSizeHorizontalOverride { get { return _referenceSizeHorizontalOverride; } set { DirtySizeHorizontal |= _referenceSizeHorizontalOverride != value; _referenceSizeHorizontalOverride = value; } }
        public Goo ReferenceSizeVerticalOverride   { get { return _referenceSizeVerticalOverride;   } set { DirtySizeVertical   |= _referenceSizeVerticalOverride   != value; _referenceSizeVerticalOverride   = value; } }

        [Space(SPACER)]
        [SerializeField] private Goo _referenceSizeHorizontal         = null;
        [SerializeField] private Goo _referenceSizeHorizontalOverride = null;
                                                                      
        [Space(SPACER / 4)]                                           
        [SerializeField] private Goo _referenceSizeVertical           = null;
        [SerializeField] private Goo _referenceSizeVerticalOverride   = null;

        public Value SizeHorizontal { get { return _sizeHorizontalValue; } set { DirtySizeHorizontal |= _sizeHorizontalValue != value; _sizeHorizontalValue = value; } }
        public Value SizeVertical   { get { return _sizeVerticalValue;   } set { DirtySizeVertical   |= _sizeVerticalValue   != value; _sizeVerticalValue = value;   } }
        public SizeType SizeTypeHorizontal { get { return _sizeHorizontalType; } set { DirtySizeHorizontal |= _sizeHorizontalType != value; _sizeHorizontalType = value; ValidateChildReferencesHorizontal(); } }
        public SizeType SizeTypeVertical   { get { return _sizeVerticalType;   } set { DirtySizeVertical   |= _sizeVerticalType   != value; _sizeVerticalType   = value; ValidateChildReferencesVertical();   } }

        [Space(SPACER)]
        [FormerlySerializedAs("_sizeHorizontal")]
        [SerializeField] private SizeType _sizeHorizontalType  = SizeType.EXPAND;
        [SerializeField] private Value    _sizeHorizontalValue = new Value(ValueType.PERCENTAGE, 100f);
                                                                                   
        [Space(SPACER)]
        [FormerlySerializedAs("_sizeVertical")]
        [SerializeField] private SizeType _sizeVerticalType    = SizeType.EXPAND;
        [SerializeField] private Value    _sizeVerticalValue   = new Value(ValueType.PERCENTAGE, 100f);

        public SizeMatching SizeMatching      { get { return _sizeMatching;      } set { DirtySizeHorizontal |= _sizeMatching      != value; DirtySizeVertical |= _sizeMatching      != value; _sizeMatching      = value; } }
        public SizeMatching SizeDeltaMatching { get { return _sizeDeltaMatching; } set { DirtySizeHorizontal |= _sizeDeltaMatching != value; DirtySizeVertical |= _sizeDeltaMatching != value; _sizeDeltaMatching = value; } }
        public SizeChaining SizeChaining      { get { return _sizeChaining;      } set { DirtySizeHorizontal |= _sizeChaining      != value; DirtySizeVertical |= _sizeChaining      != value; _sizeChaining      = value; } }

        [Space(SPACER)]                                                            
        [SerializeField] private SizeMatching _sizeMatching        = SizeMatching.NONE;
        [SerializeField] private SizeMatching _sizeDeltaMatching   = SizeMatching.NONE;
        [SerializeField] private SizeChaining _sizeChaining        = SizeChaining.NONE;

        public SizeConstraintHorizontal SizeConstraintHorizontal { get { return _sizeConstraintHorizontal; } set { DirtySizeHorizontal |= _sizeConstraintHorizontal != value; _sizeConstraintHorizontal = value; } }
        public SizeConstraintVertical   SizeConstraintVertical   { get { return _sizeConstraintVertical;   } set { DirtySizeVertical   |= _sizeConstraintVertical   != value; _sizeConstraintVertical   = value; } }

        [Space(SPACER)]
        [SerializeField] private SizeConstraintHorizontal _sizeConstraintHorizontal = SizeConstraintHorizontal.NONE;
        [SerializeField] private SizeConstraintVertical   _sizeConstraintVertical   = SizeConstraintVertical  .NONE;

        public LayoutType          LayoutHorizontalType        { get { return _layoutHorizontalType;        } set { DirtyLayoutHorizontal |= _layoutHorizontalType        != value; _layoutHorizontalType        = value; } }
        public LayoutMode          LayoutHorizontalMode        { get { return _layoutHorizontalMode;        } set { DirtyLayoutHorizontal |= _layoutHorizontalMode        != value; _layoutHorizontalMode        = value; } }
        public AlignmentHorizontal LayoutHorizontalAlignment   { get { return _layoutHorizontalAlignment;   } set { DirtyLayoutHorizontal |= _layoutHorizontalAlignment   != value; _layoutHorizontalAlignment   = value; } }
        public Value               LayoutHorizontalPadding     { get { return _layoutHorizontalPadding;     } set { DirtyLayoutHorizontal |= _layoutHorizontalPadding     != value; _layoutHorizontalPadding     = value; } }
        public bool                LayoutHorizontalPadEdges    { get { return _layoutHorizontalPadEdges;    } set { DirtyLayoutHorizontal |= _layoutHorizontalPadEdges    != value; _layoutHorizontalPadEdges    = value; } }
        public bool                LayoutHorizontalEquidistant { get { return _layoutHorizontalEquidistant; } set { DirtyLayoutHorizontal |= _layoutHorizontalEquidistant != value; _layoutHorizontalEquidistant = value; } }

        [Space(SPACER)]
        [FormerlySerializedAs("_layoutHorizontal")]
        [SerializeField] private LayoutType          _layoutHorizontalType        = LayoutType.NONE;
        [SerializeField] private LayoutMode          _layoutHorizontalMode        = LayoutMode.BOUNDS;
        [SerializeField] private AlignmentHorizontal _layoutHorizontalAlignment   = AlignmentHorizontal.LEFT;
        [FormerlySerializedAs("_layoutHorizontalValue")]
        [SerializeField] private Value               _layoutHorizontalPadding     = new Value(ValueType.PERCENTAGE, 0f);
        [SerializeField] private bool                _layoutHorizontalPadEdges    = true;
        [SerializeField] private bool                _layoutHorizontalEquidistant = false;

        public LayoutType          LayoutVerticalType        { get { return _layoutVerticalType;        } set { DirtyLayoutVertical |= _layoutVerticalType        != value; _layoutVerticalType        = value; } }
        public LayoutMode          LayoutVerticalMode        { get { return _layoutVerticalMode;        } set { DirtyLayoutVertical |= _layoutVerticalMode        != value; _layoutVerticalMode        = value; } }
        public AlignmentVertical   LayoutVerticalAlignment   { get { return _layoutVerticalAlignment;   } set { DirtyLayoutVertical |= _layoutVerticalAlignment   != value; _layoutVerticalAlignment   = value; } }
        public Value               LayoutVerticalPadding     { get { return _layoutVerticalPadding;     } set { DirtyLayoutVertical |= _layoutVerticalPadding     != value; _layoutVerticalPadding     = value; } }
        public bool                LayoutVerticalPadEdges    { get { return _layoutVerticalPadEdges;    } set { DirtyLayoutVertical |= _layoutVerticalPadEdges    != value; _layoutVerticalPadEdges    = value; } }
        public bool                LayoutVerticalEquidistant { get { return _layoutVerticalEquidistant; } set { DirtyLayoutVertical |= _layoutVerticalEquidistant != value; _layoutVerticalEquidistant = value; } }

        [Space(SPACER)]
        [FormerlySerializedAs("_layoutVertical")]
        [SerializeField] private LayoutType          _layoutVerticalType        = LayoutType.NONE;
        [SerializeField] private LayoutMode          _layoutVerticalMode        = LayoutMode.BOUNDS;
        [SerializeField] private AlignmentVertical   _layoutVerticalAlignment   = AlignmentVertical.TOP;
        [FormerlySerializedAs("_layoutVerticalValue")]
        [SerializeField] private Value               _layoutVerticalPadding     = new Value(ValueType.PERCENTAGE, 0f);
        [SerializeField] private bool                _layoutVerticalPadEdges    = true;
        [SerializeField] private bool                _layoutVerticalEquidistant = false;

        [Space(SPACER)]
        [SerializeField] private float _ratioWidth  = 1f;
        [SerializeField] private float _ratioHeight = 1f;

        public Vector3    Pivot    => _rectTransform.position;
        public Vector3    Centre   => _rectTransform.position - (Rightward * _pivotHorizontal * (Width / 2f)) - (Upward * _pivotVertical * (Height / 2f));
        public Vector2    Size     => _rectTransform.rect.size * _rectTransform.lossyScale;
        public Vector2    Scale    => _rectTransform.lossyScale;
        public Quaternion Rotation => _rectTransform.rotation;

        public float Width  => Size.x;
        public float Height => Size.y;

        public Vector3 Rightward =>  _rectTransform.right;
        public Vector3 Leftward  => -_rectTransform.right;
        public Vector3 Upward    =>  _rectTransform.up;
        public Vector3 Downward  => -_rectTransform.up;
        public Vector3 Forward   =>  _rectTransform.forward;
        public Vector3 Backward  => -_rectTransform.forward;

        public Vector3 Left   => Centre + Leftward  * (Width  / 2f);
        public Vector3 Right  => Centre + Rightward * (Width  / 2f);
        public Vector3 Top    => Centre + Upward    * (Height / 2f);
        public Vector3 Bottom => Centre + Downward  * (Height / 2f);

        // corner points, in clockwise order starting from top left corner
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
        #endregion

        #region Unity Callbacks
        public void Reset()
        {
            Validate();

            _rectTransform.localPosition    = Vector3.zero;
            _rectTransform.localRotation    = Quaternion.identity;
            _rectTransform.localScale       = Vector3.one;

            _localPosition                 = _rectTransform.localPosition;
            _localScale                    = _rectTransform.localScale;
            _rotation                      = _rectTransform.rotation;

            _positionHorizontalAlignment   = AlignmentHorizontal.CENTRE;
            _positionHorizontalValue.Type  = ValueType.PERCENTAGE;
            _positionHorizontalValue.Float = 0;

            _positionVerticalAlignment     = AlignmentVertical.CENTRE;
            _positionVerticalValue.Type    = ValueType.PERCENTAGE;
            _positionVerticalValue.Float   = 0;
                                          
            _sizeHorizontalType            = SizeType.EXPAND;
            _sizeHorizontalValue.Type      = ValueType.PERCENTAGE;
            _sizeHorizontalValue.Float     = 100f;
                                          
            _sizeVerticalType              = SizeType.EXPAND;
            _sizeVerticalValue.Type        = ValueType.PERCENTAGE;
            _sizeVerticalValue.Float       = 100f;

            _sizeDeltaMatching             = SizeMatching.NONE;

            if (!_parent)
            {
                _sizeHorizontalValue.Type  = ValueType.VALUE;
                _sizeHorizontalValue.Float = 1f;

                _sizeVerticalValue.Type    = ValueType.VALUE;
                _sizeVerticalValue.Float   = 1f;

                _rectTransform.anchorMin    = Vector3.zero;
                _rectTransform.anchorMax    = Vector3.zero;
                _rectTransform.sizeDelta    = new Vector2(1f, 1f);
            }
        }

        public void Awake()
        {
            Validate();
            Dirty = true;
        }

        public void OnEnable()
        {
            Validate();
            Dirty = true;

            _parent?.OnTransformChildrenChanged();

            if (_parent == null && InPrefabMode)
            {
                _rectTransform.anchorMin = Vector3.zero;
                _rectTransform.anchorMax = Vector3.zero;
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _sizeLiteral.x);
                _rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical  , _sizeLiteral.y);
            }
        }

        public void OnDisable()
        {
            _parent?.OnTransformChildrenChanged();
        }

        public void OnTransformParentChanged()
        {
            if (!gameObject.activeInHierarchy)
                return;

            DirtyPositionHorizontal = true;
            DirtyPositionVertical   = true;

            DirtySizeHorizontal     = true;
            DirtySizeVertical       = true;

            ValidateParent();
            ValidateRoot();
            ValidateReferences();
        }

        public void OnTransformChildrenChanged()
        {
            if (!gameObject.activeInHierarchy)
                return;

            DirtySizeHorizontal |= SizeTypeHorizontal == SizeType.SHRINK;
            DirtySizeVertical   |= SizeTypeVertical   == SizeType.SHRINK;

            DirtyLayoutHorizontal |= LayoutHorizontalType != LayoutType.NONE;
            DirtyLayoutVertical   |= LayoutVerticalType   != LayoutType.NONE;

            ValidateChildren();
        }

        public void OnDestroy()
        {
            if (!_parent)
                return;

            _parent.Children.Remove(this);

            _parent.DirtySizeHorizontal |= SizeTypeHorizontal == SizeType.SHRINK;
            _parent.DirtySizeVertical   |= SizeTypeVertical   == SizeType.SHRINK;

            _parent.DirtyLayoutHorizontal |= LayoutHorizontalType != LayoutType.NONE;
            _parent.DirtyLayoutVertical   |= LayoutVerticalType   != LayoutType.NONE;
        }
        #endregion

        #region Dirt
        public void SendDirtValues()
        {
            DirtyPositionHorizontal |= PositionHorizontal     .Dirty;
            DirtyPositionVertical   |= PositionVertical       .Dirty;
            DirtySizeHorizontal     |= SizeHorizontal         .Dirty;
            DirtySizeVertical       |= SizeVertical           .Dirty;
            DirtyLayoutHorizontal   |= LayoutHorizontalPadding.Dirty;
            DirtyLayoutVertical     |= LayoutVerticalPadding  .Dirty;

            PositionHorizontal     .Dirty = false;
            PositionVertical       .Dirty = false;
            SizeHorizontal         .Dirty = false;
            SizeVertical           .Dirty = false;
            LayoutHorizontalPadding.Dirty = false;
            LayoutVerticalPadding  .Dirty = false;
        }

        public void SendDirtTransform()
        {
            if (!_parent)
            {
                DirtySizeHorizontal |= _sizeDelta.x != _rectTransform.sizeDelta.x;
                DirtySizeVertical   |= _sizeDelta.y != _rectTransform.sizeDelta.y;
            }

            // if position has changed
            DirtyPositionHorizontal |= _localPosition.x != _rectTransform.localPosition.x;
            DirtyPositionVertical   |= _localPosition.y != _rectTransform.localPosition.y;

            // if size has changed
            DirtySizeHorizontal |= _localScale.x != _rectTransform.localScale.x;
            DirtySizeVertical   |= _localScale.y != _rectTransform.localScale.y;

            // if rotation has changed, and position/size constraints are enabled
            if (_rotation != _rectTransform.rotation)
            {
                DirtyPositionHorizontal |= _positionConstraintHorizontal != PositionConstraintHorizontal.NONE;
                DirtyPositionVertical   |= _positionConstraintVertical   != PositionConstraintVertical  .NONE;
                DirtySizeHorizontal     |= _sizeConstraintHorizontal     != SizeConstraintHorizontal    .NONE;
                DirtySizeVertical       |= _sizeConstraintVertical       != SizeConstraintVertical      .NONE;
            }

            // clean transform
            _localPosition = _rectTransform.localPosition;
            _localScale    = _rectTransform.localScale;
            _rotation      = _rectTransform.rotation;
            _sizeDelta     = _rectTransform.sizeDelta;
        }

        public void SendDirtPositionHorizontal()
        {
            _dirtyPositionHorizontal = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif

            // if size is dependent on position via constraint, dirty
            DirtySizeHorizontal |= _sizeConstraintHorizontal != SizeConstraintHorizontal.NONE;

            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtPositionHorizontalDownward();

            if (_parent)
                _parent.ReceiveDirtPositionHorizontalUpward();
        }

        public void ReceiveDirtPositionHorizontalDownward()
        {
            DirtyPositionHorizontal = true;
        }

        public void ReceiveDirtPositionHorizontalUpward()
        {
            DirtySizeHorizontal |= _sizeHorizontalType == SizeType.SHRINK;

            DirtyLayoutHorizontal |= _layoutHorizontalType == LayoutType.SHRINK 
                || (_layoutHorizontalType == LayoutType.EXPAND && _layoutHorizontalMode == LayoutMode.BOUNDS);
        }

        public void SendDirtPositionVertical()
        {
            _dirtyPositionVertical = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif

            // if size is dependent on position via constraint, dirty
            DirtySizeVertical |= _sizeConstraintVertical != SizeConstraintVertical.NONE;

            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtPositionVerticalDownward();

            if (_parent)
                _parent.ReceiveDirtPositionVerticalUpward();
        }

        public void ReceiveDirtPositionVerticalDownward()
        {
            DirtyPositionVertical = true;
        }

        public void ReceiveDirtPositionVerticalUpward()
        {
            DirtySizeVertical |= _sizeVerticalType == SizeType.SHRINK;

            DirtyLayoutVertical |= (_layoutVerticalType != LayoutType.NONE)
                || (_layoutVerticalType == LayoutType.EXPAND && _layoutVerticalMode == LayoutMode.BOUNDS);
        }

        public void SendDirtSizeHorizontal()
        {
            _dirtySizeHorizontal = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif

            // if position is dependent on size via constraint, dirty
            DirtyPositionHorizontal |= _positionConstraintHorizontal != PositionConstraintHorizontal.NONE;

            // if vertical size is dependent, dirty
            DirtySizeVertical |=
                    (  _sizeChaining             == SizeChaining.HORIZONTAL
                    || _sizeMatching             == SizeMatching.HORIZONTAL
                    || _sizeMatching             == SizeMatching.MIN
                    || _sizeMatching             == SizeMatching.MAX
                    || _sizeDeltaMatching        == SizeMatching.HORIZONTAL
                    || _sizeDeltaMatching        == SizeMatching.MIN
                    || _sizeDeltaMatching        == SizeMatching.MAX
                    || _sizeConstraintHorizontal != SizeConstraintHorizontal.NONE);

            // if horizontal layout is dependent on size, dirty
            DirtyLayoutHorizontal |=
                (  _layoutHorizontalType         == LayoutType.SHRINK
                || _layoutHorizontalMode         == LayoutMode.BOUNDS
                || _layoutHorizontalPadding.Type == ValueType .PERCENTAGE
                || _layoutHorizontalEquidistant);
        
            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtSizeHorizontalDownward();

            if (_parent)
                _parent.ReceiveDirtSizeHorizontalUpward();
        }

        public void ReceiveDirtSizeHorizontalDownward()
        {
            DirtySizeHorizontal = true;
        }

        public void ReceiveDirtSizeHorizontalUpward()
        {
            DirtySizeHorizontal |= _sizeHorizontalType == SizeType.SHRINK;

            DirtyLayoutHorizontal |=
                (  _layoutHorizontalType         == LayoutType.SHRINK
                || _layoutHorizontalMode         == LayoutMode.BOUNDS
                || _layoutHorizontalPadding.Type == ValueType .PERCENTAGE
                || _layoutHorizontalEquidistant);
        }

        public void SendDirtSizeVertical()
        {
            _dirtySizeVertical = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif
            
            // if position is dependent on size via constraint, dirty
            DirtyPositionVertical |= _positionConstraintVertical != PositionConstraintVertical.NONE;

            // if horizontal size is dependent, dirty
            DirtySizeHorizontal |=
                    (  _sizeChaining           == SizeChaining.VERTICAL
                    || _sizeMatching           == SizeMatching.VERTICAL
                    || _sizeMatching           == SizeMatching.MIN
                    || _sizeMatching           == SizeMatching.MAX
                    || _sizeDeltaMatching      == SizeMatching.VERTICAL
                    || _sizeDeltaMatching      == SizeMatching.MIN
                    || _sizeDeltaMatching      == SizeMatching.MAX
                    || _sizeConstraintVertical != SizeConstraintVertical.NONE);

            // if vertical layout is dependent on size, dirty
            DirtyLayoutVertical |=
                (  _layoutVerticalType         == LayoutType.SHRINK
                || _layoutVerticalMode         == LayoutMode.BOUNDS
                || _layoutVerticalPadding.Type == ValueType .PERCENTAGE
                || _layoutVerticalEquidistant);
        
            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtSizeVerticalDownward();

            if (_parent)
                _parent.ReceiveDirtSizeVerticalUpward();
        }

        public void ReceiveDirtSizeVerticalDownward()
        {
            DirtySizeVertical = true;
        }

        public void ReceiveDirtSizeVerticalUpward()
        {
            DirtySizeVertical |= _sizeVerticalType == SizeType.SHRINK;

            DirtyLayoutVertical |=
                (  _layoutVerticalType         == LayoutType.SHRINK
                || _layoutVerticalMode         == LayoutMode.BOUNDS
                || _layoutVerticalPadding.Type == ValueType .PERCENTAGE
                || _layoutVerticalEquidistant);
        }

        public void SendDirtLayoutHorizontal()
        {
            _dirtyLayoutHorizontal = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif

            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtLayoutHorizontalDownward();

            if (_parent)
                _parent.ReceiveDirtLayoutHorizontalUpward();
        }

        public void ReceiveDirtLayoutHorizontalDownward()
        {
            DirtyPositionHorizontal = true;
            DirtySizeHorizontal     = true;
        }

        public void ReceiveDirtLayoutHorizontalUpward()
        {
            DirtySizeHorizontal |= _sizeHorizontalType == SizeType.SHRINK;
        }
        
        public void SendDirtLayoutVertical()
        {
            _dirtyLayoutVertical = true;

            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif
            
            for (int i = 0; i < Children.Count; i++)
                Children[i].ReceiveDirtLayoutVerticalDownward();

            if (_parent)
                _parent.ReceiveDirtLayoutVerticalUpward();
        }

        public void ReceiveDirtLayoutVerticalDownward()
        {
            DirtyPositionVertical = true;
            DirtySizeVertical     = true;
        }

        public void ReceiveDirtLayoutVerticalUpward()
        {
            DirtySizeVertical |= _sizeVerticalType == SizeType.SHRINK;
        }
        #endregion

        #region Validation
        public void Validate()
        {
            _rectTransform = GetComponent<RectTransform>();

            ValidateParent();
            ValidateChildren();
            ValidateRoot();
            ValidateReferences();
            ValidateBoxCollider();
            ValidateBoxCollider2D();
            ValidateTextMeshPro();
            ValidateTextMeshProUGUI();
        }

        private void ValidateParent()
        {
            Transform parent = _rectTransform.parent;

            if (_parent)
            {
                _parent.Children.Remove(this);
                _parent.Dirty = true;
            }

            if (!parent)
            {
                _parent = null;
                return;
            }

            _parent = parent.GetComponent<Goo>();
            if (!_parent || !isActiveAndEnabled)
                return;

            _parent.ValidateChildren();
            _parent.Dirty = true;
        }

        private void ValidateChildren()
        {
            Children.Clear();
            for (int i = 0; i < _rectTransform.childCount; i++)
            {
                Transform child = _rectTransform.GetChild(i);
                if (   !child.gameObject.activeInHierarchy 
                    || !child.TryGetComponent(out Goo childGoo) 
                    || !childGoo.isActiveAndEnabled)
                    continue;

                Children.Add(childGoo);
            }
        }

        private void ValidateRoot()
        {
            _root = this;
            while (_root.Parent)
                _root = _root.Parent;
        }

        private void ValidateReferences()
        {
            ValidateReferenceHorizontal();
            ValidateReferenceVertical  ();
        }

        private void ValidateReferenceHorizontal()
        {
            FindReferenceHorizontalPosition(out _referencePositionHorizontal);
            FindReferenceHorizontalSize    (out _referenceSizeHorizontal    );

            if (Children.Contains(_referencePositionHorizontalOverride))
                _referencePositionHorizontalOverride = null;

            if (Children.Contains(_referenceSizeHorizontalOverride))
                _referenceSizeHorizontalOverride = null;

            if (   _referencePositionHorizontal
                && _referencePositionHorizontal.GetReferencePositionHorizontal(out Goo referencePositionHorizontal) 
                && referencePositionHorizontal == this)
                _referencePositionHorizontal = null;

            if (  _referenceSizeHorizontal
                && _referenceSizeHorizontal.GetReferenceSizeHorizontal(out Goo referenceSizeHorizontal) 
                && referenceSizeHorizontal == this)
                _referenceSizeHorizontal = null;
        }

        private void ValidateReferenceVertical()
        {
            FindReferenceVerticalPosition(out _referencePositionVertical);
            FindReferenceVerticalSize    (out _referenceSizeVertical    );

            if (Children.Contains(_referencePositionVerticalOverride))
                _referencePositionVerticalOverride = null;

            if (Children.Contains(_referenceSizeVerticalOverride))
                _referenceSizeVerticalOverride = null;

            if (   _referencePositionVertical
                && _referencePositionVertical.GetReferencePositionVertical(out Goo referencePositionVertical) 
                && referencePositionVertical == this)
                _referencePositionVertical = null;

            if (  _referenceSizeVertical
                && _referenceSizeVertical.GetReferenceSizeVertical(out Goo referenceSizeVertical) 
                && referenceSizeVertical == this)
                _referenceSizeVertical = null;
        }

        private void ValidateChildReferencesHorizontal()
        {
            for (int i = 0; i < Children.Count; i++)
                Children[i].ValidateReferenceHorizontal();
        }

        private void ValidateChildReferencesVertical()
        {
            for (int i = 0; i < Children.Count; i++)
                Children[i].ValidateReferenceVertical();
        }

        private void ValidateBoxCollider()
        {
            if (BoxCollider)
                return;

            if (!TryGetComponent(out BoxCollider))
                return;
        }

        private void ValidateBoxCollider2D()
        {
            if (BoxCollider2D)
                return;

            if (!TryGetComponent(out BoxCollider2D))
                return;
        }

        private void ValidateTextMeshPro()
        {
            if (TextMeshPro)
                return;

            if (!TryGetComponent(out TextMeshPro))
                return;

            void DirtyLayoutCallback() 
                => Dirty = true;

            TextMeshPro.UnregisterDirtyLayoutCallback(DirtyLayoutCallback);
            TextMeshPro.RegisterDirtyLayoutCallback  (DirtyLayoutCallback);
        }

        private void ValidateTextMeshProUGUI()
        {
            if (TextMeshProUGUI)
                return;

            if (!TryGetComponent(out TextMeshProUGUI))
                return;
            
            void DirtyLayoutCallback() 
                => Dirty = true;

            TextMeshProUGUI.UnregisterDirtyLayoutCallback(DirtyLayoutCallback);
            TextMeshProUGUI.RegisterDirtyLayoutCallback  (DirtyLayoutCallback);
        }
        #endregion

        #region Tick
        public void Update()
        {
            if (_parent)
                return;
            
            #if UNITY_EDITOR
            Validate();
            #endif

            Tick();
        }

        public void Tick()
        {
            if (!isActiveAndEnabled)
                return;

            if (!_parent)
            {
                TickParentless();
                return;
            }

            SendDirtValues();
            SendDirtTransform();

            if (!Dirty)
            {
                TickClean();
                return;
            }

            TickDirty();
        }

        private void TickParentless()
        {
            _rectTransform.anchorMin        = Vector3.zero;
            _rectTransform.anchorMax        = Vector3.zero;

            void SendDirtRecursive(Goo goo)
            {
                if (!goo.isActiveAndEnabled)
                    return;

                goo.SendDirtValues();
                goo.SendDirtTransform();

                for (int i = 0; i < goo.Children.Count; i++)
                    SendDirtRecursive(goo.Children[i]);
            }
            SendDirtRecursive(this);

            if (Dirty)
            {
                TickPivot       ();
                TickLayout      ();
                TickChildren    ();
                ReTickLayout    ();
                TickBoxColliders();

                _sizeLiteral = _rectTransform.rect.size;
            }
            else
            {
                TickChildren();
            }

            void CleanRecursive(Goo goo)
            {
                if (!goo.isActiveAndEnabled)
                    return;

                goo.Dirty = false;

                for (int i = 0; i < goo.Children.Count; i++)
                    CleanRecursive(goo.Children[i]);
            }
            CleanRecursive(this);
        }

        private void TickClean()
        {
            TickChildren();
        }

        private void TickDirty()
        {
            TickPivot             ();
            TickSize              ();
            TickPosition          ();
            TickConstraintSize    ();
            TickConstraintPosition();
            TickLayout            ();
            TickChildren          ();
            ReTickLayout          ();
            ReTickSize            ();
            TickBoxColliders      ();

            _sizeLiteral = _rectTransform.rect.size;
        }

        private void TickChildren()
        {
            for (int i = 0; i < Children.Count; i++)
                Children[i].Tick();
        }
        #endregion

        #region Pivot
        private void TickPivot()
        {
            _pivotHorizontal = Mathf.Clamp(_pivotHorizontal, -1f, 1f);
            _pivotVertical   = Mathf.Clamp(_pivotVertical  , -1f, 1f);
            _rectTransform.pivot = new Vector2((_pivotHorizontal + 1f) / 2f, (_pivotVertical + 1f) / 2f);
        }
        #endregion

        #region Reference
        public bool FindReferenceHorizontalPosition(out Goo reference)
        {
            reference = _parent;

            if (!reference)
                return false;

            if (reference.SizeTypeHorizontal == SizeType.SHRINK)
            {
                if (   reference.PivotHorizontal <= -1f
                    && PositionAlignmentHorizontal == AlignmentHorizontal.LEFT)
                    return true;

                if (   reference.PivotHorizontal >= 1f 
                    && PositionAlignmentHorizontal == AlignmentHorizontal.RIGHT)
                    return true;

                return reference.FindReferenceHorizontalPosition(out reference);
            }

            return true;
        }

        public bool FindReferenceHorizontalSize(out Goo reference)
        {
            reference = _parent;

            if (!reference)
                return false;

            if (reference.SizeTypeHorizontal == SizeType.SHRINK)
                return reference.FindReferenceHorizontalSize(out reference);

            return true;
        }

        public bool FindReferenceVerticalPosition(out Goo reference)
        {
            reference = _parent;

            if (!reference)
                return false;

            if (reference.SizeTypeVertical == SizeType.SHRINK)
            {
                if (   reference.PivotVertical <= -1f
                    && PositionAlignmentVertical == AlignmentVertical.BOTTOM)
                    return true;

                if (   reference.PivotVertical >= 1f 
                    && PositionAlignmentVertical == AlignmentVertical.TOP)
                    return true;

                return reference.FindReferenceVerticalPosition(out reference);
            }

            return true;
        }

        public bool FindReferenceVerticalSize(out Goo reference)
        {
            reference = _parent;

            if (!reference)
                return false;

            if (reference.SizeTypeVertical == SizeType.SHRINK)
                return reference.FindReferenceVerticalSize(out reference);

            return true;
        }

        public bool GetReferencePositionHorizontal(out Goo reference)
        {
            return reference = _referencePositionHorizontalOverride? _referencePositionHorizontalOverride : _referencePositionHorizontal;
        }

        public bool GetReferencePositionVertical(out Goo reference)
        {
            return reference = _referencePositionVerticalOverride? _referencePositionVerticalOverride : _referencePositionVertical;
        }

        public bool GetReferenceSizeHorizontal(out Goo reference)
        {
            return reference = _referenceSizeHorizontalOverride? _referenceSizeHorizontalOverride : _referenceSizeHorizontal;
        }

        public bool GetReferenceSizeVertical(out Goo reference)
        {
            return reference = _referenceSizeVerticalOverride? _referenceSizeVerticalOverride : _referenceSizeVertical;
        }
        #endregion

        #region Size
        private void TickSize()
        {
            _rectTransform.anchorMin = Vector3.zero;
            _rectTransform.anchorMax = Vector3.one;

            TickSizeHorizontalExpand();
            TickSizeVerticalExpand  ();

            if (   _sizeHorizontalType == SizeType.SHRINK
                || _sizeVerticalType   == SizeType.SHRINK)
                return;

            TickSizeMatching();
        }

        private void ReTickSize()
        {
            if (   _sizeHorizontalType != SizeType.SHRINK
                && _sizeVerticalType   != SizeType.SHRINK)
                return;

            _rectTransform.anchorMin = Vector3.zero;
            _rectTransform.anchorMax = Vector3.one;

            TickSizeHorizontalShrink();
            TickSizeVerticalShrink  ();

            TickSizeMatching();

            TickChildren();
        }

        private void TickSizeMatching()
        {
            if (!DirtySizeHorizontal && !DirtySizeVertical)
                return;

            switch (_sizeDeltaMatching)
            {
                case SizeMatching.NONE: break;
                case SizeMatching.HORIZONTAL: TickSizeDeltaMatchingHorizontal(); break;
                case SizeMatching.VERTICAL  : TickSizeDeltaMatchingVertical  (); break;
                case SizeMatching.MIN       : TickSizeDeltaMatchingMin       (); break;
                case SizeMatching.MAX       : TickSizeDeltaMatchingMax       (); break;
            }

            switch (_sizeMatching)
            {
                case SizeMatching.NONE: break;
                case SizeMatching.HORIZONTAL: TickSizeMatchingHorizontal(); break;
                case SizeMatching.VERTICAL  : TickSizeMatchingVertical  (); break;
                case SizeMatching.MIN       : TickSizeMatchingMin       (); break;
                case SizeMatching.MAX       : TickSizeMatchingMax       (); break;
            }

            switch (_sizeChaining)
            {
                case SizeChaining.NONE      : TickSizeChainingNone      (); break;
                case SizeChaining.HORIZONTAL: TickSizeChainingHorizontal(); break;
                case SizeChaining.VERTICAL  : TickSizeChainingVertical  (); break;
            }
        }

        private void TickSizeHorizontalExpand()
        {
            if (!DirtySizeHorizontal || _sizeHorizontalType != SizeType.EXPAND)
                return;

            switch (_sizeHorizontalValue.Type)
            {
                case ValueType.PERCENTAGE: SetWidthPercentage(_sizeHorizontalValue.Float); break;
                case ValueType.VALUE     : SetWidthValue     (_sizeHorizontalValue.Float); break;
                case ValueType.DELTA     : SetWidthDelta     (_sizeHorizontalValue.Float); break;
            }
        }

        private void TickSizeHorizontalShrink()
        {
            if (!DirtySizeHorizontal || _sizeHorizontalType != SizeType.SHRINK)
                return;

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

            if (TextMeshPro)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshPro);
                left  = Mathf.Min(left , bounds.HorizontalMin / s);
                right = Mathf.Max(right, bounds.HorizontalMax / s);
            }

            if (TextMeshProUGUI)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshProUGUI);
                left  = Mathf.Min(left , bounds.HorizontalMin / s);
                right = Mathf.Max(right, bounds.HorizontalMax / s);
            }

            float value = (_sizeHorizontalValue.Type == ValueType.PERCENTAGE && GetReferenceSizeHorizontal(out Goo reference))
                ? (_sizeHorizontalValue.Float / 100f) * reference.RectTransform.rect.width
                : _sizeHorizontalValue.Float;

            float GetWidthValueCentre()
            {
                left = Mathf.Abs(left);

                right = right / Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, _pivotHorizontal));
                left  = left  / Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, _pivotHorizontal));

                return (Mathf.Max(right, left) * 2f) + value;
            }

            float GetWidthValueLeft()
            {
                return Mathf.Max(0f, right) + value;
            }

            float GetWidthValueRight()
            {
                return Mathf.Abs(Mathf.Min(0f, left)) + value;
            }

            switch (_pivotHorizontal)
            {
                case  1f: SetWidthValue(GetWidthValueRight ()); break;
                case -1f: SetWidthValue(GetWidthValueLeft  ()); break;
                default : SetWidthValue(GetWidthValueCentre()); break;
            }
        }

        private void TickSizeVerticalExpand()
        {
            if (!DirtySizeVertical || _sizeVerticalType != SizeType.EXPAND)
                return; 

            switch (_sizeVerticalValue.Type)
            {
                case ValueType.PERCENTAGE: SetHeightPercentage(_sizeVerticalValue.Float); break;
                case ValueType.VALUE     : SetHeightValue     (_sizeVerticalValue.Float); break;
                case ValueType.DELTA     : SetHeightDelta     (_sizeVerticalValue.Float); break;
            }
        }

        private void TickSizeVerticalShrink()
        {
            if (!DirtySizeVertical || _sizeVerticalType != SizeType.SHRINK)
                return;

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

            if (TextMeshPro)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshPro);
                bottom  = Mathf.Min(bottom, bounds.VerticalMin / s);
                top     = Mathf.Max(top   , bounds.VerticalMax / s);
            }

            if (TextMeshProUGUI)
            {
                Bounds bounds = GetBoundsTextMeshPro(TextMeshProUGUI);
                bottom  = Mathf.Min(bottom, bounds.VerticalMin / s);
                top     = Mathf.Max(top   , bounds.VerticalMax / s);
            }

            float value = (_sizeVerticalValue.Type == ValueType.PERCENTAGE && GetReferenceSizeVertical(out Goo reference))
                ? (_sizeVerticalValue.Float / 100f) * reference.RectTransform.rect.height
                : _sizeVerticalValue.Float;

            float GetHeightValueCentre()
            {
                bottom = Mathf.Abs(bottom);
                 
                top    = top    / Mathf.Lerp(2f, 0f, Mathf.InverseLerp(-1f,  1f, _pivotVertical));
                bottom = bottom / Mathf.Lerp(2f, 0f, Mathf.InverseLerp( 1f, -1f, _pivotVertical));

                return (Mathf.Max(top, bottom) * 2f) + value;
            }

            float GetHeightValueBottom()
            {
                return Mathf.Max(0f, top) + value;
            }

            float GetHeightValueTop()
            {
                return Mathf.Abs(Mathf.Min(0f, bottom)) + value;
            }

            switch (_pivotVertical)
            {
                case  1f: SetHeightValue(GetHeightValueTop   ()); break;
                case -1f: SetHeightValue(GetHeightValueBottom()); break;
                default : SetHeightValue(GetHeightValueCentre()); break;
            }
        }

        private void TickSizeMatchingHorizontal()
        {
            if (_sizeVerticalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            sizeDelta.y = (Width / xL) - (_parent.Height / yR);
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingVertical()
        {
            if (_sizeHorizontalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;

            sizeDelta.x = (Height / yL) - (_parent.Width / xR);
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingMin()
        {
            if (   _sizeHorizontalType == SizeType.SHRINK 
                || _sizeVerticalType   == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            if (Width > Height)
            {
                sizeDelta.x = (Height / yL) - (_parent.Width / xR);
                _rectTransform.sizeDelta = sizeDelta;
                return;
            }

            sizeDelta.y = (Width / xL) - (_parent.Height / yR);
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeMatchingMax()
        {
            if (   _sizeHorizontalType == SizeType.SHRINK 
                || _sizeVerticalType   == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            if (Width < Height)
            {
                sizeDelta.x = (Height / yL) - (_parent.Width / xR);
                _rectTransform.sizeDelta = sizeDelta;
                return;
            }

            sizeDelta.y = (Width / xL) - (_parent.Height / yR);
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingHorizontal()
        {
            if (_sizeVerticalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            sizeDelta.y = Mathf.Max(-(_parent.Height / yR), (Width / xL) - (_parent.Width / xR));
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingVertical()
        {
            if (_sizeHorizontalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            sizeDelta.x = Mathf.Max(-(_parent.Width / xR), (Height / yL) - (_parent.Height / yR));
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingMin()
        {
            if (   _sizeHorizontalType == SizeType.SHRINK 
                || _sizeVerticalType   == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            float width  = (Width  / xL) - (_parent.Width  / xR);
            float height = (Height / yL) - (_parent.Height / yR);
            float min = Mathf.Min(width, height);

            sizeDelta.x = Mathf.Max(-(_parent.Width  / xR), min);
            sizeDelta.y = Mathf.Max(-(_parent.Height / yR), min);
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeDeltaMatchingMax()
        {
            if (   _sizeHorizontalType == SizeType.SHRINK 
                || _sizeVerticalType   == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            float width  = (Width  / xL) - (_parent.Width  / xR);
            float height = (Height / yL) - (_parent.Height / yR);
            float max = Mathf.Max(width, height);

            sizeDelta.x = max;
            sizeDelta.y = max;
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void TickSizeChainingNone()
        {
            _ratioWidth  = Width  / (Height != 0 ? Height : 1f);
            _ratioHeight = Height / (Width  != 0 ? Width  : 1f);
        }

        private void TickSizeChainingHorizontal()
        {
            if (_sizeVerticalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float xL = Scale.x != 0f ? Scale.x : 1f;
            float yR = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;

            float height = _ratioHeight * (Width / xL);
            sizeDelta.y = height - (_parent.Height / yR);
            _rectTransform.sizeDelta = sizeDelta;

            if (!GetReferenceSizeVertical(out Goo reference))
                return;

            float r = reference.RectTransform.rect.height != 0f 
                ? reference.RectTransform.rect.height
                : 0f;
            
            switch (_sizeVerticalValue.Type)
            {
                case ValueType.DELTA     : _sizeVerticalValue.Float = sizeDelta.y; break;
                case ValueType.PERCENTAGE: _sizeVerticalValue.Float = (height / r) * 100f; break;
                case ValueType.VALUE     : _sizeVerticalValue.Float = height; break;
            }
        }

        private void TickSizeChainingVertical()
        {
            if (_sizeHorizontalType == SizeType.SHRINK)
                return;

            Vector2 sizeDelta = _rectTransform.sizeDelta;
            float yL = Scale.y != 0f ? Scale.y : 1f;
            float xR = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;

            float width = _ratioWidth * (Height / yL);
            sizeDelta.x = width - (_parent.Width / xR);
            _rectTransform.sizeDelta = sizeDelta;

            if (!GetReferenceSizeHorizontal(out Goo reference))
                return;

            float r = reference.RectTransform.rect.width != 0f 
                ? reference.RectTransform.rect.width
                : 0f;
            
            switch (_sizeHorizontalValue.Type)
            {
                case ValueType.DELTA     : _sizeHorizontalValue.Float = sizeDelta.x; break;
                case ValueType.PERCENTAGE: _sizeHorizontalValue.Float = (width / r) * 100f; break;
                case ValueType.VALUE     : _sizeHorizontalValue.Float = width; break;
            }
        }

        private void SetWidthPercentage(float width)
        {
            if (!GetReferenceSizeHorizontal(out Goo reference))
                return;

            SetWidthValue((width / 100f) * reference.RectTransform.rect.width);
        }

        private void SetWidthValue(float width)
        {
            float reference = _parent.RectTransform.rect.width;
            Vector2 sizeDelta = _rectTransform.sizeDelta;

            sizeDelta.x = Mathf.Max(-reference, width - reference);
            if (float.IsInfinity(sizeDelta.x) || float.IsNaN((sizeDelta.x)))
                sizeDelta.x = 1f;
            
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void SetWidthDelta(float width)
        {
            float reference = _parent.RectTransform.rect.width;
            Vector2 sizeDelta = _rectTransform.sizeDelta;

            sizeDelta.x = Mathf.Max(-reference, width);
            if (float.IsInfinity(sizeDelta.x) || float.IsNaN((sizeDelta.x)))
                sizeDelta.x = 1f;
            
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void SetHeightPercentage(float height)
        {
            if (!GetReferenceSizeVertical(out Goo reference))
                return;

            SetHeightValue((height / 100f) * reference.RectTransform.rect.height);
        }

        private void SetHeightValue(float height)
        {
            float reference = _parent.RectTransform.rect.height;
            Vector2 sizeDelta = _rectTransform.sizeDelta;

            sizeDelta.y = Mathf.Max(-reference, height - reference);
            if (float.IsInfinity(sizeDelta.y) || float.IsNaN((sizeDelta.y)))
                sizeDelta.y = 1f;
            
            _rectTransform.sizeDelta = sizeDelta;
        }

        private void SetHeightDelta(float height)
        {
            float reference = _parent.RectTransform.rect.height;
            Vector2 sizeDelta = _rectTransform.sizeDelta;

            sizeDelta.y = Mathf.Max(-reference, height);
            if (float.IsInfinity(sizeDelta.y) || float.IsNaN((sizeDelta.y)))
                sizeDelta.y = 1f;
            
            _rectTransform.sizeDelta = sizeDelta;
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
            if (!DirtyPositionHorizontal)
                return;

            if (!GetReferencePositionHorizontal(out Goo reference))
                return;

            float x = 0f;

            switch (_positionHorizontalValue.Type)
            {
                case ValueType.VALUE      : x =  _positionHorizontalValue.Float; break;
                case ValueType.PERCENTAGE : x = (_positionHorizontalValue.Float / 100f) * reference.RectTransform.rect.width; break;
            }

            switch (_positionHorizontalAlignment)
            {
                case AlignmentHorizontal.LEFT  : x = -(reference.RectTransform.rect.width / 2f) + x; break;
                case AlignmentHorizontal.RIGHT : x =  (reference.RectTransform.rect.width / 2f) - x; break;
            }

            float s = _parent.Scale.x != 0f ? _parent.Scale.x : 1f;
            x -= _parent.PivotHorizontal * (_parent.RectTransform.rect.width / 2f);
            x -= (_parent.Centre - reference.Centre).x / s;

            _rectTransform.localPosition = new Vector3(x, _rectTransform.localPosition.y, _rectTransform.localPosition.z);
        }

        private void TickPositionVertical()
        {
            if (!DirtyPositionVertical)
                return;

            if (!GetReferencePositionVertical(out Goo reference))
                return;

            float y = 0f;

            switch (_positionVerticalValue.Type)
            {
                case ValueType.VALUE      : y =  _positionVerticalValue.Float; break;
                case ValueType.PERCENTAGE : y = (_positionVerticalValue.Float / 100f) * reference.RectTransform.rect.height; break;
            }

            switch (_positionVerticalAlignment)
            {
                case AlignmentVertical.BOTTOM: y = -(reference.RectTransform.rect.height / 2f) + y; break;
                case AlignmentVertical.TOP   : y =  (reference.RectTransform.rect.height / 2f) - y; break;
            }

            float s = _parent.Scale.y != 0f ? _parent.Scale.y : 1f;
            y -= _parent.PivotVertical * (_parent.RectTransform.rect.height / 2f);
            y -= (_parent.Centre - reference.Centre).y / s;

            _rectTransform.localPosition = new Vector3(_rectTransform.localPosition.x, y, _rectTransform.localPosition.z);
        }
        #endregion

        #region Constraint
        private void TickConstraintSize()
        {
            if (   !DirtySizeHorizontal
                && !DirtySizeVertical
                && !DirtyPositionHorizontal
                && !DirtyPositionVertical)
                return;

            if (    _sizeConstraintHorizontal != SizeConstraintHorizontal.NONE
                 && _sizeConstraintVertical   != SizeConstraintVertical  .NONE)
            {
                TickConstraintSizeBoth();
                return;
            }

            if ((DirtySizeHorizontal || DirtyPositionHorizontal) && _sizeConstraintHorizontal != SizeConstraintHorizontal.NONE)
                TickConstraintSizeHorizontal();

            if ((DirtySizeVertical || DirtyPositionVertical) && _sizeConstraintVertical != SizeConstraintVertical.NONE)
                TickConstraintSizeVertical();
        }

        private void TickConstraintSizeBoth()
        {
            if (   _sizeHorizontalType == SizeType.SHRINK
                || _sizeVerticalType   == SizeType.SHRINK)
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

            switch (_sizeConstraintHorizontal)
            {
                case SizeConstraintHorizontal.LEFT : scaleHorizontal = scaleLeft; break;
                case SizeConstraintHorizontal.RIGHT: scaleHorizontal = scaleRight; break;
            }

            switch (_sizeConstraintVertical)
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
            if (_sizeConstraintHorizontal == SizeConstraintHorizontal.NONE)
                return;

            if (_sizeHorizontalType == SizeType.SHRINK)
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

            switch (_sizeConstraintHorizontal)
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
            if (_sizeConstraintVertical == SizeConstraintVertical.NONE)
                return;

            if (_sizeVerticalType == SizeType.SHRINK)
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

            switch (_sizeConstraintVertical)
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
            if (   !DirtySizeHorizontal
                && !DirtySizeVertical
                && !DirtyPositionHorizontal
                && !DirtyPositionVertical)
                return;

            TickConstraintPositionHorizontal();
            TickConstraintPositionVertical  ();
        }

        private void TickConstraintPositionHorizontal()
        {
            if (_positionConstraintHorizontal == PositionConstraintHorizontal.NONE)
                return;

            if (_sizeHorizontalType == SizeType.SHRINK)
                return;

            if (!GetReferencePositionHorizontal(out Goo reference))
                return;

            Bounds bounds = GetBoundsRemote(reference);

            Vector3 GetConstraintLeft()
            { 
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
                _rectTransform.position += GetConstraintLeft();
            }

            void ConstrainPositionRight()
            {
                _rectTransform.position += GetConstraintRight();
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
                    _rectTransform.position += constraintRight;
                    _rectTransform.position += (GetConstraintLeft() / 2f);
                    return;
                }

                _rectTransform.position += constraintLeft;
                _rectTransform.position += (GetConstraintRight() / 2f);
            }

            switch (_positionConstraintHorizontal)
            {
                case PositionConstraintHorizontal.LEFT : ConstrainPositionLeft (); break;
                case PositionConstraintHorizontal.RIGHT: ConstrainPositionRight(); break;
                case PositionConstraintHorizontal.BOTH : ConstrainPositionBoth (); break;
            }
        }

        private void TickConstraintPositionVertical()
        {
            if (_positionConstraintVertical == PositionConstraintVertical.NONE) 
                return;

            if (_sizeVerticalType == SizeType.SHRINK)
                return;

            if (!GetReferencePositionVertical(out Goo reference))
                return;

            Bounds bounds = GetBoundsRemote(reference);

            Vector3 GetConstraintBottom()
            {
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
                _rectTransform.position += GetConstraintBottom();
            }

            void ConstrainPositionTop()
            {
                _rectTransform.position += GetConstraintTop();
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
                    _rectTransform.position += constraintTop;
                    _rectTransform.position += (GetConstraintBottom() / 2f);
                    return;
                }

                _rectTransform.position += constraintBottom;
                _rectTransform.position += (GetConstraintTop() / 2f);
            }

            switch (_positionConstraintVertical)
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
            if (Children.Count <= 0)
                return;

            bool tickHorizontal = DirtyLayoutHorizontal && !(_layoutHorizontalType == LayoutType.EXPAND && _layoutHorizontalMode == LayoutMode.BOUNDS);
            bool tickVertical   = DirtyLayoutVertical   && !(_layoutVerticalType   == LayoutType.EXPAND && _layoutVerticalMode   == LayoutMode.BOUNDS);

            if (tickHorizontal) TickLayoutHorizontal();
            if (tickVertical  ) TickLayoutVertical  ();
        }

        private void ReTickLayout()
        {
            bool tickHorizontal = DirtyLayoutHorizontal && (_layoutHorizontalType == LayoutType.EXPAND && _layoutHorizontalMode == LayoutMode.BOUNDS);
            bool tickVertical   = DirtyLayoutVertical   && (_layoutVerticalType   == LayoutType.EXPAND && _layoutVerticalMode   == LayoutMode.BOUNDS);

            if (!tickHorizontal && !tickVertical)
                return;

            if (tickHorizontal) TickLayoutHorizontal();
            if (tickVertical  ) TickLayoutVertical  ();

            TickChildren();
        }

        private void TickLayoutHorizontal()
        {
            if (!DirtyLayoutHorizontal)
                return;

            switch (_layoutHorizontalType)
            {
                case LayoutType.NONE  : break;
                case LayoutType.SHRINK: TickLayoutHorizontalShrink(); break;
                case LayoutType.EXPAND: TickLayoutHorizontalExpand(); break;
            }
        }

        private void TickLayoutHorizontalShrink()
        {
            if (Children.Count <= 0)
                return;
            
            int countPadding = _layoutHorizontalPadEdges 
                ? Children.Count + 1 
                : Children.Count - 1;
            
            float widthPadding;
            switch (_layoutHorizontalPadding.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (_layoutHorizontalPadding.Float / 100f) * Width; break;
                case ValueType.VALUE     : widthPadding =  _layoutHorizontalPadding.Float * Scale.x;       break;
                default                  : widthPadding =  _layoutHorizontalPadding.Float * Scale.x;       break;
            }
            widthPadding = Mathf.Min(widthPadding, Width / countPadding);
            
            float offset = _layoutHorizontalPadEdges
                ? widthPadding
                : 0f;
            
            float widthChild = Mathf.Max(0, (Width - (widthPadding * countPadding)) / Children.Count);
            
            for (int i = 0; i < Children.Count; i++)
            {
                Goo child = Children[i];

                float r = Width != 0 ? Width : 1f;

                float s = widthChild;
                s = (s / r) * 100f;

                child.SizeTypeHorizontal   = SizeType.EXPAND;
                child.SizeHorizontal.Type  = ValueType.PERCENTAGE;
                child.SizeHorizontal.Float = s;

                float x = offset + (widthChild / 2f);
                x += child.PivotHorizontal * (child.Width / 2f);
                x = ((-(Width / 2f) + x) / r) * 100f;
            
                child.PositionAlignmentHorizontal = AlignmentHorizontal.CENTRE;
                child.PositionHorizontal.Type     = ValueType.PERCENTAGE;
                child.PositionHorizontal.Float    = x;
            
                offset += widthChild + widthPadding;
            }
        }

        private void TickLayoutHorizontalExpand()
        {
            switch (_layoutHorizontalMode)
            {
                case LayoutMode.BOUNDS: TickLayoutHorizontalExpandBounds(); break;
                case LayoutMode.PIVOT : TickLayoutHorizontalExpandPivot (); break;
            }
        }

        private void TickLayoutHorizontalExpandPivot()
        {
            Goo reference = this;
            if (_sizeHorizontalType == SizeType.SHRINK && !GetReferenceSizeHorizontal(out reference))
                return;
                
            float widthPadding;
            switch (_layoutHorizontalPadding.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (_layoutHorizontalPadding.Float / 100f) * reference.Width; break;
                case ValueType.VALUE     : widthPadding =  _layoutHorizontalPadding.Float * reference.Scale.x;       break;
                default                  : widthPadding =  _layoutHorizontalPadding.Float * reference.Scale.x;       break;
            }

            float s = reference.Scale.x != 0 ? reference.Scale.x : 1f;

            void TickLayoutHorizontalExpandCentre()
            {
                if (_layoutHorizontalEquidistant)
                {
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    widthPadding = reference.Width / count;
                }

                float offset = 0f;
                float[] positions = new float[Children.Count];

                // find relative positions
                for (int i = 0; i < Children.Count; i++)
                {
                    positions[i] = offset;
                    offset += widthPadding;
                }

                float width = positions[^1];
                    
                // using total width, set position with relative position + total width offset
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float x = positions[i] - (width / 2f);

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.CENTRE;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = x / s;
                }
            }

            void TickLayoutHorizontalExpandLeft()
            {
                float offset = _layoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                if (_layoutHorizontalEquidistant)
                {
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    widthPadding = reference.Width / count;

                    offset = _layoutHorizontalPadEdges
                        ? widthPadding / 2f
                        : 0f;
                }

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.LEFT;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = offset / s;

                    offset += widthPadding;
                }
            }

            void TickLayoutHorizontalExpandRight()
            {
                float offset = _layoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                if (_layoutHorizontalEquidistant)
                {
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    widthPadding = reference.Width / count;

                    offset = _layoutHorizontalPadEdges
                        ? widthPadding / 2f
                        : 0f;
                }

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.RIGHT;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = offset / s;

                    offset += widthPadding;
                }
            }

            switch (_layoutHorizontalAlignment)
            {
                case AlignmentHorizontal.CENTRE: TickLayoutHorizontalExpandCentre(); break;
                case AlignmentHorizontal.LEFT  : TickLayoutHorizontalExpandLeft  (); break;
                case AlignmentHorizontal.RIGHT : TickLayoutHorizontalExpandRight (); break;
            }
        }

        private void TickLayoutHorizontalExpandBounds()
        {
            Goo reference = this;
            if (_sizeHorizontalType == SizeType.SHRINK && !GetReferenceSizeHorizontal(out reference))
                return;

            float widthPadding;
            switch (_layoutHorizontalPadding.Type)
            {
                case ValueType.PERCENTAGE: widthPadding = (_layoutHorizontalPadding.Float / 100f) * reference.Width; break;
                case ValueType.VALUE     : widthPadding =  _layoutHorizontalPadding.Float * reference.Scale.x;       break;
                default                  : widthPadding =  _layoutHorizontalPadding.Float * reference.Scale.x;       break;
            }

            float s = reference.Scale.x != 0 ? reference.Scale.x : 1f;

            void TickLayoutHorizontalExpandCentre()
            {
                float offset = 0f;

                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutHorizontalEquidistant)
                {
                    float width = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        width += Mathf.Abs(bounds[i].HorizontalMax - bounds[i].HorizontalMin);

                    width = Mathf.Max(0f, reference.Width - width);
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    widthPadding = width / count;
                }

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Rightward ? 1f : -1f;

                    float width = Mathf.Abs(bound.HorizontalMax - bound.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.CENTRE;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = centre / s;

                    offset += width + widthPadding;
                }

                offset -= widthPadding;
                for (int i = 0; i < Children.Count; i++)
                {
                    Children[i].PositionHorizontal.Float -= ((offset / 2f) / s);
                }
            }

            void TickLayoutHorizontalExpandLeft()
            {
                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutHorizontalEquidistant)
                {
                    float width = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        width += Mathf.Abs(bounds[i].HorizontalMax - bounds[i].HorizontalMin);

                    width = Mathf.Max(0f, reference.Width - width);
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    widthPadding = width / count;
                }

                float offset = _layoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Rightward ? 1f : -1f;

                    float width = Mathf.Abs(bound.HorizontalMax - bound.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.LEFT;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = centre / s;

                    offset += width + widthPadding;
                }
            }

            void TickLayoutHorizontalExpandRight()
            {
                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutHorizontalEquidistant)
                {
                    float width = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        width += Mathf.Abs(bounds[i].HorizontalMax - bounds[i].HorizontalMin);

                    width = Mathf.Max(0f, reference.Width - width);
                    int count = _layoutHorizontalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    widthPadding = width / count;
                }

                float offset = _layoutHorizontalPadEdges
                ? widthPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Upward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Upward);

                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Leftward ? 1f : -1f;

                    float width = Mathf.Abs(bound.HorizontalMax - bound.HorizontalMin);
                    float centre = offset + (width / 2f) + (sign * difference.magnitude);

                    child.PositionAlignmentHorizontal = AlignmentHorizontal.RIGHT;
                    child.PositionHorizontal.Type     = ValueType.VALUE;
                    child.PositionHorizontal.Float    = centre / s;

                    offset += width + widthPadding;
                }
            }


            switch (_layoutHorizontalAlignment)
            {
                case AlignmentHorizontal.CENTRE: TickLayoutHorizontalExpandCentre(); break;
                case AlignmentHorizontal.LEFT  : TickLayoutHorizontalExpandLeft  (); break;
                case AlignmentHorizontal.RIGHT : TickLayoutHorizontalExpandRight (); break;
            }
        }

        private void TickLayoutVertical()
        {
            if (!DirtyLayoutVertical)
                return;

            switch (_layoutVerticalType)
            {
                case LayoutType.NONE  : break;
                case LayoutType.SHRINK: TickLayoutVerticalShrink(); break;
                case LayoutType.EXPAND: TickLayoutVerticalExpand(); break;
            }
        }

        private void TickLayoutVerticalShrink()
        {
            if (Children.Count <= 0)
                return;
            
            int countPadding = _layoutVerticalPadEdges 
                ? Children.Count + 1 
                : Children.Count - 1;
            
            float heightPadding;
            switch (_layoutVerticalPadding.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (_layoutVerticalPadding.Float / 100f) * Height; break;
                case ValueType.VALUE     : heightPadding =  _layoutVerticalPadding.Float * Scale.y;        break;
                default                  : heightPadding =  _layoutVerticalPadding.Float * Scale.y;        break;
            }
            heightPadding = Mathf.Min(heightPadding, Height / countPadding);
            
            float offset = _layoutVerticalPadEdges
                ? heightPadding
                : 0f;
            
            float heightChild = Mathf.Max(0, (Height - (heightPadding * countPadding)) / Children.Count);
            
            for (int i = 1; i <= Children.Count; i++)
            {
                Goo child = Children[^i];
            
                float r = Height != 0 ? Height : 1f;

                float s = heightChild;
                s = (s / r) * 100f;

                child.SizeTypeVertical   = SizeType.EXPAND;
                child.SizeVertical.Type  = ValueType.PERCENTAGE;
                child.SizeVertical.Float = s;

                float y = offset + (heightChild / 2f);
                y += child.PivotVertical * (child.Height / 2f);
                y = ((-(Height / 2f) + y) / r) * 100f;
            
                child.PositionAlignmentVertical = AlignmentVertical.CENTRE;
                child.PositionVertical.Type     = ValueType.PERCENTAGE;
                child.PositionVertical.Float    = y;
            
                offset += heightChild + heightPadding;
            }
        }

        private void TickLayoutVerticalExpand()
        {
            switch (_layoutVerticalMode)
            {
                case LayoutMode.BOUNDS: TickLayoutVerticalExpandBounds(); break;
                case LayoutMode.PIVOT : TickLayoutVerticalExpandPivot (); break;
            }
        }

        private void TickLayoutVerticalExpandPivot()
        {
            Goo reference = this;
            if (_sizeVerticalType == SizeType.SHRINK && !GetReferenceSizeVertical(out reference))
                return;

            float heightPadding;
            switch (_layoutVerticalPadding.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (_layoutVerticalPadding.Float / 100f) * reference.Height; break;
                case ValueType.VALUE     : heightPadding =  _layoutVerticalPadding.Float * reference.Scale.y;       break;
                default                  : heightPadding =  _layoutVerticalPadding.Float * reference.Scale.y;       break;
            }

            float s = reference.Scale.y != 0 ? reference.Scale.y : 1f;
            
            void TickLayoutVerticalExpandCentre()
            {
                if (_layoutVerticalEquidistant)
                {
                    int count = _layoutVerticalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    heightPadding = reference.Height / count;
                }

                float offset = 0f;
                float[] positions = new float[Children.Count];
            
                // find relative positions
                for (int i = 0; i < Children.Count; i++)
                {
                    positions[i] = offset;
                    offset += heightPadding;
                }
            
                float height = positions[^1];
            
                // using total height, set position with relative position + total height offset
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    float y = -positions[i] + (height / 2f);

                    child.PositionAlignmentVertical = AlignmentVertical.CENTRE;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = y / s;
                }
            }
            
            void TickLayoutVerticalExpandBottom()
            {
                float offset = _layoutVerticalPadEdges
                ? heightPadding
                : 0f;

                if (_layoutVerticalEquidistant)
                {
                    int count = _layoutVerticalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    heightPadding = reference.Height / count;

                    offset = _layoutVerticalPadEdges
                        ? heightPadding / 2f
                        : 0f;
                }
            
                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    child.PositionAlignmentVertical = AlignmentVertical.BOTTOM;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = offset / s;
            
                    offset += heightPadding;
                }
            }
            
            void TickLayoutVerticalExpandTop()
            {
                float offset = _layoutVerticalPadEdges
                ? heightPadding
                : 0f;

                if (_layoutVerticalEquidistant)
                {
                    int count = _layoutVerticalPadEdges
                        ? Children.Count
                        : Mathf.Max(Children.Count - 1, 1);

                    heightPadding = reference.Height / count;

                    offset = _layoutVerticalPadEdges
                        ? heightPadding / 2f
                        : 0f;
                }

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];

                    child.PositionAlignmentVertical = AlignmentVertical.TOP;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = offset / s;
            
                    offset += heightPadding;
                }
            }
            
            switch (_layoutVerticalAlignment)
            {
                case AlignmentVertical.CENTRE: TickLayoutVerticalExpandCentre(); break;
                case AlignmentVertical.TOP   : TickLayoutVerticalExpandTop   (); break;
                case AlignmentVertical.BOTTOM: TickLayoutVerticalExpandBottom(); break;
            }
        }
        
        private void TickLayoutVerticalExpandBounds()
        {
            Goo reference = this;
            if (_sizeVerticalType == SizeType.SHRINK && !GetReferenceSizeVertical(out reference))
                return;

            float heightPadding;
            switch (_layoutVerticalPadding.Type)
            {
                case ValueType.PERCENTAGE: heightPadding = (_layoutVerticalPadding.Float / 100f) * reference.Height; break;
                case ValueType.VALUE     : heightPadding =  _layoutVerticalPadding.Float * reference.Scale.y;       break;
                default                  : heightPadding =  _layoutVerticalPadding.Float * reference.Scale.y;       break;
            }

            float s = reference.Scale.y != 0 ? reference.Scale.y : 1f;

            void TickLayoutVerticalExpandCentre()
            {
                float offset = 0f;

                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutVerticalEquidistant)
                {
                    float height = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        height += Mathf.Abs(bounds[i].VerticalMax - bounds[i].VerticalMin);

                    height = Mathf.Max(0f, reference.Height - height);
                    int count = _layoutVerticalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    heightPadding = height / count;
                }

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);

                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Downward ? 1f : -1f;

                    float height = Mathf.Abs(bound.VerticalMax - bound.VerticalMin);
                    float centre = offset - (height / 2f) - (sign * difference.magnitude);

                    child.PositionAlignmentVertical = AlignmentVertical.CENTRE;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = centre / s;

                    offset -= height + heightPadding;
                }

                offset += heightPadding;
                for (int i = 0; i < Children.Count; i++)
                {
                    Children[i].PositionVertical.Float += ((Mathf.Abs(offset) / 2f) / s);
                }
            }

            void TickLayoutVerticalExpandBottom()
            {
                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutVerticalEquidistant)
                {
                    float height = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        height += Mathf.Abs(bounds[i].VerticalMax - bounds[i].VerticalMin);

                    height = Mathf.Max(0f, reference.Height - height);
                    int count = _layoutVerticalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    heightPadding = height / count;
                }

                float offset = _layoutVerticalPadEdges
                ? heightPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);
                    
                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Upward ? 1f : -1f;

                    float height = Mathf.Abs(bound.VerticalMax - bound.VerticalMin);
                    float centre = offset + (height / 2f) + (sign * difference.magnitude);

                    child.PositionAlignmentVertical = AlignmentVertical.BOTTOM;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = centre / s;

                    offset += height + heightPadding;
                }
            }

            void TickLayoutVerticalExpandTop()
            {
                Bounds[] bounds = new Bounds[Children.Count];
                for (int i = 0; i < Children.Count; i++)
                    bounds[i] = Children[i].GetBoundsRemote(this);

                if (_layoutVerticalEquidistant)
                {
                    float height = 0f;
                    for (int i = 0; i < bounds.Length; i++)
                        height += Mathf.Abs(bounds[i].VerticalMax - bounds[i].VerticalMin);

                    height = Mathf.Max(0f, reference.Height - height);
                    int count = _layoutVerticalPadEdges
                        ? Children.Count + 1
                        : Mathf.Max(Children.Count - 1, 1);
                    heightPadding = height / count;
                }

                float offset = _layoutVerticalPadEdges
                ? heightPadding
                : 0f;

                for (int i = 0; i < Children.Count; i++)
                {
                    Goo child = Children[i];
                    Bounds bound = bounds[i];

                    Vector3 projectedPivot  = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Pivot , Forward), Rightward);
                    Vector3 projectedCentre = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(child.Centre, Forward), Rightward);

                    Vector3 difference = projectedPivot - projectedCentre;
                    float sign = difference.normalized == Downward ? 1f : -1f;

                    float height = Mathf.Abs(bound.VerticalMax - bound.VerticalMin);
                    float centre = offset + (height / 2f) + (sign * difference.magnitude);

                    child.PositionAlignmentVertical = AlignmentVertical.TOP;
                    child.PositionVertical.Type     = ValueType.VALUE;
                    child.PositionVertical.Float    = centre / s;

                    offset += height + heightPadding;
                }
            }


            switch (_layoutVerticalAlignment)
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
            //Bounds bounds;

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

            //bounds.HorizontalMin = -GetBound(remote.Upward   , remote.Leftward );
            //bounds.HorizontalMax =  GetBound(remote.Upward   , remote.Rightward);
            //bounds.VerticalMin   = -GetBound(remote.Rightward, remote.Downward );
            //bounds.VerticalMax   =  GetBound(remote.Rightward, remote.Upward   );

            //Vector3 tl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMax);
            //Vector3 tr =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMax);
            //Vector3 br =  goo.Pivot + (goo.Rightward * bounds.HorizontalMax) + (goo.Upward * bounds.VerticalMin);
            //Vector3 bl =  goo.Pivot + (goo.Rightward * bounds.HorizontalMin) + (goo.Upward * bounds.VerticalMin);
            //Debug.DrawLine(tl, tr, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(tr, br, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(br, bl, Color.yellow, Time.deltaTime);
            //Debug.DrawLine(bl, tl, Color.yellow, Time.deltaTime);

            return new Bounds()
            { 
                HorizontalMin = -GetBound(remote.Upward   , remote.Leftward ),
                HorizontalMax =  GetBound(remote.Upward   , remote.Rightward),
                VerticalMin   = -GetBound(remote.Rightward, remote.Downward ),
                VerticalMax   =  GetBound(remote.Rightward, remote.Upward   )
            };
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

        public bool InBounds(Goo goo, float tolerance = 0f)
        {
            Bounds bounds = GetBoundsLocal(goo);

            return (Height / 2f) + tolerance >= bounds.VerticalMax
               &&  (Width  / 2f) + tolerance >= bounds.HorizontalMax
               && -(Height / 2f) - tolerance <= bounds.VerticalMin
               && -(Width  / 2f) - tolerance <= bounds.HorizontalMin;
        }

        public bool InBounds(Vector3 position, float tolerance = 0f)
        {
            Vector3 projected           = Vector3.ProjectOnPlane(position - Centre, Forward  );
            Vector3 projectedHorizontal = Vector3.ProjectOnPlane(projected        , Upward   );
            Vector3 projectedVertical   = Vector3.ProjectOnPlane(projected        , Rightward);

            float x = (Vector3.Angle(projectedHorizontal, Rightward) <= 90 ? 1f : -1f) * projectedHorizontal.magnitude;
            float y = (Vector3.Angle(projectedVertical  , Upward   ) <= 90 ? 1f : -1f) * projectedVertical  .magnitude;
            
            return (Height / 2f) + tolerance >= y
               &&  (Width  / 2f) + tolerance >= x
               && -(Height / 2f) - tolerance <= y
               && -(Width  / 2f) - tolerance <= x;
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
            if (!BoxCollider)
                return;

            BoxCollider.center = _rectTransform.worldToLocalMatrix * (Centre - Pivot);
            BoxCollider.size = new Vector3(_rectTransform.rect.size.x, _rectTransform.rect.size.y, BoxCollider.size.z);
        }

        private void TickBoxCollider2D()
        {
            if (!BoxCollider2D)
                return;
            
            BoxCollider2D.offset = _rectTransform.worldToLocalMatrix * (Centre - Pivot);
            BoxCollider2D.size = _rectTransform.rect.size;
        }
        #endregion

        #region Utilities
        public Vector2 Difference(Vector3 position)
        {
            Vector3 projected           = Vector3.ProjectOnPlane(position - Pivot , Forward  );
            Vector3 projectedHorizontal = Vector3.ProjectOnPlane(projected        , Upward   );
            Vector3 projectedVertical   = Vector3.ProjectOnPlane(projected        , Rightward);

            float x = (Vector3.Angle(projectedHorizontal, Rightward) <= 90 ? 1f : -1f) * projectedHorizontal.magnitude;
            float y = (Vector3.Angle(projectedVertical  , Upward   ) <= 90 ? 1f : -1f) * projectedVertical  .magnitude;

            return new Vector2(x, y);
        }

        public Vector2 Nomalize(Vector3 position)
        {
            Vector3 projected           = Vector3.ProjectOnPlane(position - Centre, Forward  );
            Vector3 projectedHorizontal = Vector3.ProjectOnPlane(projected        , Upward   );
            Vector3 projectedVertical   = Vector3.ProjectOnPlane(projected        , Rightward);

            float x = (Vector3.Angle(projectedHorizontal, Rightward) <= 90 ? 1f : -1f) * projectedHorizontal.magnitude;
            float y = (Vector3.Angle(projectedVertical  , Upward   ) <= 90 ? 1f : -1f) * projectedVertical  .magnitude;

            return new Vector2(Mathf.InverseLerp(-Width  / 2f, Width  / 2f, x),
                               Mathf.InverseLerp(-Height / 2f, Height / 2f, y));
        }
        #endregion
    }
}