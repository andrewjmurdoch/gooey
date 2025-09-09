#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Gooey
{
    public partial class EditorGoo : Editor
    {
        private VisualElement _root = null;
        private VisualElement _inspector = null;
        private VisualElement _inspectorParentless = null;

        private const string TOGGLE_BUTTON_PRESSED = "toggle-button-pressed";
        private const string FOLDOUT_OUT           = "foldout-out";
        private const string FOLDOUT_IN            = "foldout-in";
        private const string CHAIN_ENABLED         = "chain-enabled";
        private const string CHAIN_DISABLED        = "chain-disabled";

        private struct FloatFieldDraggable
        {
            public Label Label;
            public FloatField FloatField;
            public FieldMouseDragger<float> FieldMouseDragger;

            public FloatFieldDraggable(Goo goo, FloatField floatField, Label label)
            {
                Label = label;
                FloatField = floatField;
                FloatField.RegisterValueChangedCallback((ChangeEvent<float> changeEvent) =>
                {
                    goo.Dirty = true;
                });

                FieldMouseDragger = new FieldMouseDragger<float>(FloatField);

                Disable();
                Enable ();
            }

            public void Enable()
            {
                FloatField.SetEnabled(true);
                FieldMouseDragger.SetDragZone(Label);
                Label.AddToClassList(BaseField<float>.labelDraggerVariantUssClassName);
            }

            public void Disable()
            {
                FloatField.SetEnabled(false);
                FieldMouseDragger.SetDragZone(null);
                Label.RemoveFromClassList(BaseField<float>.labelDraggerVariantUssClassName);
            }
        }

        private FloatFieldDraggable _floatFieldDraggablePivotHorizontal;
        private Slider _sliderPivotHorizontal = null;
        private FloatFieldDraggable _floatFieldDraggablePivotVertical;
        private Slider _sliderPivotVertical = null;

        private Button _buttonPositionAlignmentHorizontalLeft       = null;
        private Button _buttonPositionAlignmentHorizontalCentre     = null;
        private Button _buttonPositionAlignmentHorizontalRight      = null;
        private Button _buttonPositionAlignmentVerticalTop          = null;
        private Button _buttonPositionAlignmentVerticalCentre       = null;
        private Button _buttonPositionAlignmentVerticalBottom       = null;

        private FloatFieldDraggable _floatFieldDraggablePositionHorizontal;
        private Button _buttonPositionHorizontalTypeValue           = null;
        private Button _buttonPositionHorizontalTypePercentage      = null;

        private FloatFieldDraggable _floatFieldDraggablePositionVertical;
        private Button _buttonPositionVerticalTypeValue             = null;
        private Button _buttonPositionVerticalTypePercentage        = null;

        private Button _buttonSizeTypeHorizontalExpand              = null;
        private Button _buttonSizeTypeHorizontalShrink              = null;
        private Button _buttonSizeTypeVerticalExpand                = null;
        private Button _buttonSizeTypeVerticalShrink                = null;

        private FloatFieldDraggable _floatFieldDraggableSizeHorizontal;
        private Button _buttonSizeHorizontalTypeValue               = null;
        private Button _buttonSizeHorizontalTypePercentage          = null;
        private Button _buttonSizeHorizontalTypeDelta               = null;
        private Button _buttonSizeHorizontalChain                   = null;

        private FloatFieldDraggable _floatFieldDraggableSizeVertical;
        private Button _buttonSizeVerticalTypeValue                 = null;
        private Button _buttonSizeVerticalTypePercentage            = null;
        private Button _buttonSizeVerticalTypeDelta                 = null;
        private Button _buttonSizeVerticalChain                     = null;

        private Button _buttonSizeMatchingTotalHorizontal           = null;
        private Button _buttonSizeMatchingTotalVertical             = null;
        private Button _buttonSizeMatchingTotalMinimum              = null;
        private Button _buttonSizeMatchingTotalMaximum              = null;
        private Button _buttonSizeMatchingDeltaHorizontal           = null;
        private Button _buttonSizeMatchingDeltaVertical             = null;
        private Button _buttonSizeMatchingDeltaMinimum              = null;
        private Button _buttonSizeMatchingDeltaMaximum              = null;

        private Button _buttonConstraintsPositionHorizontalLeft     = null;
        private Button _buttonConstraintsPositionHorizontalBoth     = null;
        private Button _buttonConstraintsPositionHorizontalRight    = null;
        private Button _buttonConstraintsPositionVerticalTop        = null;
        private Button _buttonConstraintsPositionVerticalBoth       = null;
        private Button _buttonConstraintsPositionVerticalBottom     = null;
        private Button _buttonConstraintsSizeHorizontalLeft         = null;
        private Button _buttonConstraintsSizeHorizontalBoth         = null;
        private Button _buttonConstraintsSizeHorizontalRight        = null;
        private Button _buttonConstraintsSizeVerticalTop            = null;
        private Button _buttonConstraintsSizeVerticalBoth           = null;
        private Button _buttonConstraintsSizeVerticalBottom         = null;

        private Button _buttonLayoutTypeHorizontalExpand            = null;
        private Button _buttonLayoutTypeHorizontalShrink            = null;
        private Button _buttonLayoutTypeVerticalExpand              = null;
        private Button _buttonLayoutTypeVerticalShrink              = null;
        private Button _buttonLayoutAlignmentHorizontalLeft         = null;
        private Button _buttonLayoutAlignmentHorizontalCentre       = null;
        private Button _buttonLayoutAlignmentHorizontalRight        = null;
        private Button _buttonLayoutAlignmentVerticalTop            = null;
        private Button _buttonLayoutAlignmentVerticalCentre         = null;
        private Button _buttonLayoutAlignmentVerticalBottom         = null;

        private FloatFieldDraggable _floatFieldDraggableLayoutPaddingHorizontal;
        private Button _buttonLayoutPaddingHorizontalTypeValue      = null;
        private Button _buttonLayoutPaddingHorizontalTypePercentage = null;
        private Button _buttonLayoutPaddingHorizontalEdges          = null;

        private FloatFieldDraggable _floatFieldDraggableLayoutPaddingVertical;
        private Button _buttonLayoutPaddingVerticalTypeValue        = null;
        private Button _buttonLayoutPaddingVerticalTypePercentage   = null;
        private Button _buttonLayoutPaddingVerticalEdges            = null;
                                                                    
        private Button _buttonLayoutModeHorizontalBounds            = null;
        private Button _buttonLayoutModeHorizontalPivot             = null;
        private Button _buttonLayoutModeVerticalBounds              = null;
        private Button _buttonLayoutModeVerticalPivot               = null;

        private float _ratioXY = 1f;
        private float _ratioXZ = 1f;
        private float _ratioYX = 1f;
        private float _ratioYZ = 1f;
        private float _ratioZX = 1f;
        private float _ratioZY = 1f;

        public override VisualElement CreateInspectorGUI()
        {
            _root = new VisualElement();

            _inspectorParentless = CreateInspectorParentless();
            _inspector = CreateInspector();

            _root.Add(_inspectorParentless);
            _root.Add(_inspector);

            Goo goo = target as Goo;
            if (goo.Parent != null)
            {
                _inspector.style.display = DisplayStyle.Flex;
            }
            else
            {
                _inspector.style.display = DisplayStyle.None;
            }

            return _root;
        }

        private VisualElement CreateInspector()
        {
            Goo goo = target as Goo;
            VisualElement root = new VisualElement();

            VisualTreeAsset inspectorDefault = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.veryevildemons.gooey/Editor/Resources/goo.uxml");
            inspectorDefault.CloneTree(root);

            //CreateInspectorFoldout(root, "Transform"   , goo.Inspector.FoldoutTransform   , () => {  goo.Inspector.FoldoutTransform    = ! goo.Inspector.FoldoutTransform;   });
            CreateInspectorFoldout(root, "Pivot"       , goo.Inspector.FoldoutPivot       , () => {  goo.Inspector.FoldoutPivot        = ! goo.Inspector.FoldoutPivot;       });
            CreateInspectorFoldout(root, "Position"    , goo.Inspector.FoldoutPosition    , () => {  goo.Inspector.FoldoutPosition     = ! goo.Inspector.FoldoutPosition;    });
            CreateInspectorFoldout(root, "Size"        , goo.Inspector.FoldoutSize        , () => {  goo.Inspector.FoldoutSize         = ! goo.Inspector.FoldoutSize;        });
            CreateInspectorFoldout(root, "SizeMatching", goo.Inspector.FoldoutSizeMatching, () => {  goo.Inspector.FoldoutSizeMatching = ! goo.Inspector.FoldoutSizeMatching;});
            CreateInspectorFoldout(root, "Constraints" , goo.Inspector.FoldoutConstraints , () => {  goo.Inspector.FoldoutConstraints  = ! goo.Inspector.FoldoutConstraints; });
            CreateInspectorFoldout(root, "Layout"      , goo.Inspector.FoldoutLayout      , () => {  goo.Inspector.FoldoutLayout       = ! goo.Inspector.FoldoutLayout;      });

            //CreateDefaultInspectorFoldout     (root);
            //CreateInspectorTransform          (goo, root);
            CreateInspectorPivot              (goo, root);
            CreateInspectorPositionAlignment  (goo, root);
            CreateInspectorPosition           (goo, root);
            CreateInspectorPositionConstraints(goo, root);
            CreateInspectorSizeType           (goo, root);
            CreateInspectorSize               (goo, root);
            CreateInspectorSizeConstraints    (goo, root);
            CreateInspectorSizeMatching       (goo, root);
            CreateInspectorLayoutType         (goo, root);
            CreateInspectorLayoutAlignment    (goo, root);
            CreateInspectorLayoutPadding      (goo, root);
            CreateInspectorLayoutMode         (goo, root);

            Validate();

            return root;
        }

        private VisualElement CreateInspectorParentless()
        {
            Goo goo = target as Goo;
            VisualElement root = new VisualElement();

            VisualTreeAsset inspectorParentless = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.veryevildemons.gooey/Editor/Resources/gooParentless.uxml");

            inspectorParentless.CloneTree(root);

            Button buttonAddChildGoo = root.Q<Button>("ButtonAddChildGoo");
            buttonAddChildGoo.clicked += () =>
            {
                GameObject gameObjectChild = new GameObject("Goo");
                gameObjectChild.transform.SetParent(goo.RectTransform);

                Goo child = gameObjectChild.AddComponent<Goo>();
                child.RectTransform.localPosition = Vector3.zero;
                child.RectTransform.localScale    = Vector3.one;
                child.RectTransform.rotation      = goo.Rotation;
                Selection.activeGameObject = gameObjectChild;

                if (!Application.isPlaying)
                    EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            };

            return root;
        }

        private void OnValidate()
        {
            Validate();
        }

        private void Validate()
        {
            if (_sliderPivotHorizontal == null)
                return;

            void EnableAll()
            {
                _floatFieldDraggablePivotHorizontal          .Enable();
                _sliderPivotHorizontal                       .SetEnabled(true);
                _floatFieldDraggablePivotVertical            .Enable();
                _sliderPivotVertical                         .SetEnabled(true);
                
                _buttonPositionAlignmentHorizontalLeft       .SetEnabled(true);
                _buttonPositionAlignmentHorizontalCentre     .SetEnabled(true);
                _buttonPositionAlignmentHorizontalRight      .SetEnabled(true);
                _buttonPositionAlignmentVerticalTop          .SetEnabled(true);
                _buttonPositionAlignmentVerticalCentre       .SetEnabled(true);
                _buttonPositionAlignmentVerticalBottom       .SetEnabled(true);
                
                _floatFieldDraggablePositionHorizontal       .Enable();
                _buttonPositionHorizontalTypeValue           .SetEnabled(true);
                _buttonPositionHorizontalTypePercentage      .SetEnabled(true);
                
                _floatFieldDraggablePositionVertical         .Enable();
                _buttonPositionVerticalTypeValue             .SetEnabled(true);
                _buttonPositionVerticalTypePercentage        .SetEnabled(true);
                
                _buttonSizeTypeHorizontalExpand              .SetEnabled(true);
                _buttonSizeTypeHorizontalShrink              .SetEnabled(true);
                _buttonSizeTypeVerticalExpand                .SetEnabled(true);
                _buttonSizeTypeVerticalShrink                .SetEnabled(true);
                _floatFieldDraggableSizeHorizontal           .Enable();
                _buttonSizeHorizontalTypeValue               .SetEnabled(true);
                _buttonSizeHorizontalTypePercentage          .SetEnabled(true);
                _buttonSizeHorizontalTypeDelta               .SetEnabled(true);
                _buttonSizeHorizontalChain                   .SetEnabled(true);
                _floatFieldDraggableSizeVertical             .Enable();
                _buttonSizeVerticalTypeValue                 .SetEnabled(true);
                _buttonSizeVerticalTypePercentage            .SetEnabled(true);
                _buttonSizeVerticalTypeDelta                 .SetEnabled(true);
                _buttonSizeVerticalChain                     .SetEnabled(true);
                _buttonSizeMatchingTotalHorizontal           .SetEnabled(true);
                _buttonSizeMatchingTotalVertical             .SetEnabled(true);
                _buttonSizeMatchingTotalMinimum              .SetEnabled(true);
                _buttonSizeMatchingTotalMaximum              .SetEnabled(true);
                _buttonSizeMatchingDeltaHorizontal           .SetEnabled(true);
                _buttonSizeMatchingDeltaVertical             .SetEnabled(true);
                _buttonSizeMatchingDeltaMinimum              .SetEnabled(true);
                _buttonSizeMatchingDeltaMaximum              .SetEnabled(true);
                
                _buttonConstraintsPositionHorizontalLeft     .SetEnabled(true);
                _buttonConstraintsPositionHorizontalBoth     .SetEnabled(true);
                _buttonConstraintsPositionHorizontalRight    .SetEnabled(true);
                _buttonConstraintsPositionVerticalTop        .SetEnabled(true);
                _buttonConstraintsPositionVerticalBoth       .SetEnabled(true);
                _buttonConstraintsPositionVerticalBottom     .SetEnabled(true);
                _buttonConstraintsSizeHorizontalLeft         .SetEnabled(true);
                _buttonConstraintsSizeHorizontalBoth         .SetEnabled(true);
                _buttonConstraintsSizeHorizontalRight        .SetEnabled(true);
                _buttonConstraintsSizeVerticalTop            .SetEnabled(true);
                _buttonConstraintsSizeVerticalBoth           .SetEnabled(true);
                _buttonConstraintsSizeVerticalBottom         .SetEnabled(true);
                
                _buttonLayoutTypeHorizontalExpand            .SetEnabled(true);
                _buttonLayoutTypeHorizontalShrink            .SetEnabled(true);
                _buttonLayoutTypeVerticalExpand              .SetEnabled(true);
                _buttonLayoutTypeVerticalShrink              .SetEnabled(true);
                _buttonLayoutAlignmentHorizontalLeft         .SetEnabled(true);
                _buttonLayoutAlignmentHorizontalCentre       .SetEnabled(true);
                _buttonLayoutAlignmentHorizontalRight        .SetEnabled(true);
                _buttonLayoutAlignmentVerticalTop            .SetEnabled(true);
                _buttonLayoutAlignmentVerticalCentre         .SetEnabled(true);
                _buttonLayoutAlignmentVerticalBottom         .SetEnabled(true);
                
                _floatFieldDraggableLayoutPaddingHorizontal  .Enable();
                _buttonLayoutPaddingHorizontalTypeValue      .SetEnabled(true);
                _buttonLayoutPaddingHorizontalTypePercentage .SetEnabled(true);
                _buttonLayoutPaddingHorizontalEdges          .SetEnabled(true);
                
                _floatFieldDraggableLayoutPaddingVertical    .Enable();
                _buttonLayoutPaddingVerticalTypeValue        .SetEnabled(true);
                _buttonLayoutPaddingVerticalTypePercentage   .SetEnabled(true);
                _buttonLayoutPaddingVerticalEdges            .SetEnabled(true);
                
                _buttonLayoutModeHorizontalBounds            .SetEnabled(true);
                _buttonLayoutModeHorizontalPivot             .SetEnabled(true);
                _buttonLayoutModeVerticalBounds              .SetEnabled(true);
                _buttonLayoutModeVerticalPivot               .SetEnabled(true);
            }

            EnableAll();

            Goo goo = target as Goo;

            // size
            if (goo.SizeHorizontal == Size.SHRINK)
            {
                // cannot resize
                _floatFieldDraggableSizeHorizontal .Disable();
                _buttonSizeHorizontalTypeValue     .SetEnabled(false);
                _buttonSizeHorizontalTypePercentage.SetEnabled(false);
                _buttonSizeHorizontalTypeDelta     .SetEnabled(false);

                // cannot chain either size
                _buttonSizeHorizontalChain.SetEnabled(false);
                _buttonSizeVerticalChain  .SetEnabled(false);
                _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.SizeChaining = SizeChaining.NONE;
                
                // cannot do size matching for other axis
                _buttonSizeMatchingTotalVertical.SetEnabled(false);
                _buttonSizeMatchingTotalMinimum .SetEnabled(false);
                _buttonSizeMatchingTotalMaximum .SetEnabled(false);
                _buttonSizeMatchingDeltaVertical.SetEnabled(false);
                _buttonSizeMatchingDeltaMinimum .SetEnabled(false);
                _buttonSizeMatchingDeltaMaximum .SetEnabled(false);
                _buttonSizeMatchingTotalVertical.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingTotalMinimum .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingTotalMaximum .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaVertical.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaMinimum .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaMaximum .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeMatching != SizeMatching.HORIZONTAL)
                    goo.SizeMatching = SizeMatching.NONE;

                if (goo.SizeDeltaMatching != SizeMatching.HORIZONTAL)
                    goo.SizeDeltaMatching = SizeMatching.NONE;

                // cannot constrain on this axis
                _buttonConstraintsPositionHorizontalLeft .SetEnabled(false);
                _buttonConstraintsPositionHorizontalBoth .SetEnabled(false);
                _buttonConstraintsPositionHorizontalRight.SetEnabled(false);
                _buttonConstraintsPositionHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;

                _buttonConstraintsSizeHorizontalLeft .SetEnabled(false);
                _buttonConstraintsSizeHorizontalBoth .SetEnabled(false);
                _buttonConstraintsSizeHorizontalRight.SetEnabled(false);
                _buttonConstraintsSizeHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;
            }

            if (goo.SizeVertical   == Size.SHRINK)
            {
                // cannot resize
                _floatFieldDraggableSizeVertical .Disable();
                _buttonSizeVerticalTypeValue     .SetEnabled(false);
                _buttonSizeVerticalTypePercentage.SetEnabled(false);
                _buttonSizeVerticalTypeDelta     .SetEnabled(false);

                // cannot chain either size
                _buttonSizeHorizontalChain.SetEnabled(false);
                _buttonSizeVerticalChain  .SetEnabled(false);
                _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.SizeChaining = SizeChaining.NONE;

                // cannot do size matching for other axis
                _buttonSizeMatchingTotalHorizontal.SetEnabled(false);
                _buttonSizeMatchingTotalMinimum   .SetEnabled(false);
                _buttonSizeMatchingTotalMaximum   .SetEnabled(false);
                _buttonSizeMatchingDeltaHorizontal.SetEnabled(false);
                _buttonSizeMatchingDeltaMinimum   .SetEnabled(false);
                _buttonSizeMatchingDeltaMaximum   .SetEnabled(false);
                _buttonSizeMatchingTotalHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingTotalMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingTotalMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeMatchingDeltaMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeMatching != SizeMatching.VERTICAL)
                    goo.SizeMatching = SizeMatching.NONE;

                if (goo.SizeDeltaMatching != SizeMatching.VERTICAL)
                    goo.SizeDeltaMatching = SizeMatching.NONE;

                // cannot constrain on this axis
                _buttonConstraintsPositionVerticalBottom.SetEnabled(false);
                _buttonConstraintsPositionVerticalBoth  .SetEnabled(false);
                _buttonConstraintsPositionVerticalTop   .SetEnabled(false);
                _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.PositionConstraintVertical = PositionConstraintVertical.NONE;

                _buttonConstraintsSizeVerticalBottom.SetEnabled(false);
                _buttonConstraintsSizeVerticalBoth  .SetEnabled(false);
                _buttonConstraintsSizeVerticalTop   .SetEnabled(false);
                _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                goo.SizeConstraintVertical = SizeConstraintVertical.NONE;
            }

            // size chaining
            if (goo.SizeChaining == SizeChaining.HORIZONTAL)
            {
                _floatFieldDraggableSizeVertical .Disable();
                _buttonSizeVerticalTypeValue     .SetEnabled(false);
                _buttonSizeVerticalTypePercentage.SetEnabled(false);
                _buttonSizeVerticalTypeDelta     .SetEnabled(false);
            }
            
            if (goo.SizeChaining == SizeChaining.VERTICAL)
            {
                _floatFieldDraggableSizeHorizontal .Disable();
                _buttonSizeHorizontalTypeValue     .SetEnabled(false);
                _buttonSizeHorizontalTypePercentage.SetEnabled(false);
                _buttonSizeHorizontalTypeDelta     .SetEnabled(false);
            }

            // size matching
            if (goo.SizeMatching != SizeMatching.NONE)
                goo.SizeDeltaMatching = SizeMatching.NONE;

            if (goo.SizeMatching      == SizeMatching.HORIZONTAL) _buttonSizeMatchingTotalHorizontal.AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingTotalHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeMatching      == SizeMatching.VERTICAL  ) _buttonSizeMatchingTotalVertical  .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingTotalVertical  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeMatching      == SizeMatching.MIN       ) _buttonSizeMatchingTotalMinimum   .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingTotalMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeMatching      == SizeMatching.MAX       ) _buttonSizeMatchingTotalMaximum   .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingTotalMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeDeltaMatching == SizeMatching.HORIZONTAL) _buttonSizeMatchingDeltaHorizontal.AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingDeltaHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeDeltaMatching == SizeMatching.VERTICAL  ) _buttonSizeMatchingDeltaVertical  .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingDeltaVertical  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeDeltaMatching == SizeMatching.MIN       ) _buttonSizeMatchingDeltaMinimum   .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingDeltaMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            if (goo.SizeDeltaMatching == SizeMatching.MAX       ) _buttonSizeMatchingDeltaMaximum   .AddToClassList(TOGGLE_BUTTON_PRESSED); else _buttonSizeMatchingDeltaMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

            // layout
            if (goo.LayoutHorizontal == Layout.SHRINK)
            {
                _buttonLayoutAlignmentHorizontalLeft  .SetEnabled(false);
                _buttonLayoutAlignmentHorizontalCentre.SetEnabled(false);
                _buttonLayoutAlignmentHorizontalRight .SetEnabled(false);
                _buttonLayoutModeHorizontalBounds     .SetEnabled(false);
                _buttonLayoutModeHorizontalPivot      .SetEnabled(false);
            }

            if (goo.LayoutVertical == Layout.SHRINK)
            {
                _buttonLayoutAlignmentVerticalTop   .SetEnabled(false);
                _buttonLayoutAlignmentVerticalCentre.SetEnabled(false);
                _buttonLayoutAlignmentVerticalBottom.SetEnabled(false);
                _buttonLayoutModeVerticalBounds     .SetEnabled(false);
                _buttonLayoutModeVerticalPivot      .SetEnabled(false);
            }


            if (goo.Parent == null)
            {
                goo.Root.Tick();
                return;
            }

            if (goo.Parent.LayoutHorizontal == Layout.EXPAND)
            {
                _buttonPositionAlignmentHorizontalLeft  .SetEnabled(false);
                _buttonPositionAlignmentHorizontalCentre.SetEnabled(false);
                _buttonPositionAlignmentHorizontalRight .SetEnabled(false);
                _buttonPositionHorizontalTypeValue      .SetEnabled(false);
                _buttonPositionHorizontalTypePercentage .SetEnabled(false);
                _floatFieldDraggablePositionHorizontal  .Disable();
            }

            if (goo.Parent.LayoutHorizontal == Layout.SHRINK)
            {
                _buttonPositionAlignmentHorizontalLeft  .SetEnabled(false);
                _buttonPositionAlignmentHorizontalCentre.SetEnabled(false);
                _buttonPositionAlignmentHorizontalRight .SetEnabled(false);
                _buttonPositionHorizontalTypeValue      .SetEnabled(false);
                _buttonPositionHorizontalTypePercentage .SetEnabled(false);
                _floatFieldDraggablePositionHorizontal  .Disable();

                _buttonSizeTypeHorizontalExpand    .SetEnabled(false);
                _buttonSizeTypeHorizontalShrink    .SetEnabled(false);
                _buttonSizeHorizontalTypeValue     .SetEnabled(false);
                _buttonSizeHorizontalTypePercentage.SetEnabled(false);
                _buttonSizeHorizontalTypeDelta     .SetEnabled(false);
                _buttonSizeHorizontalChain         .SetEnabled(false);
                _floatFieldDraggableSizeHorizontal .Disable();
            }

            
            if (goo.Parent.LayoutVertical == Layout.EXPAND)
            {
                _buttonPositionAlignmentVerticalTop   .SetEnabled(false);
                _buttonPositionAlignmentVerticalCentre.SetEnabled(false);
                _buttonPositionAlignmentVerticalBottom.SetEnabled(false);
                _buttonPositionVerticalTypeValue      .SetEnabled(false);
                _buttonPositionVerticalTypePercentage .SetEnabled(false);
                _floatFieldDraggablePositionVertical  .Disable();
            }

            if (goo.Parent.LayoutVertical == Layout.SHRINK)
            {
                _buttonPositionAlignmentVerticalTop   .SetEnabled(false);
                _buttonPositionAlignmentVerticalCentre.SetEnabled(false);
                _buttonPositionAlignmentVerticalBottom.SetEnabled(false);
                _buttonPositionVerticalTypeValue      .SetEnabled(false);
                _buttonPositionVerticalTypePercentage .SetEnabled(false);
                _floatFieldDraggablePositionVertical  .Disable();

                _buttonSizeTypeVerticalExpand    .SetEnabled(false);
                _buttonSizeTypeVerticalShrink    .SetEnabled(false);
                _buttonSizeVerticalTypeValue     .SetEnabled(false);
                _buttonSizeVerticalTypePercentage.SetEnabled(false);
                _buttonSizeVerticalTypeDelta     .SetEnabled(false);
                _buttonSizeVerticalChain         .SetEnabled(false);
                _floatFieldDraggableSizeVertical .Disable();
            }

            goo.Root.Tick();
        }

        private FieldMouseDragger<float> CreateFieldMouseDraggerFloat(Label label, FloatField floatField)
        {
            FieldMouseDragger<float> fieldMouseDragger = new FieldMouseDragger<float>(floatField);
            fieldMouseDragger.SetDragZone(label);
            label.AddToClassList(BaseField<float>.labelDraggerVariantUssClassName);

            return fieldMouseDragger;
        }

        private void CreateDefaultInspectorFoldout(VisualElement root)
        {
            Foldout foldoutDefaultInspector = new Foldout()
            {
                viewDataKey = "FoldoutDefaultInspector",
                text = "Default Inspector"
            };
            InspectorElement.FillDefaultInspector(foldoutDefaultInspector, serializedObject, this);
            root.Add(foldoutDefaultInspector);
        }

        private void CreateInspectorFoldout(VisualElement root, string name, bool initial, Action callback)
        {
            VisualElement visualElementContainerFoldout = root.Q<VisualElement>("ContainerFoldout" + name);
            Button buttonFoldout = root.Q<Button>("ButtonFoldout" + name);
            VisualElement visualElementImage = buttonFoldout.Q<VisualElement>("VisualElement");

            void Out()
            {
                visualElementContainerFoldout.style.display = DisplayStyle.Flex;
                visualElementImage.AddToClassList     (FOLDOUT_OUT);
                visualElementImage.RemoveFromClassList(FOLDOUT_IN);
            }

            void In()
            {

                visualElementContainerFoldout.style.display = DisplayStyle.None;
                visualElementImage.RemoveFromClassList(FOLDOUT_OUT);
                visualElementImage.AddToClassList     (FOLDOUT_IN);
            }

            if (initial)
            {
                Out();
            }
            else
            {
                In();
            }

            buttonFoldout.clicked += () =>
            {
                callback?.Invoke();
                if (visualElementContainerFoldout.style.display == DisplayStyle.Flex)
                {
                    In();
                    return;
                }

                Out();
            };
        }

        private void CreateInspectorTransform(Goo goo, VisualElement root)
        {
            SerializedObject serializedObjectRectTransform = new SerializedObject(goo.RectTransform);

            // position
            FloatField floatFieldPositionZ = root.Q<FloatField>("PositionZFloatField");
            CreateFieldMouseDraggerFloat(root.Q<Label>("PositionZLabel"), floatFieldPositionZ);
            floatFieldPositionZ.BindProperty(serializedObjectRectTransform.FindProperty("m_LocalPosition.z"));
            floatFieldPositionZ.RegisterValueChangedCallback(eventData =>
            {
                Undo.RecordObject(goo.transform, "ChangePosition");

                if (targets.Length <= 1)
                    return;

                // multi editing
                for (int i = 0; i < targets.Length; i++)
                {
                    Goo targetGoo = targets[i] as Goo;

                    Vector3 localPosition = targetGoo.RectTransform.localPosition;
                    localPosition.z = eventData.newValue;

                    targetGoo.RectTransform.localPosition = localPosition;
                }
            });


            // rotation
            Vector3Field vector3FieldRotation = root.Q<Vector3Field>("RotationVector3Field");

            vector3FieldRotation.value = TransformUtils.GetInspectorRotation(goo.transform);
            vector3FieldRotation.BindProperty(serializedObjectRectTransform.FindProperty("m_LocalEulerAnglesHint"));
            vector3FieldRotation.RegisterValueChangedCallback(eventData =>
            {
                Undo.RecordObject(goo.transform, "ChangeRotation");

                if (targets.Length <= 1)
                {
                    TransformUtils.SetInspectorRotation(goo.transform, eventData.newValue);
                    return;
                }

                // multi editing
                bool x = eventData.previousValue.x != eventData.newValue.x;
                bool y = eventData.previousValue.y != eventData.newValue.y;
                bool z = eventData.previousValue.z != eventData.newValue.z;

                for (int i = 0; i < targets.Length; i++)
                {
                    Goo targetGoo = targets[i] as Goo;
                    Vector3 rotation = TransformUtils.GetInspectorRotation(targetGoo.RectTransform);

                    if (x) rotation.x = eventData.newValue.x;
                    if (y) rotation.y = eventData.newValue.y;
                    if (z) rotation.z = eventData.newValue.z;

                    TransformUtils.SetInspectorRotation(targetGoo.RectTransform, rotation);
                }
            });

            // scale
            Button buttonScaleChain = root.Q<Button>("ButtonScaleChain");
            VisualElement visualElementChainIcon = buttonScaleChain.Q<VisualElement>("VisualElement");

            if (TransformUtils.GetConstrainProportions(goo.RectTransform))
            {
                visualElementChainIcon.RemoveFromClassList(CHAIN_DISABLED);
                visualElementChainIcon.AddToClassList(CHAIN_ENABLED);
            }

            buttonScaleChain.clicked += () =>
            {
                Transform[] transforms = new Transform[targets.Length];
                for (int i = 0; i < targets.Length; i++)
                    transforms[i] = (targets[i] as Goo).transform;

                if (visualElementChainIcon.ClassListContains(CHAIN_ENABLED))
                {
                    visualElementChainIcon.RemoveFromClassList(CHAIN_ENABLED);
                    visualElementChainIcon.AddToClassList(CHAIN_DISABLED);

                    TransformUtils.SetConstrainProportions(transforms, false);
                    return;
                }

                visualElementChainIcon.RemoveFromClassList(CHAIN_DISABLED);
                visualElementChainIcon.AddToClassList(CHAIN_ENABLED);

                TransformUtils.SetConstrainProportions(transforms, true);

                _ratioXY = goo.RectTransform.localScale.y != 0 ? goo.RectTransform.localScale.x / goo.RectTransform.localScale.y : goo.RectTransform.localScale.x;
                _ratioXZ = goo.RectTransform.localScale.z != 0 ? goo.RectTransform.localScale.x / goo.RectTransform.localScale.z : goo.RectTransform.localScale.x;

                _ratioYX = goo.RectTransform.localScale.x != 0 ? goo.RectTransform.localScale.y / goo.RectTransform.localScale.x : goo.RectTransform.localScale.y;
                _ratioYZ = goo.RectTransform.localScale.z != 0 ? goo.RectTransform.localScale.y / goo.RectTransform.localScale.z : goo.RectTransform.localScale.y;

                _ratioZX = goo.RectTransform.localScale.x != 0 ? goo.RectTransform.localScale.z / goo.RectTransform.localScale.x : goo.RectTransform.localScale.z;
                _ratioZY = goo.RectTransform.localScale.y != 0 ? goo.RectTransform.localScale.z / goo.RectTransform.localScale.y : goo.RectTransform.localScale.z;
            };

            Vector3Field vector3FieldScale = root.Q<Vector3Field>("ScaleVector3Field");
            vector3FieldScale.BindProperty(serializedObjectRectTransform.FindProperty("m_LocalScale"));
            vector3FieldScale.RegisterValueChangedCallback(eventData =>
            {
                Undo.RecordObject(goo.transform, "ChangeScale");

                // multi editing
                bool x = eventData.previousValue.x != eventData.newValue.x;
                bool y = eventData.previousValue.y != eventData.newValue.y;
                bool z = eventData.previousValue.z != eventData.newValue.z;

                for (int i = 0; i < targets.Length; i++)
                {
                    Goo targetGoo = targets[i] as Goo;
                    Vector3 localScale = targetGoo.RectTransform.localScale;

                    void ScaleX()
                    {
                        localScale.x = eventData.newValue.x;

                        if (visualElementChainIcon.ClassListContains(CHAIN_DISABLED))
                            return;

                        localScale.y = localScale.x * _ratioYX;
                        localScale.z = localScale.x * _ratioZX;
                    }

                    void ScaleY()
                    {
                        localScale.y = eventData.newValue.y;

                        if (visualElementChainIcon.ClassListContains(CHAIN_DISABLED))
                            return;

                        localScale.x = localScale.y * _ratioXY;
                        localScale.z = localScale.y * _ratioZY;
                    }

                    void ScaleZ()
                    {
                        localScale.z = eventData.newValue.z;

                        if (visualElementChainIcon.ClassListContains(CHAIN_DISABLED))
                            return;

                        localScale.x = localScale.z * _ratioXZ;
                        localScale.y = localScale.z * _ratioYZ;
                    }

                    if (x) ScaleX();
                    if (y) ScaleY();
                    if (z) ScaleZ();

                    targetGoo.RectTransform.localScale = localScale;
                }
            });
        }

        private void CreateInspectorPivot(Goo goo, VisualElement root)
        {
            _floatFieldDraggablePivotHorizontal = new FloatFieldDraggable(goo, root.Q<FloatField>("PivotHorizontalFloatField"), root.Q<Label>("PivotHorizontalLabel"));
            _floatFieldDraggablePivotVertical   = new FloatFieldDraggable(goo, root.Q<FloatField>("PivotVerticalFloatField"  ), root.Q<Label>("PivotVerticalLabel"  ));

            _sliderPivotHorizontal = root.Q<Slider>("PivotHorizontalSlider");
            _sliderPivotVertical   = root.Q<Slider>("PivotVerticalSlider"  );
        }

        private void CreateInspectorPositionAlignment(Goo goo, VisualElement root)
        {
            _buttonPositionAlignmentHorizontalLeft   = root.Q<Button>("ButtonAlignmentHorizontalLeft"  );
            _buttonPositionAlignmentHorizontalCentre = root.Q<Button>("ButtonAlignmentHorizontalCentre");
            _buttonPositionAlignmentHorizontalRight  = root.Q<Button>("ButtonAlignmentHorizontalRight" );

            switch (goo.PositionHorizontalAlignment)
            {
                case AlignmentHorizontal.LEFT  : _buttonPositionAlignmentHorizontalLeft  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentHorizontal.CENTRE: _buttonPositionAlignmentHorizontalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentHorizontal.RIGHT : _buttonPositionAlignmentHorizontalRight .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonPositionAlignmentHorizontalLeft.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalLeft  .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionHorizontalAlignment = AlignmentHorizontal.LEFT;
                Validate();
            };

            _buttonPositionAlignmentHorizontalCentre.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionHorizontalAlignment = AlignmentHorizontal.CENTRE;
                Validate();
            };

            _buttonPositionAlignmentHorizontalRight.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalRight .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionHorizontalAlignment = AlignmentHorizontal.RIGHT;
                Validate();
            };

            _buttonPositionAlignmentVerticalTop    = root.Q<Button>("ButtonAlignmentVerticalTop"   );
            _buttonPositionAlignmentVerticalCentre = root.Q<Button>("ButtonAlignmentVerticalCentre");
            _buttonPositionAlignmentVerticalBottom = root.Q<Button>("ButtonAlignmentVerticalBottom");

            switch (goo.PositionVerticalAlignment)
            {
                case AlignmentVertical.TOP   : _buttonPositionAlignmentVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentVertical.CENTRE: _buttonPositionAlignmentVerticalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentVertical.BOTTOM: _buttonPositionAlignmentVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonPositionAlignmentVerticalTop.clicked += () =>
            {
                _buttonPositionAlignmentVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionVerticalAlignment = AlignmentVertical.TOP;
                Validate();
            };

            _buttonPositionAlignmentVerticalCentre.clicked += () =>
            {
                _buttonPositionAlignmentVerticalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionVerticalAlignment = AlignmentVertical.CENTRE;
                Validate();
            };

            _buttonPositionAlignmentVerticalBottom.clicked += () =>
            {
                _buttonPositionAlignmentVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonPositionAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionVerticalAlignment = AlignmentVertical.BOTTOM;
                Validate();
            };
        }

        private void CreateInspectorPosition(Goo goo, VisualElement root)
        {
            _floatFieldDraggablePositionHorizontal = new FloatFieldDraggable(goo, root.Q<FloatField>("PositionHorizontalFloatField"), root.Q<Label>("PositionHorizontalLabel"));
            _floatFieldDraggablePositionVertical   = new FloatFieldDraggable(goo, root.Q<FloatField>("PositionVerticalFloatField"  ), root.Q<Label>("PositionVerticalLabel"  ));

            _buttonPositionHorizontalTypeValue      = root.Q<Button>("ButtonValueTypePositionHorizontalValue"     );
            _buttonPositionHorizontalTypePercentage = root.Q<Button>("ButtonValueTypePositionHorizontalPercentage");

            switch (goo.PositionHorizontalValue.Type)
            {
                case ValueType.VALUE     : _buttonPositionHorizontalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonPositionHorizontalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonPositionHorizontalTypeValue.clicked += () =>
            {
                _buttonPositionHorizontalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (    goo.PositionHorizontalValue.Type == ValueType.VALUE 
                    || !goo.GetReferencePositionHorizontal(out Goo reference))
                    return;

                goo.PositionHorizontalValue.Type = ValueType.VALUE;
                goo.PositionHorizontalValue.Float = (goo.PositionHorizontalValue.Float / 100f) * reference.RectTransform.rect.width;
                Validate();
            };

            _buttonPositionHorizontalTypePercentage.clicked += () =>
            {
                _buttonPositionHorizontalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.PositionHorizontalValue.Type == ValueType.PERCENTAGE
                    || !goo.GetReferencePositionHorizontal(out Goo reference))
                    return;

                goo.PositionHorizontalValue.Type = ValueType.PERCENTAGE;
                goo.PositionHorizontalValue.Float = (goo.PositionHorizontalValue.Float / reference.RectTransform.rect.width) * 100f;
                Validate();
            };

            _buttonPositionVerticalTypeValue      = root.Q<Button>("ButtonValueTypePositionVerticalValue"     );
            _buttonPositionVerticalTypePercentage = root.Q<Button>("ButtonValueTypePositionVerticalPercentage");

            switch (goo.PositionVerticalValue.Type)
            {
                case ValueType.VALUE     : _buttonPositionVerticalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonPositionVerticalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonPositionVerticalTypeValue.clicked += () =>
            {
                _buttonPositionVerticalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.PositionVerticalValue.Type == ValueType.VALUE
                    || !goo.GetReferencePositionVertical(out Goo reference))
                    return;

                goo.PositionVerticalValue.Type = ValueType.VALUE;
                goo.PositionVerticalValue.Float = (goo.PositionVerticalValue.Float / 100f) * reference.RectTransform.rect.height;
                Validate();
            };

            _buttonPositionVerticalTypePercentage.clicked += () =>
            {
                _buttonPositionVerticalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.PositionVerticalValue.Type == ValueType.PERCENTAGE
                    || !goo.GetReferencePositionVertical(out Goo reference))
                    return;

                goo.PositionVerticalValue.Type = ValueType.PERCENTAGE;
                goo.PositionVerticalValue.Float = (goo.PositionVerticalValue.Float / reference.RectTransform.rect.height) * 100f;
                Validate();
            };
        }

        private void CreateInspectorPositionConstraints(Goo goo, VisualElement root)
        {
            _buttonConstraintsPositionHorizontalLeft  = root.Q<Button>("ButtonPositionConstraintHorizontalLeft" );
            _buttonConstraintsPositionHorizontalBoth  = root.Q<Button>("ButtonPositionConstraintHorizontalBoth" );
            _buttonConstraintsPositionHorizontalRight = root.Q<Button>("ButtonPositionConstraintHorizontalRight");

            switch (goo.PositionConstraintHorizontal)
            {
                case PositionConstraintHorizontal.LEFT : _buttonConstraintsPositionHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case PositionConstraintHorizontal.BOTH : _buttonConstraintsPositionHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case PositionConstraintHorizontal.RIGHT: _buttonConstraintsPositionHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonConstraintsPositionHorizontalLeft.clicked += () =>
            {
                if (goo.PositionConstraintHorizontal == PositionConstraintHorizontal.LEFT)
                {
                    _buttonConstraintsPositionHorizontalLeft.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintHorizontal = PositionConstraintHorizontal.LEFT;
                Validate();
            };

            _buttonConstraintsPositionHorizontalBoth.clicked += () =>
            {
                if (goo.PositionConstraintHorizontal == PositionConstraintHorizontal.BOTH)
                {
                    _buttonConstraintsPositionHorizontalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintHorizontal = PositionConstraintHorizontal.BOTH;
                Validate();
            };

            _buttonConstraintsPositionHorizontalRight.clicked += () =>
            {
                if (goo.PositionConstraintHorizontal == PositionConstraintHorizontal.RIGHT)
                {
                    _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintHorizontal = PositionConstraintHorizontal.RIGHT;
                Validate();
            };

            _buttonConstraintsPositionVerticalTop    = root.Q<Button>("ButtonPositionConstraintVerticalTop"   );
            _buttonConstraintsPositionVerticalBoth   = root.Q<Button>("ButtonPositionConstraintVerticalBoth"  );
            _buttonConstraintsPositionVerticalBottom = root.Q<Button>("ButtonPositionConstraintVerticalBottom");

            switch (goo.PositionConstraintVertical)
            {
                case PositionConstraintVertical.TOP   : _buttonConstraintsPositionVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case PositionConstraintVertical.BOTH  : _buttonConstraintsPositionVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case PositionConstraintVertical.BOTTOM: _buttonConstraintsPositionVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonConstraintsPositionVerticalTop.clicked += () =>
            {
                if (goo.PositionConstraintVertical == PositionConstraintVertical.TOP)
                {
                    _buttonConstraintsPositionVerticalTop.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintVertical = PositionConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintVertical = PositionConstraintVertical.TOP;
                Validate();
            };

            _buttonConstraintsPositionVerticalBoth.clicked += () =>
            {
                if (goo.PositionConstraintVertical == PositionConstraintVertical.BOTH)
                {
                    _buttonConstraintsPositionVerticalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintVertical = PositionConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintVertical = PositionConstraintVertical.BOTH;
                Validate();
            };

            _buttonConstraintsPositionVerticalBottom.clicked += () =>
            {
                if (goo.PositionConstraintVertical == PositionConstraintVertical.BOTTOM)
                {
                    _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.PositionConstraintVertical = PositionConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsPositionVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.PositionConstraintVertical = PositionConstraintVertical.BOTTOM;
                Validate();
            };
        }

        private void CreateInspectorSizeType(Goo goo, VisualElement root)
        {
            _buttonSizeTypeHorizontalExpand = root.Q<Button>("ButtonSizeHorizontalExpand");
            _buttonSizeTypeHorizontalShrink = root.Q<Button>("ButtonSizeHorizontalShrink");

            switch (goo.SizeHorizontal)
            {
                case Size.EXPAND: _buttonSizeTypeHorizontalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case Size.SHRINK: _buttonSizeTypeHorizontalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeTypeHorizontalExpand.clicked += () =>
            {
                if (goo.SizeHorizontal == Size.EXPAND)
                    return;

                _buttonSizeTypeHorizontalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeHorizontalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeHorizontal = Size.EXPAND;

                Validate();
            };

            _buttonSizeTypeHorizontalShrink.clicked += () =>
            {
                if (goo.SizeHorizontal == Size.SHRINK)
                    return;

                _buttonSizeTypeHorizontalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeHorizontalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeHorizontal = Size.SHRINK;

                Validate();
            };

             _buttonSizeTypeVerticalExpand = root.Q<Button>("ButtonSizeVerticalExpand");
             _buttonSizeTypeVerticalShrink = root.Q<Button>("ButtonSizeVerticalShrink");

            switch (goo.SizeVertical)
            {
                case Size.EXPAND: _buttonSizeTypeVerticalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case Size.SHRINK: _buttonSizeTypeVerticalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeTypeVerticalExpand.clicked += () =>
            {
                if (goo.SizeVertical == Size.EXPAND)
                    return;

                _buttonSizeTypeVerticalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeVerticalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeVertical = Size.EXPAND;

                Validate();
            };

            _buttonSizeTypeVerticalShrink.clicked += () =>
            {
                if (goo.SizeVertical == Size.SHRINK)
                    return;

                _buttonSizeTypeVerticalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeVerticalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeVertical = Size.SHRINK;

                Validate();
            };
        }

        private void CreateInspectorSize(Goo goo, VisualElement root)
        {
            _floatFieldDraggableSizeHorizontal = new FloatFieldDraggable(goo, root.Q<FloatField>("SizeHorizontalFloatField"), root.Q<Label>("SizeHorizontalLabel"));
            _floatFieldDraggableSizeVertical   = new FloatFieldDraggable(goo, root.Q<FloatField>("SizeVerticalFloatField"  ), root.Q<Label>("SizeVerticalLabel"  ));

            _buttonSizeHorizontalTypeValue      = root.Q<Button>("ButtonValueTypeSizeHorizontalValue"     );
            _buttonSizeHorizontalTypePercentage = root.Q<Button>("ButtonValueTypeSizeHorizontalPercentage");
            _buttonSizeHorizontalTypeDelta      = root.Q<Button>("ButtonValueTypeSizeHorizontalDelta"     );

            switch (goo.SizeHorizontalValue.Type)
            {
                case ValueType.VALUE     : _buttonSizeHorizontalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonSizeHorizontalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.DELTA     : _buttonSizeHorizontalTypeDelta     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeHorizontalTypeValue.clicked += () =>
            {
                _buttonSizeHorizontalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (    goo.SizeHorizontalValue.Type == ValueType.VALUE 
                    || !goo.GetReferenceSizeHorizontal(out Goo reference))
                    return;

                switch (goo.SizeHorizontalValue.Type)
                {
                    case ValueType.DELTA     : goo.SizeHorizontalValue.Float = reference.RectTransform.rect.width + goo.SizeHorizontalValue.Float; break;
                    case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = (reference.RectTransform.rect.width / 100f) * goo.SizeHorizontalValue.Float; break;
                }
                goo.SizeHorizontalValue.Type = ValueType.VALUE;

                Validate();
            };

            _buttonSizeHorizontalTypePercentage.clicked += () =>
            {
                _buttonSizeHorizontalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeHorizontalValue.Type == ValueType.PERCENTAGE
                    || !goo.GetReferenceSizeHorizontal(out Goo reference))
                    return;
                
                switch (goo.SizeHorizontalValue.Type)
                {
                    case ValueType.VALUE: goo.SizeHorizontalValue.Float = (goo.SizeHorizontalValue.Float / reference.RectTransform.rect.width) * 100f; break;
                    case ValueType.DELTA: goo.SizeHorizontalValue.Float = ((reference.RectTransform.rect.width + goo.SizeHorizontalValue.Float) / reference.RectTransform.rect.width) * 100f; break;
                }
                goo.SizeHorizontalValue.Type = ValueType.PERCENTAGE;

                Validate();
            };

            _buttonSizeHorizontalTypeDelta.clicked += () =>
            {
                _buttonSizeHorizontalTypeDelta     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeHorizontalValue.Type == ValueType.DELTA
                    || !goo.GetReferenceSizeHorizontal(out Goo reference))
                    return;

                switch (goo.SizeHorizontalValue.Type)
                {
                    case ValueType.VALUE     : goo.SizeHorizontalValue.Float = goo.SizeHorizontalValue.Float - reference.RectTransform.rect.width; break;
                    case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = ((reference.RectTransform.rect.width / 100f) * goo.SizeHorizontalValue.Float) - reference.RectTransform.rect.width; break;
                }
                goo.SizeHorizontalValue.Type = ValueType.DELTA;

                Validate();
            };

            _buttonSizeHorizontalChain = root.Q<Button>("ButtonSizeHorizontalChain");
            _buttonSizeVerticalChain   = root.Q<Button>("ButtonSizeVerticalChain");

            switch(goo.SizeChaining)
            {
                case SizeChaining.HORIZONTAL: _buttonSizeVerticalChain  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeChaining.VERTICAL  : _buttonSizeHorizontalChain.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeHorizontalChain.clicked += () =>
            {
                void NoneToHorizontal()
                {
                    goo.SizeChaining = SizeChaining.VERTICAL;

                    _buttonSizeHorizontalChain.AddToClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                void HorizontalToNone()
                {
                    goo.SizeChaining = SizeChaining.NONE;

                    _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                void VerticalToHorizontal()
                {
                    goo.SizeChaining = SizeChaining.VERTICAL;

                    _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    _buttonSizeHorizontalChain.AddToClassList     (TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                switch (goo.SizeChaining)
                {
                    case SizeChaining.NONE      : NoneToHorizontal    (); break;
                    case SizeChaining.VERTICAL  : HorizontalToNone    (); break;
                    case SizeChaining.HORIZONTAL: VerticalToHorizontal(); break;
                }
            };

            _buttonSizeVerticalChain.clicked += () =>
            {
                void NoneToVertical()
                {
                    goo.SizeChaining = SizeChaining.HORIZONTAL;

                    _buttonSizeVerticalChain.AddToClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                void VerticalToNone()
                {
                    goo.SizeChaining = SizeChaining.NONE;

                    _buttonSizeVerticalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                void HorizontalToVertical()
                {
                    goo.SizeChaining = SizeChaining.HORIZONTAL;

                    _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    _buttonSizeVerticalChain  .AddToClassList     (TOGGLE_BUTTON_PRESSED);

                    Validate();
                }

                switch (goo.SizeChaining)
                {
                    case SizeChaining.NONE      : NoneToVertical      (); break;
                    case SizeChaining.VERTICAL  : HorizontalToVertical(); break;
                    case SizeChaining.HORIZONTAL: VerticalToNone      (); break;
                }
            };

            _buttonSizeVerticalTypeValue      = root.Q<Button>("ButtonValueTypeSizeVerticalValue"     );
            _buttonSizeVerticalTypePercentage = root.Q<Button>("ButtonValueTypeSizeVerticalPercentage");
            _buttonSizeVerticalTypeDelta      = root.Q<Button>("ButtonValueTypeSizeVerticalDelta"     );

            switch (goo.SizeVerticalValue.Type)
            {
                case ValueType.VALUE     : _buttonSizeVerticalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonSizeVerticalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.DELTA     : _buttonSizeVerticalTypeDelta     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeVerticalTypeValue.clicked += () =>
            {
                _buttonSizeVerticalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeVerticalValue.Type == ValueType.VALUE
                    || !goo.GetReferenceSizeVertical(out Goo reference))
                    return;

                switch (goo.SizeVerticalValue.Type)
                {
                    case ValueType.DELTA     : goo.SizeVerticalValue.Float = reference.RectTransform.rect.height + goo.SizeVerticalValue.Float; break;
                    case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = (reference.RectTransform.rect.height / 100f) * goo.SizeVerticalValue.Float; break;
                }
                goo.SizeVerticalValue.Type = ValueType.VALUE;

                Validate();
            };

            _buttonSizeVerticalTypePercentage.clicked += () =>
            {
                _buttonSizeVerticalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeVerticalValue.Type == ValueType.PERCENTAGE
                    || !goo.GetReferenceSizeVertical(out Goo reference))
                    return;

                switch (goo.SizeVerticalValue.Type)
                {
                    case ValueType.VALUE: goo.SizeVerticalValue.Float = (goo.SizeVerticalValue.Float / reference.RectTransform.rect.height) * 100f; break;
                    case ValueType.DELTA: goo.SizeVerticalValue.Float = ((reference.RectTransform.rect.height + goo.SizeVerticalValue.Float) / reference.RectTransform.rect.height) * 100f; break;
                }
                goo.SizeVerticalValue.Type = ValueType.PERCENTAGE;

                Validate();
            };

            _buttonSizeVerticalTypeDelta.clicked += () =>
            {
                _buttonSizeVerticalTypeDelta     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.SizeVerticalValue.Type == ValueType.DELTA
                    || !goo.GetReferenceSizeVertical(out Goo reference))
                    return;

                switch (goo.SizeVerticalValue.Type)
                {
                    case ValueType.VALUE     : goo.SizeVerticalValue.Float = goo.SizeVerticalValue.Float - reference.RectTransform.rect.height; break;
                    case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = ((reference.RectTransform.rect.height / 100f) * goo.SizeVerticalValue.Float) - reference.RectTransform.rect.height; break;
                }
                goo.SizeVerticalValue.Type = ValueType.DELTA;
                
                Validate();
            };
        }

        private void CreateInspectorSizeConstraints(Goo goo, VisualElement root)
        {
            _buttonConstraintsSizeHorizontalLeft  = root.Q<Button>("ButtonSizeConstraintHorizontalLeft" );
            _buttonConstraintsSizeHorizontalBoth  = root.Q<Button>("ButtonSizeConstraintHorizontalBoth" );
            _buttonConstraintsSizeHorizontalRight = root.Q<Button>("ButtonSizeConstraintHorizontalRight");

            switch (goo.SizeConstraintHorizontal)
            {
                case SizeConstraintHorizontal.LEFT : _buttonConstraintsSizeHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeConstraintHorizontal.BOTH : _buttonConstraintsSizeHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeConstraintHorizontal.RIGHT: _buttonConstraintsSizeHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonConstraintsSizeHorizontalLeft.clicked += () =>
            {
                if (goo.SizeConstraintHorizontal == SizeConstraintHorizontal.LEFT)
                {
                    _buttonConstraintsSizeHorizontalLeft.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintHorizontal = SizeConstraintHorizontal.LEFT;
                Validate();
            };

            _buttonConstraintsSizeHorizontalBoth.clicked += () =>
            {
                if (goo.SizeConstraintHorizontal == SizeConstraintHorizontal.BOTH)
                {
                    _buttonConstraintsSizeHorizontalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintHorizontal = SizeConstraintHorizontal.BOTH;
                Validate();
            };

            _buttonConstraintsSizeHorizontalRight.clicked += () =>
            {
                if (goo.SizeConstraintHorizontal == SizeConstraintHorizontal.RIGHT)
                {
                    _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintHorizontal = SizeConstraintHorizontal.RIGHT;
                Validate();
            };

            _buttonConstraintsSizeVerticalTop    = root.Q<Button>("ButtonSizeConstraintVerticalTop"   );
            _buttonConstraintsSizeVerticalBoth   = root.Q<Button>("ButtonSizeConstraintVerticalBoth"  );
            _buttonConstraintsSizeVerticalBottom = root.Q<Button>("ButtonSizeConstraintVerticalBottom");

            switch (goo.SizeConstraintVertical)
            {
                case SizeConstraintVertical.TOP   : _buttonConstraintsSizeVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeConstraintVertical.BOTH  : _buttonConstraintsSizeVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeConstraintVertical.BOTTOM: _buttonConstraintsSizeVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonConstraintsSizeVerticalTop.clicked += () =>
            {
                if (goo.SizeConstraintVertical == SizeConstraintVertical.TOP)
                {
                    _buttonConstraintsSizeVerticalTop.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintVertical = SizeConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintVertical = SizeConstraintVertical.TOP;
                Validate();
            };

            _buttonConstraintsSizeVerticalBoth.clicked += () =>
            {
                if (goo.SizeConstraintVertical == SizeConstraintVertical.BOTH)
                {
                    _buttonConstraintsSizeVerticalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintVertical = SizeConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintVertical = SizeConstraintVertical.BOTH;
                Validate();
            };

            _buttonConstraintsSizeVerticalBottom.clicked += () =>
            {
                if (goo.SizeConstraintVertical == SizeConstraintVertical.BOTTOM)
                {
                    _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.SizeConstraintVertical = SizeConstraintVertical.NONE;
                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonConstraintsSizeVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.SizeConstraintVertical = SizeConstraintVertical.BOTTOM;
                Validate();
            };
        }

        private void CreateInspectorSizeMatching(Goo goo, VisualElement root)
        {
            _buttonSizeMatchingTotalHorizontal = root.Q<Button>("ButtonSizeMatchingHorizontal"     );
            _buttonSizeMatchingTotalVertical   = root.Q<Button>("ButtonSizeMatchingVertical"       );
            _buttonSizeMatchingTotalMinimum    = root.Q<Button>("ButtonSizeMatchingMinimum"        );
            _buttonSizeMatchingTotalMaximum    = root.Q<Button>("ButtonSizeMatchingMaximum"        );
            _buttonSizeMatchingDeltaHorizontal = root.Q<Button>("ButtonSizeDeltaMatchingHorizontal");
            _buttonSizeMatchingDeltaVertical   = root.Q<Button>("ButtonSizeDeltaMatchingVertical"  );
            _buttonSizeMatchingDeltaMinimum    = root.Q<Button>("ButtonSizeDeltaMatchingMinimum"   );
            _buttonSizeMatchingDeltaMaximum    = root.Q<Button>("ButtonSizeDeltaMatchingMaximum"   );

            _buttonSizeMatchingTotalHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingTotalVertical  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingTotalMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingTotalMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingDeltaHorizontal.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingDeltaVertical  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingDeltaMinimum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
            _buttonSizeMatchingDeltaMaximum   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

            switch (goo.SizeMatching)
            {
                case SizeMatching.HORIZONTAL: _buttonSizeMatchingTotalHorizontal.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.VERTICAL  : _buttonSizeMatchingTotalVertical  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.MIN       : _buttonSizeMatchingTotalMinimum   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.MAX       : _buttonSizeMatchingTotalMaximum   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            switch (goo.SizeDeltaMatching)
            {
                case SizeMatching.HORIZONTAL: _buttonSizeMatchingDeltaHorizontal.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.VERTICAL  : _buttonSizeMatchingDeltaVertical  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.MIN       : _buttonSizeMatchingDeltaMinimum   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case SizeMatching.MAX       : _buttonSizeMatchingDeltaMaximum   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonSizeMatchingTotalHorizontal.clicked += () => { if (goo.SizeMatching      == SizeMatching.HORIZONTAL) { goo.SizeMatching      = SizeMatching.NONE; Validate(); return; }; goo.SizeDeltaMatching = SizeMatching.NONE; goo.SizeMatching      = SizeMatching.HORIZONTAL; Validate(); };
            _buttonSizeMatchingTotalVertical  .clicked += () => { if (goo.SizeMatching      == SizeMatching.VERTICAL  ) { goo.SizeMatching      = SizeMatching.NONE; Validate(); return; }; goo.SizeDeltaMatching = SizeMatching.NONE; goo.SizeMatching      = SizeMatching.VERTICAL  ; Validate(); };
            _buttonSizeMatchingTotalMinimum   .clicked += () => { if (goo.SizeMatching      == SizeMatching.MIN       ) { goo.SizeMatching      = SizeMatching.NONE; Validate(); return; }; goo.SizeDeltaMatching = SizeMatching.NONE; goo.SizeMatching      = SizeMatching.MIN       ; Validate(); };
            _buttonSizeMatchingTotalMaximum   .clicked += () => { if (goo.SizeMatching      == SizeMatching.MAX       ) { goo.SizeMatching      = SizeMatching.NONE; Validate(); return; }; goo.SizeDeltaMatching = SizeMatching.NONE; goo.SizeMatching      = SizeMatching.MAX       ; Validate(); };
            _buttonSizeMatchingDeltaHorizontal.clicked += () => { if (goo.SizeDeltaMatching == SizeMatching.HORIZONTAL) { goo.SizeDeltaMatching = SizeMatching.NONE; Validate(); return; }; goo.SizeMatching      = SizeMatching.NONE; goo.SizeDeltaMatching = SizeMatching.HORIZONTAL; Validate(); };
            _buttonSizeMatchingDeltaVertical  .clicked += () => { if (goo.SizeDeltaMatching == SizeMatching.VERTICAL  ) { goo.SizeDeltaMatching = SizeMatching.NONE; Validate(); return; }; goo.SizeMatching      = SizeMatching.NONE; goo.SizeDeltaMatching = SizeMatching.VERTICAL  ; Validate(); };
            _buttonSizeMatchingDeltaMinimum   .clicked += () => { if (goo.SizeDeltaMatching == SizeMatching.MIN       ) { goo.SizeDeltaMatching = SizeMatching.NONE; Validate(); return; }; goo.SizeMatching      = SizeMatching.NONE; goo.SizeDeltaMatching = SizeMatching.MIN       ; Validate(); };
            _buttonSizeMatchingDeltaMaximum   .clicked += () => { if (goo.SizeDeltaMatching == SizeMatching.MAX       ) { goo.SizeDeltaMatching = SizeMatching.NONE; Validate(); return; }; goo.SizeMatching      = SizeMatching.NONE; goo.SizeDeltaMatching = SizeMatching.MAX       ; Validate(); };
        }

        private void CreateInspectorLayoutType(Goo goo, VisualElement root)
        {
            _buttonLayoutTypeHorizontalExpand = root.Q<Button>("ButtonLayoutHorizontalExpand");
            _buttonLayoutTypeHorizontalShrink = root.Q<Button>("ButtonLayoutHorizontalShrink");

            switch (goo.LayoutHorizontal)
            {
                case Layout.EXPAND: _buttonLayoutTypeHorizontalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case Layout.SHRINK: _buttonLayoutTypeHorizontalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutTypeHorizontalExpand.clicked += () =>
            {
                if (goo.LayoutHorizontal == Layout.EXPAND)
                {
                    _buttonLayoutTypeHorizontalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.LayoutHorizontal = Layout.NONE;
                    Validate();
                    return;
                }

                _buttonLayoutTypeHorizontalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutTypeHorizontalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontal = Layout.EXPAND;
                Validate();
            };

            _buttonLayoutTypeHorizontalShrink.clicked += () =>
            {
                if (goo.LayoutHorizontal == Layout.SHRINK) 
                {
                    _buttonLayoutTypeHorizontalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.LayoutHorizontal = Layout.NONE;
                    Validate();
                    return;
                }

                _buttonLayoutTypeHorizontalShrink.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutTypeHorizontalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontal = Layout.SHRINK;
                Validate();
            };

            _buttonLayoutTypeVerticalExpand = root.Q<Button>("ButtonLayoutVerticalExpand");
            _buttonLayoutTypeVerticalShrink = root.Q<Button>("ButtonLayoutVerticalShrink");

            switch (goo.LayoutVertical)
            {
                case Layout.EXPAND: _buttonLayoutTypeVerticalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case Layout.SHRINK: _buttonLayoutTypeVerticalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutTypeVerticalExpand.clicked += () =>
            {
                if (goo.LayoutVertical == Layout.EXPAND)
                {
                    _buttonLayoutTypeVerticalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.LayoutVertical = Layout.NONE;
                    Validate();
                    return;
                }

                _buttonLayoutTypeVerticalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutTypeVerticalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVertical = Layout.EXPAND;
                Validate();
            };

            _buttonLayoutTypeVerticalShrink.clicked += () =>
            {
                if (goo.LayoutVertical == Layout.SHRINK)
                {
                    _buttonLayoutTypeVerticalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    goo.LayoutVertical = Layout.NONE;
                    Validate();
                    return;
                }

                _buttonLayoutTypeVerticalShrink.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutTypeVerticalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVertical = Layout.SHRINK;
                Validate();
            };
        }

        private void CreateInspectorLayoutAlignment(Goo goo, VisualElement root)
        {
            _buttonLayoutAlignmentHorizontalLeft   = root.Q<Button>("ButtonLayoutAlignmentHorizontalLeft"  );
            _buttonLayoutAlignmentHorizontalCentre = root.Q<Button>("ButtonLayoutAlignmentHorizontalCentre");
            _buttonLayoutAlignmentHorizontalRight  = root.Q<Button>("ButtonLayoutAlignmentHorizontalRight" );

            switch (goo.LayoutHorizontalAlignment)
            {
                case AlignmentHorizontal.LEFT  : _buttonLayoutAlignmentHorizontalLeft  .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentHorizontal.CENTRE: _buttonLayoutAlignmentHorizontalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentHorizontal.RIGHT : _buttonLayoutAlignmentHorizontalRight .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutAlignmentHorizontalLeft.clicked += () =>
            {
                _buttonLayoutAlignmentHorizontalLeft  .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontalAlignment = AlignmentHorizontal.LEFT;
                Validate();
            };

            _buttonLayoutAlignmentHorizontalCentre.clicked += () =>
            {
                _buttonLayoutAlignmentHorizontalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontalAlignment = AlignmentHorizontal.CENTRE;
                Validate();
            };

            _buttonLayoutAlignmentHorizontalRight.clicked += () =>
            {
                _buttonLayoutAlignmentHorizontalRight .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontalAlignment = AlignmentHorizontal.RIGHT;
                Validate();
            };

            _buttonLayoutAlignmentVerticalTop    = root.Q<Button>("ButtonLayoutAlignmentVerticalTop"   );
            _buttonLayoutAlignmentVerticalCentre = root.Q<Button>("ButtonLayoutAlignmentVerticalCentre");
            _buttonLayoutAlignmentVerticalBottom = root.Q<Button>("ButtonLayoutAlignmentVerticalBottom");

            switch (goo.LayoutVerticalAlignment)
            {
                case AlignmentVertical.TOP   : _buttonLayoutAlignmentVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentVertical.CENTRE: _buttonLayoutAlignmentVerticalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case AlignmentVertical.BOTTOM: _buttonLayoutAlignmentVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutAlignmentVerticalTop.clicked += () =>
            {
                _buttonLayoutAlignmentVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVerticalAlignment = AlignmentVertical.TOP;
                Validate();
            };

            _buttonLayoutAlignmentVerticalCentre.clicked += () =>
            {
                _buttonLayoutAlignmentVerticalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVerticalAlignment = AlignmentVertical.CENTRE;
                Validate();
            };

            _buttonLayoutAlignmentVerticalBottom.clicked += () =>
            {
                _buttonLayoutAlignmentVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

                _buttonLayoutAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonLayoutAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVerticalAlignment = AlignmentVertical.BOTTOM;
                Validate();
            };
        }

        private void CreateInspectorLayoutPadding(Goo goo, VisualElement root)
        {
            _floatFieldDraggableLayoutPaddingHorizontal = new FloatFieldDraggable(goo, root.Q<FloatField>("LayoutHorizontalFloatField"), root.Q<Label>("LayoutHorizontalLabel"));
            _floatFieldDraggableLayoutPaddingVertical   = new FloatFieldDraggable(goo, root.Q<FloatField>("LayoutVerticalFloatField"  ), root.Q<Label>("LayoutVerticalLabel"  ));

            _buttonLayoutPaddingHorizontalTypeValue      = root.Q<Button>("ButtonValueTypeLayoutHorizontalValue"     );
            _buttonLayoutPaddingHorizontalTypePercentage = root.Q<Button>("ButtonValueTypeLayoutHorizontalPercentage");

            switch (goo.LayoutHorizontalValue.Type)
            {
                case ValueType.VALUE     : _buttonLayoutPaddingHorizontalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonLayoutPaddingHorizontalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutPaddingHorizontalTypeValue.clicked += () =>
            {
                _buttonLayoutPaddingHorizontalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutPaddingHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (    goo.LayoutHorizontalValue.Type == ValueType.VALUE)
                    return;

                goo.LayoutHorizontalValue.Type = ValueType.VALUE;
                goo.LayoutHorizontalValue.Float = (goo.LayoutHorizontalValue.Float / 100f) * goo.RectTransform.rect.width;
                Validate();
            };

            _buttonLayoutPaddingHorizontalTypePercentage.clicked += () =>
            {
                _buttonLayoutPaddingHorizontalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutPaddingHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.LayoutHorizontalValue.Type == ValueType.PERCENTAGE)
                    return;

                goo.LayoutHorizontalValue.Type = ValueType.PERCENTAGE;
                goo.LayoutHorizontalValue.Float = (goo.LayoutHorizontalValue.Float / goo.RectTransform.rect.width) * 100f;
                Validate();
            };

            _buttonLayoutPaddingHorizontalEdges = root.Q<Button>("ButtonLayoutHorizontalPadding");

            if (goo.LayoutHorizontalPadEdges)
                _buttonLayoutPaddingHorizontalEdges.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonLayoutPaddingHorizontalEdges.clicked += () =>
            {
                if (goo.LayoutHorizontalPadEdges)
                {
                    _buttonLayoutPaddingHorizontalEdges.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    goo.LayoutHorizontalPadEdges = false;
                    Validate();
                    return;
                }

                _buttonLayoutPaddingHorizontalEdges.AddToClassList(TOGGLE_BUTTON_PRESSED);
                goo.LayoutHorizontalPadEdges = true;
                Validate();
            };
            
            _buttonLayoutPaddingVerticalTypeValue      = root.Q<Button>("ButtonValueTypeLayoutVerticalValue"     );
            _buttonLayoutPaddingVerticalTypePercentage = root.Q<Button>("ButtonValueTypeLayoutVerticalPercentage");

            switch (goo.LayoutVerticalValue.Type)
            {
                case ValueType.VALUE     : _buttonLayoutPaddingVerticalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case ValueType.PERCENTAGE: _buttonLayoutPaddingVerticalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutPaddingVerticalTypeValue.clicked += () =>
            {
                _buttonLayoutPaddingVerticalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutPaddingVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.LayoutVerticalValue.Type == ValueType.VALUE)
                    return;

                goo.LayoutVerticalValue.Type = ValueType.VALUE;
                goo.LayoutVerticalValue.Float = (goo.LayoutVerticalValue.Float / 100f) * goo.RectTransform.rect.height;
                Validate();
            };

            _buttonLayoutPaddingVerticalTypePercentage.clicked += () =>
            {
                _buttonLayoutPaddingVerticalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutPaddingVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                if (goo.LayoutVerticalValue.Type == ValueType.PERCENTAGE)
                    return;

                goo.LayoutVerticalValue.Type = ValueType.PERCENTAGE;
                goo.LayoutVerticalValue.Float = (goo.LayoutVerticalValue.Float / goo.RectTransform.rect.height) * 100f;
                Validate();
            };

            _buttonLayoutPaddingVerticalEdges = root.Q<Button>("ButtonLayoutVerticalPadding");

            if (goo.LayoutVerticalPadEdges)
                _buttonLayoutPaddingVerticalEdges.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonLayoutPaddingVerticalEdges.clicked += () =>
            {
                if (goo.LayoutVerticalPadEdges)
                {
                    _buttonLayoutPaddingVerticalEdges.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    goo.LayoutVerticalPadEdges = false;
                    Validate();
                    return;
                }

                _buttonLayoutPaddingVerticalEdges.AddToClassList(TOGGLE_BUTTON_PRESSED);
                goo.LayoutVerticalPadEdges = true;
                Validate();
            };
        }

        private void CreateInspectorLayoutMode(Goo goo, VisualElement root)
        {
            _buttonLayoutModeHorizontalBounds = root.Q<Button>("ButtonLayoutModeHorizontalBounds");
            _buttonLayoutModeHorizontalPivot  = root.Q<Button>("ButtonLayoutModeHorizontalPivot");

            switch (goo.LayoutHorizontalMode)
            {
                case LayoutMode.BOUNDS: _buttonLayoutModeHorizontalBounds.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case LayoutMode.PIVOT : _buttonLayoutModeHorizontalPivot .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutModeHorizontalBounds.clicked += () =>
            {
                if (goo.LayoutHorizontalMode == LayoutMode.BOUNDS)
                    return;

                _buttonLayoutModeHorizontalBounds.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutModeHorizontalPivot .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontalMode = LayoutMode.BOUNDS;
                Validate();
            };

            _buttonLayoutModeHorizontalPivot.clicked += () =>
            {
                if (goo.LayoutHorizontalMode == LayoutMode.PIVOT)
                    return;

                _buttonLayoutModeHorizontalPivot .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutModeHorizontalBounds.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutHorizontalMode = LayoutMode.PIVOT;
                Validate();
            };

            _buttonLayoutModeVerticalBounds = root.Q<Button>("ButtonLayoutModeVerticalBounds");
            _buttonLayoutModeVerticalPivot  = root.Q<Button>("ButtonLayoutModeVerticalPivot");

            switch (goo.LayoutVerticalMode)
            {
                case LayoutMode.BOUNDS: _buttonLayoutModeVerticalBounds.AddToClassList(TOGGLE_BUTTON_PRESSED); break;
                case LayoutMode.PIVOT : _buttonLayoutModeVerticalPivot .AddToClassList(TOGGLE_BUTTON_PRESSED); break;
            }

            _buttonLayoutModeVerticalBounds.clicked += () =>
            {
                if (goo.LayoutVerticalMode == LayoutMode.BOUNDS)
                    return;

                _buttonLayoutModeVerticalBounds.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutModeVerticalPivot .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVerticalMode = LayoutMode.BOUNDS;
                Validate();
            };

            _buttonLayoutModeVerticalPivot.clicked += () =>
            {
                if (goo.LayoutVerticalMode == LayoutMode.PIVOT)
                    return;

                _buttonLayoutModeVerticalPivot .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonLayoutModeVerticalBounds.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                goo.LayoutVerticalMode = LayoutMode.PIVOT;
                Validate();
            };
        }
    }
}
#endif