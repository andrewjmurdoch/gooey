#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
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

        private struct FloatFieldDraggable
        {
            public Label Label;
            public FloatField FloatField;
            public FieldMouseDragger<float> FieldMouseDragger;

            public FloatFieldDraggable(FloatField floatField, Label label, Action<float> callback)
            {
                Label = label;
                FloatField = floatField;
                FloatField.RegisterValueChangedCallback((ChangeEvent<float> changeEvent) =>
                {
                    callback?.Invoke(changeEvent.newValue);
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

        public override VisualElement CreateInspectorGUI()
        {
            _root = new VisualElement();

            _inspectorParentless = CreateInspectorParentless();
            _inspector = CreateInspector();

            _root.Add(_inspectorParentless);
            _root.Add(_inspector);

            for (int i = 0; i < _parent.Length; i++)
            {
                if (_parent[i] == null)
                    continue;

                _inspector.style.display = DisplayStyle.Flex;
                return _root;
            }

            _inspector.style.display = DisplayStyle.None;
            return _root;
        }

        private VisualElement CreateInspector()
        {
            VisualElement root = new VisualElement();

            VisualTreeAsset inspectorDefault = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.veryevildemons.gooey/Editor/Resources/goo.uxml");
            inspectorDefault.CloneTree(root);

            CreateInspectorFoldout(root, "Pivot"       , _goo.Any(goo => goo.Inspector.FoldoutPivot       ), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutPivot        = value; }); });
            CreateInspectorFoldout(root, "Position"    , _goo.Any(goo => goo.Inspector.FoldoutPosition    ), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutPosition     = value; }); });
            CreateInspectorFoldout(root, "Size"        , _goo.Any(goo => goo.Inspector.FoldoutSize        ), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutSize         = value; }); });
            CreateInspectorFoldout(root, "SizeMatching", _goo.Any(goo => goo.Inspector.FoldoutSizeMatching), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutSizeMatching = value; }); });
            CreateInspectorFoldout(root, "Constraints" , _goo.Any(goo => goo.Inspector.FoldoutConstraints ), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutConstraints  = value; }); });
            CreateInspectorFoldout(root, "Layout"      , _goo.Any(goo => goo.Inspector.FoldoutLayout      ), (bool value) => { Array.ForEach(_goo, (Goo goo) => { goo.Inspector.FoldoutLayout       = value; }); });

            //CreateDefaultInspectorFoldout     (root);
            //CreateInspectorTransform          (goo, root);
            CreateInspectorPivot              (root);
            CreateInspectorPositionAlignment  (root);
            CreateInspectorPosition           (root);
            CreateInspectorPositionConstraints(root);
            CreateInspectorSizeType           (root);
            CreateInspectorSize               (root);
            CreateInspectorSizeConstraints    (root);
            CreateInspectorSizeMatching       (root);
            CreateInspectorLayoutType         (root);
            CreateInspectorLayoutAlignment    (root);
            CreateInspectorLayoutPadding      (root);
            CreateInspectorLayoutMode         (root);

            Validate();

            return root;
        }

        private VisualElement CreateInspectorParentless()
        {
            VisualElement root = new VisualElement();

            VisualTreeAsset inspectorParentless = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.veryevildemons.gooey/Editor/Resources/gooParentless.uxml");
            inspectorParentless.CloneTree(root);

            Button buttonAddChildGoo = root.Q<Button>("ButtonAddChildGoo");
            buttonAddChildGoo.clicked += () =>
            {
                Goo child = null;
                for (int i = 0; i < _goo.Length; i++)
                {
                    GameObject gameObjectChild = new GameObject("Goo");
                    gameObjectChild.transform.SetParent(_goo[i].RectTransform);

                    child = gameObjectChild.AddComponent<Goo>();
                    child.RectTransform.localPosition = Vector3.zero;
                    child.RectTransform.localScale = Vector3.one;
                    child.RectTransform.rotation = _goo[i].Rotation;

                    if (!Application.isPlaying)
                        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
                }
                if (child != null)
                    Selection.activeGameObject = child.gameObject;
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

        private void CreateInspectorFoldout(VisualElement root, string name, bool initial, Action<bool> callback)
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
                if (visualElementContainerFoldout.style.display == DisplayStyle.Flex)
                {
                    In();
                    callback?.Invoke(false);
                    return;
                }

                Out();
                callback?.Invoke(true);
            };
        }

        private void CreateInspectorPivot(VisualElement root)
        {
            _floatFieldDraggablePivotHorizontal = new FloatFieldDraggable(
                root.Q<FloatField>("PivotHorizontalFloatField"), 
                root.Q<Label>     ("PivotHorizontalLabel"     ),
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PivotHorizontal = Mathf.Clamp(value, -1, 1);
                });

            _floatFieldDraggablePivotVertical = new FloatFieldDraggable(
                root.Q<FloatField>("PivotVerticalFloatField"), 
                root.Q<Label>     ("PivotVerticalLabel"     ),
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PivotVertical = Mathf.Clamp(value, -1, 1);
                });

            _sliderPivotHorizontal = root.Q<Slider>("PivotHorizontalSlider");
            _sliderPivotHorizontal.RegisterValueChangedCallback((ChangeEvent<float> changeEvent) =>
            {
                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PivotHorizontal = Mathf.Clamp(changeEvent.newValue, -1, 1);
            });
            
            _sliderPivotVertical   = root.Q<Slider>("PivotVerticalSlider"  );
            _sliderPivotVertical.RegisterValueChangedCallback((ChangeEvent<float> changeEvent) =>
            {
                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PivotVertical = Mathf.Clamp(changeEvent.newValue, -1, 1);
            });
        }

        private void CreateInspectorPositionAlignment(VisualElement root)
        {
            _buttonPositionAlignmentHorizontalLeft   = root.Q<Button>("ButtonAlignmentHorizontalLeft"  );
            _buttonPositionAlignmentHorizontalCentre = root.Q<Button>("ButtonAlignmentHorizontalCentre");
            _buttonPositionAlignmentHorizontalRight  = root.Q<Button>("ButtonAlignmentHorizontalRight" );

            bool alignmentHorizontalLeft   = _goo.All(goo => goo.PositionHorizontalAlignment == AlignmentHorizontal.LEFT  );
            bool alignmentHorizontalCentre = _goo.All(goo => goo.PositionHorizontalAlignment == AlignmentHorizontal.CENTRE);
            bool alignmentHorizontalRight  = _goo.All(goo => goo.PositionHorizontalAlignment == AlignmentHorizontal.RIGHT );
            if (alignmentHorizontalLeft)
                _buttonPositionAlignmentHorizontalLeft  .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (alignmentHorizontalCentre)
                _buttonPositionAlignmentHorizontalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (alignmentHorizontalRight)
                _buttonPositionAlignmentHorizontalRight .AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonPositionAlignmentHorizontalLeft.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalLeft  .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionHorizontalAlignment = AlignmentHorizontal.LEFT;
                }
                Validate();
            };

            _buttonPositionAlignmentHorizontalCentre.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalCentre.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalRight .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionHorizontalAlignment = AlignmentHorizontal.CENTRE;
                }
                Validate();
            };

            _buttonPositionAlignmentHorizontalRight.clicked += () =>
            {
                _buttonPositionAlignmentHorizontalRight .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalLeft  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentHorizontalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionHorizontalAlignment = AlignmentHorizontal.RIGHT;
                }
                Validate();
            };

            _buttonPositionAlignmentVerticalTop    = root.Q<Button>("ButtonAlignmentVerticalTop"   );
            _buttonPositionAlignmentVerticalCentre = root.Q<Button>("ButtonAlignmentVerticalCentre");
            _buttonPositionAlignmentVerticalBottom = root.Q<Button>("ButtonAlignmentVerticalBottom");

            bool alignmentVerticalTop    = _goo.All(goo => goo.PositionVerticalAlignment == AlignmentVertical.TOP   );
            bool alignmentVerticalCentre = _goo.All(goo => goo.PositionVerticalAlignment == AlignmentVertical.CENTRE);
            bool alignmentVerticalBottom = _goo.All(goo => goo.PositionVerticalAlignment == AlignmentVertical.BOTTOM);
            if (alignmentVerticalTop)
                _buttonPositionAlignmentVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (alignmentVerticalCentre)
                _buttonPositionAlignmentVerticalCentre.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (alignmentVerticalBottom)
                _buttonPositionAlignmentVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonPositionAlignmentVerticalTop.clicked += () =>
            {
                _buttonPositionAlignmentVerticalTop   .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionVerticalAlignment = AlignmentVertical.TOP;
                }
                Validate();
            };

            _buttonPositionAlignmentVerticalCentre.clicked += () =>
            {
                _buttonPositionAlignmentVerticalCentre.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionVerticalAlignment = AlignmentVertical.CENTRE;
                }
                Validate();
            };

            _buttonPositionAlignmentVerticalBottom.clicked += () =>
            {
                _buttonPositionAlignmentVerticalBottom.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonPositionAlignmentVerticalCentre.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    _goo[i].PositionVerticalAlignment = AlignmentVertical.BOTTOM;
                }
                Validate();
            };
        }

        private void CreateInspectorPosition(VisualElement root)
        {
            _floatFieldDraggablePositionHorizontal = new FloatFieldDraggable(
                root.Q<FloatField>("PositionHorizontalFloatField"),
                root.Q<Label>     ("PositionHorizontalLabel"),
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionHorizontalValue.Float = value;
                });
            _floatFieldDraggablePositionVertical = new FloatFieldDraggable(
                root.Q<FloatField>("PositionVerticalFloatField"),
                root.Q<Label>     ("PositionVerticalLabel"),
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionVerticalValue.Float = value;
                });

            _buttonPositionHorizontalTypeValue      = root.Q<Button>("ButtonValueTypePositionHorizontalValue"     );
            _buttonPositionHorizontalTypePercentage = root.Q<Button>("ButtonValueTypePositionHorizontalPercentage");

            bool valueTypeValue      = _goo.All(goo => goo.PositionHorizontalValue.Type == ValueType.VALUE);
            bool valueTypePercentage = _goo.All(goo => goo.PositionHorizontalValue.Type == ValueType.PERCENTAGE);
            if (valueTypeValue)
                _buttonPositionHorizontalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypePercentage)
                _buttonPositionHorizontalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonPositionHorizontalTypeValue.clicked += () =>
            {
                _buttonPositionHorizontalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    if (    _goo[i].PositionHorizontalValue.Type == ValueType.VALUE 
                        || !_goo[i].GetReferencePositionHorizontal(out Goo reference))
                        continue;
                    
                    _goo[i].PositionHorizontalValue.Type = ValueType.VALUE;
                    _goo[i].PositionHorizontalValue.Float = (_goo[i].PositionHorizontalValue.Float / 100f) * reference.RectTransform.rect.width;
                }
                Validate();
            };

            _buttonPositionHorizontalTypePercentage.clicked += () =>
            {
                _buttonPositionHorizontalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    if (    _goo[i].PositionHorizontalValue.Type == ValueType.PERCENTAGE
                        || !_goo[i].GetReferencePositionHorizontal(out Goo reference))
                        return;

                    _goo[i].PositionHorizontalValue.Type = ValueType.PERCENTAGE;
                    _goo[i].PositionHorizontalValue.Float = (_goo[i].PositionHorizontalValue.Float / reference.RectTransform.rect.width) * 100f;
                }
                Validate();
            };

            _buttonPositionVerticalTypeValue      = root.Q<Button>("ButtonValueTypePositionVerticalValue"     );
            _buttonPositionVerticalTypePercentage = root.Q<Button>("ButtonValueTypePositionVerticalPercentage");

            valueTypeValue      = _goo.All(goo => goo.PositionVerticalValue.Type == ValueType.VALUE);
            valueTypePercentage = _goo.All(goo => goo.PositionVerticalValue.Type == ValueType.PERCENTAGE);
            if (valueTypeValue)
                _buttonPositionVerticalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypePercentage)
                _buttonPositionVerticalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonPositionVerticalTypeValue.clicked += () =>
            {
                _buttonPositionVerticalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    if (    _goo[i].PositionVerticalValue.Type == ValueType.VALUE
                        || !_goo[i].GetReferencePositionVertical(out Goo reference))
                        return;

                    _goo[i].PositionVerticalValue.Type = ValueType.VALUE;
                    _goo[i].PositionVerticalValue.Float = (_goo[i].PositionVerticalValue.Float / 100f) * reference.RectTransform.rect.height;
                }
                Validate();
            };

            _buttonPositionVerticalTypePercentage.clicked += () =>
            {
                _buttonPositionVerticalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonPositionVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    if (    _goo[i].PositionVerticalValue.Type == ValueType.PERCENTAGE
                        || !_goo[i].GetReferencePositionVertical(out Goo reference))
                        return;

                    _goo[i].PositionVerticalValue.Type = ValueType.PERCENTAGE;
                    _goo[i].PositionVerticalValue.Float = (_goo[i].PositionVerticalValue.Float / reference.RectTransform.rect.height) * 100f;
                }
                Validate();
            };
        }

        private void CreateInspectorPositionConstraints(VisualElement root)
        {
            _buttonConstraintsPositionHorizontalLeft  = root.Q<Button>("ButtonPositionConstraintHorizontalLeft" );
            _buttonConstraintsPositionHorizontalBoth  = root.Q<Button>("ButtonPositionConstraintHorizontalBoth" );
            _buttonConstraintsPositionHorizontalRight = root.Q<Button>("ButtonPositionConstraintHorizontalRight");

            bool positionConstraintHorizontalLeft  = _goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.LEFT );
            bool positionConstraintHorizontalBoth  = _goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.BOTH );
            bool positionConstraintHorizontalRight = _goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.RIGHT);
            if (positionConstraintHorizontalLeft)
                _buttonConstraintsPositionHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintHorizontalBoth)
                _buttonConstraintsPositionHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintHorizontalRight)
                _buttonConstraintsPositionHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonConstraintsPositionHorizontalLeft.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.LEFT))
                {
                    _buttonConstraintsPositionHorizontalLeft.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalLeft .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                
                    for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.LEFT;

                Validate();
            };

            _buttonConstraintsPositionHorizontalBoth.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.BOTH))
                {
                    _buttonConstraintsPositionHorizontalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalBoth .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.BOTH;

                Validate();
            };

            _buttonConstraintsPositionHorizontalRight.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintHorizontal == PositionConstraintHorizontal.RIGHT))
                {
                    _buttonConstraintsPositionHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionHorizontalRight.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                
                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintHorizontal = PositionConstraintHorizontal.RIGHT;

                Validate();
            };

            _buttonConstraintsPositionVerticalTop    = root.Q<Button>("ButtonPositionConstraintVerticalTop"   );
            _buttonConstraintsPositionVerticalBoth   = root.Q<Button>("ButtonPositionConstraintVerticalBoth"  );
            _buttonConstraintsPositionVerticalBottom = root.Q<Button>("ButtonPositionConstraintVerticalBottom");

            bool positionConstraintVerticalTop    = _goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.TOP   );
            bool positionConstraintVerticalBoth   = _goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.BOTH  );
            bool positionConstraintVerticalBottom = _goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.BOTTOM);
            if (positionConstraintVerticalTop)
                _buttonConstraintsPositionVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintVerticalBoth)
                _buttonConstraintsPositionVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintVerticalBottom)
                _buttonConstraintsPositionVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonConstraintsPositionVerticalTop.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.TOP))
                {
                    _buttonConstraintsPositionVerticalTop.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintVertical = PositionConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalTop   .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintVertical = PositionConstraintVertical.TOP;

                Validate();
            };

            _buttonConstraintsPositionVerticalBoth.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.BOTH))
                {
                    _buttonConstraintsPositionVerticalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintVertical = PositionConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalBoth  .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintVertical = PositionConstraintVertical.BOTH;

                Validate();
            };

            _buttonConstraintsPositionVerticalBottom.clicked += () =>
            {
                if (_goo.All(goo => goo.PositionConstraintVertical == PositionConstraintVertical.BOTTOM))
                {
                    _buttonConstraintsPositionVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].PositionConstraintVertical = PositionConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsPositionVerticalBottom.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsPositionVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].PositionConstraintVertical = PositionConstraintVertical.BOTTOM;

                Validate();
            };
        }

        private void CreateInspectorSizeType(VisualElement root)
        {
            _buttonSizeTypeHorizontalExpand = root.Q<Button>("ButtonSizeHorizontalExpand");
            _buttonSizeTypeHorizontalShrink = root.Q<Button>("ButtonSizeHorizontalShrink");

            bool sizeHorizontalExpand = _goo.All(goo => goo.SizeHorizontal == Size.EXPAND);
            bool sizeHorizontalShrink = _goo.All(goo => goo.SizeHorizontal == Size.SHRINK);

            if (sizeHorizontalExpand)
                _buttonSizeTypeHorizontalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (sizeHorizontalShrink)
                _buttonSizeTypeHorizontalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonSizeTypeHorizontalExpand.clicked += () =>
            {
                _buttonSizeTypeHorizontalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeHorizontalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeHorizontal = Size.EXPAND;

                Validate();
            };

            _buttonSizeTypeHorizontalShrink.clicked += () =>
            {
                _buttonSizeTypeHorizontalShrink.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeHorizontalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                
                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeHorizontal = Size.SHRINK;

                Validate();
            };

             _buttonSizeTypeVerticalExpand = root.Q<Button>("ButtonSizeVerticalExpand");
             _buttonSizeTypeVerticalShrink = root.Q<Button>("ButtonSizeVerticalShrink");

            bool sizeVerticalExpand = _goo.All(goo => goo.SizeVertical == Size.EXPAND);
            bool sizeVerticalShrink = _goo.All(goo => goo.SizeVertical == Size.SHRINK);

            if (sizeVerticalExpand)
                _buttonSizeTypeVerticalExpand.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (sizeVerticalShrink)
                _buttonSizeTypeVerticalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonSizeTypeVerticalExpand.clicked += () =>
            {
                _buttonSizeTypeVerticalExpand.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeVerticalShrink.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeVertical = Size.EXPAND;

                Validate();
            };

            _buttonSizeTypeVerticalShrink.clicked += () =>
            {
                _buttonSizeTypeVerticalShrink.AddToClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeTypeVerticalExpand.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeVertical = Size.SHRINK;

                Validate();
            };
        }

        private void CreateInspectorSize(VisualElement root)
        {
            _floatFieldDraggableSizeHorizontal = new FloatFieldDraggable(
                root.Q<FloatField>("SizeHorizontalFloatField"), 
                root.Q<Label>     ("SizeHorizontalLabel"     ), 
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeHorizontalValue.Float = value;
                });
            _floatFieldDraggableSizeVertical   = new FloatFieldDraggable(
                root.Q<FloatField>("SizeVerticalFloatField"), 
                root.Q<Label>     ("SizeVerticalLabel"     ), 
                (float value) =>
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeVerticalValue.Float = value;
                });

            _buttonSizeHorizontalTypeValue      = root.Q<Button>("ButtonValueTypeSizeHorizontalValue"     );
            _buttonSizeHorizontalTypePercentage = root.Q<Button>("ButtonValueTypeSizeHorizontalPercentage");
            _buttonSizeHorizontalTypeDelta      = root.Q<Button>("ButtonValueTypeSizeHorizontalDelta"     );

            bool valueTypeValue      = _goo.All(goo => goo.SizeHorizontalValue.Type == ValueType.VALUE     );
            bool valueTypePercentage = _goo.All(goo => goo.SizeHorizontalValue.Type == ValueType.PERCENTAGE);
            bool valueTypeDelta      = _goo.All(goo => goo.SizeHorizontalValue.Type == ValueType.DELTA     );
            if (valueTypeValue)
                _buttonSizeHorizontalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypePercentage)
                _buttonSizeHorizontalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypeDelta)
                _buttonSizeHorizontalTypeDelta     .AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonSizeHorizontalTypeValue.clicked += () =>
            {
                _buttonSizeHorizontalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeHorizontalValue.Type == ValueType.VALUE
                        || !goo.GetReferenceSizeHorizontal(out Goo reference))
                        return;

                    switch (goo.SizeHorizontalValue.Type)
                    {
                        case ValueType.DELTA     : goo.SizeHorizontalValue.Float = reference.RectTransform.rect.width + goo.SizeHorizontalValue.Float; break;
                        case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = (reference.RectTransform.rect.width / 100f) * goo.SizeHorizontalValue.Float; break;
                    }
                    goo.SizeHorizontalValue.Type = ValueType.VALUE;
                }
                Validate();
            };

            _buttonSizeHorizontalTypePercentage.clicked += () =>
            {
                _buttonSizeHorizontalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeHorizontalValue.Type == ValueType.PERCENTAGE
                        || !goo.GetReferenceSizeHorizontal(out Goo reference))
                        return;

                    switch (goo.SizeHorizontalValue.Type)
                    {
                        case ValueType.VALUE: goo.SizeHorizontalValue.Float = (goo.SizeHorizontalValue.Float / reference.RectTransform.rect.width) * 100f; break;
                        case ValueType.DELTA: goo.SizeHorizontalValue.Float = ((reference.RectTransform.rect.width + goo.SizeHorizontalValue.Float) / reference.RectTransform.rect.width) * 100f; break;
                    }
                    goo.SizeHorizontalValue.Type = ValueType.PERCENTAGE;
                }
                Validate();
            };

            _buttonSizeHorizontalTypeDelta.clicked += () =>
            {
                _buttonSizeHorizontalTypeDelta     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeHorizontalValue.Type == ValueType.DELTA
                        || !goo.GetReferenceSizeHorizontal(out Goo reference))
                        return;

                    switch (goo.SizeHorizontalValue.Type)
                    {
                        case ValueType.VALUE     : goo.SizeHorizontalValue.Float = goo.SizeHorizontalValue.Float - reference.RectTransform.rect.width; break;
                        case ValueType.PERCENTAGE: goo.SizeHorizontalValue.Float = ((reference.RectTransform.rect.width / 100f) * goo.SizeHorizontalValue.Float) - reference.RectTransform.rect.width; break;
                    }
                    goo.SizeHorizontalValue.Type = ValueType.DELTA;
                }
                Validate();
            };

            _buttonSizeVerticalTypeValue      = root.Q<Button>("ButtonValueTypeSizeVerticalValue"     );
            _buttonSizeVerticalTypePercentage = root.Q<Button>("ButtonValueTypeSizeVerticalPercentage");
            _buttonSizeVerticalTypeDelta      = root.Q<Button>("ButtonValueTypeSizeVerticalDelta"     );

            valueTypeValue      = _goo.All(goo => goo.SizeVerticalValue.Type == ValueType.VALUE     );
            valueTypePercentage = _goo.All(goo => goo.SizeVerticalValue.Type == ValueType.PERCENTAGE);
            valueTypeDelta      = _goo.All(goo => goo.SizeVerticalValue.Type == ValueType.DELTA     );
            if (valueTypeValue)
                _buttonSizeVerticalTypeValue     .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypePercentage)
                _buttonSizeVerticalTypePercentage.AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (valueTypeDelta)
                _buttonSizeVerticalTypeDelta     .AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonSizeVerticalTypeValue.clicked += () =>
            {
                _buttonSizeVerticalTypeValue     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeVerticalValue.Type == ValueType.VALUE
                        || !goo.GetReferenceSizeVertical(out Goo reference))
                        return;

                    switch (goo.SizeVerticalValue.Type)
                    {
                        case ValueType.DELTA     : goo.SizeVerticalValue.Float = reference.RectTransform.rect.height + goo.SizeVerticalValue.Float; break;
                        case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = (reference.RectTransform.rect.height / 100f) * goo.SizeVerticalValue.Float; break;
                    }
                    goo.SizeVerticalValue.Type = ValueType.VALUE;
                }
                Validate();
            };

            _buttonSizeVerticalTypePercentage.clicked += () =>
            {
                _buttonSizeVerticalTypePercentage.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeDelta     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeVerticalValue.Type == ValueType.PERCENTAGE
                        || !goo.GetReferenceSizeVertical(out Goo reference))
                        return;

                    switch (goo.SizeVerticalValue.Type)
                    {
                        case ValueType.VALUE: goo.SizeVerticalValue.Float = (goo.SizeVerticalValue.Float / reference.RectTransform.rect.height) * 100f; break;
                        case ValueType.DELTA: goo.SizeVerticalValue.Float = ((reference.RectTransform.rect.height + goo.SizeVerticalValue.Float) / reference.RectTransform.rect.height) * 100f; break;
                    }
                    goo.SizeVerticalValue.Type = ValueType.PERCENTAGE;
                }
                Validate();
            };

            _buttonSizeVerticalTypeDelta.clicked += () =>
            {
                _buttonSizeVerticalTypeDelta     .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypePercentage.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalTypeValue     .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                {
                    Goo goo = _goo[i];

                    if (    goo.SizeVerticalValue.Type == ValueType.DELTA
                        || !goo.GetReferenceSizeVertical(out Goo reference))
                        return;

                    switch (goo.SizeVerticalValue.Type)
                    {
                        case ValueType.VALUE     : goo.SizeVerticalValue.Float = goo.SizeVerticalValue.Float - reference.RectTransform.rect.height; break;
                        case ValueType.PERCENTAGE: goo.SizeVerticalValue.Float = ((reference.RectTransform.rect.height / 100f) * goo.SizeVerticalValue.Float) - reference.RectTransform.rect.height; break;
                    }
                    goo.SizeVerticalValue.Type = ValueType.DELTA;
                }
                Validate();
            };

            _buttonSizeHorizontalChain = root.Q<Button>("ButtonSizeHorizontalChain");
            _buttonSizeVerticalChain   = root.Q<Button>("ButtonSizeVerticalChain");

            bool sizeChainingHorizontal = _goo.All(goo => goo.SizeChaining == SizeChaining.HORIZONTAL);
            bool sizeChainingVertical   = _goo.All(goo => goo.SizeChaining == SizeChaining.VERTICAL  );
            if (sizeChainingHorizontal)
                _buttonSizeVerticalChain  .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (sizeChainingVertical)
                _buttonSizeHorizontalChain.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonSizeHorizontalChain.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeChaining == SizeChaining.VERTICAL))
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeChaining = SizeChaining.NONE;

                    _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                    return;
                }

                for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeChaining = SizeChaining.VERTICAL;

                _buttonSizeHorizontalChain.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                Validate();
            };

            _buttonSizeVerticalChain.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeChaining == SizeChaining.HORIZONTAL))
                {
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeChaining = SizeChaining.NONE;

                    _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    _buttonSizeVerticalChain  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    Validate();
                    return;
                }

                for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeChaining = SizeChaining.HORIZONTAL;

                _buttonSizeVerticalChain  .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonSizeHorizontalChain.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                Validate();
            };

        }

        private void CreateInspectorSizeConstraints(VisualElement root)
        {
            _buttonConstraintsSizeHorizontalLeft  = root.Q<Button>("ButtonSizeConstraintHorizontalLeft" );
            _buttonConstraintsSizeHorizontalBoth  = root.Q<Button>("ButtonSizeConstraintHorizontalBoth" );
            _buttonConstraintsSizeHorizontalRight = root.Q<Button>("ButtonSizeConstraintHorizontalRight");

            bool positionConstraintHorizontalLeft  = _goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.LEFT );
            bool positionConstraintHorizontalBoth  = _goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.BOTH );
            bool positionConstraintHorizontalRight = _goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.RIGHT);
            if (positionConstraintHorizontalLeft)
                _buttonConstraintsSizeHorizontalLeft .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintHorizontalBoth)
                _buttonConstraintsSizeHorizontalBoth .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintHorizontalRight)
                _buttonConstraintsSizeHorizontalRight.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonConstraintsSizeHorizontalLeft.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.LEFT))
                {
                    _buttonConstraintsSizeHorizontalLeft.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalLeft .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                
                    for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.LEFT;

                Validate();
            };

            _buttonConstraintsSizeHorizontalBoth.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.BOTH))
                {
                    _buttonConstraintsSizeHorizontalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalBoth .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.BOTH;

                Validate();
            };

            _buttonConstraintsSizeHorizontalRight.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintHorizontal == SizeConstraintHorizontal.RIGHT))
                {
                    _buttonConstraintsSizeHorizontalRight.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeHorizontalRight.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalLeft .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeHorizontalBoth .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                
                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintHorizontal = SizeConstraintHorizontal.RIGHT;

                Validate();
            };

            _buttonConstraintsSizeVerticalTop    = root.Q<Button>("ButtonSizeConstraintVerticalTop"   );
            _buttonConstraintsSizeVerticalBoth   = root.Q<Button>("ButtonSizeConstraintVerticalBoth"  );
            _buttonConstraintsSizeVerticalBottom = root.Q<Button>("ButtonSizeConstraintVerticalBottom");

            bool positionConstraintVerticalTop    = _goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.TOP   );
            bool positionConstraintVerticalBoth   = _goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.BOTH  );
            bool positionConstraintVerticalBottom = _goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.BOTTOM);
            if (positionConstraintVerticalTop)
                _buttonConstraintsSizeVerticalTop   .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintVerticalBoth)
                _buttonConstraintsSizeVerticalBoth  .AddToClassList(TOGGLE_BUTTON_PRESSED);
            else if (positionConstraintVerticalBottom)
                _buttonConstraintsSizeVerticalBottom.AddToClassList(TOGGLE_BUTTON_PRESSED);

            _buttonConstraintsSizeVerticalTop.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.TOP))
                {
                    _buttonConstraintsSizeVerticalTop.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintVertical = SizeConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalTop   .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintVertical = SizeConstraintVertical.TOP;

                Validate();
            };

            _buttonConstraintsSizeVerticalBoth.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.BOTH))
                {
                    _buttonConstraintsSizeVerticalBoth.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                    
                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintVertical = SizeConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalBoth  .AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintVertical = SizeConstraintVertical.BOTH;

                Validate();
            };

            _buttonConstraintsSizeVerticalBottom.clicked += () =>
            {
                if (_goo.All(goo => goo.SizeConstraintVertical == SizeConstraintVertical.BOTTOM))
                {
                    _buttonConstraintsSizeVerticalBottom.RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                    for (int i = 0; i < _goo.Length; i++)
                        _goo[i].SizeConstraintVertical = SizeConstraintVertical.NONE;

                    Validate();
                    return;
                }

                _buttonConstraintsSizeVerticalBottom.AddToClassList     (TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalTop   .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);
                _buttonConstraintsSizeVerticalBoth  .RemoveFromClassList(TOGGLE_BUTTON_PRESSED);

                for (int i = 0; i < _goo.Length; i++)
                    _goo[i].SizeConstraintVertical = SizeConstraintVertical.BOTTOM;

                Validate();
            };
        }

        private void CreateInspectorSizeMatching(VisualElement root)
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

        private void CreateInspectorLayoutType(VisualElement root)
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

        private void CreateInspectorLayoutAlignment(VisualElement root)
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

        private void CreateInspectorLayoutPadding(VisualElement root)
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

        private void CreateInspectorLayoutMode(VisualElement root)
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