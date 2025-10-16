using UnityEngine;

namespace Gooey
{
    [ExecuteInEditMode]
    public class GooScrollHorizontal : MonoBehaviour
    {
        [SerializeField] private Goo _gooScrollThumb = null;
        [SerializeField] private Goo _gooScrollTrack = null;
        [SerializeField] private Goo _gooScrollable  = null;

        [SerializeField] private float _normal = 0f;

        public void Scroll(float normal)
        {
            if (_gooScrollThumb == null || _gooScrollTrack == null || _gooScrollable == null)
                return;

            if (!_gooScrollable.GetReferenceSizeHorizontal(out Goo gooScrollableReference))
                return;

            float difference = Mathf.Max(0f, _gooScrollable.Width - gooScrollableReference.Width);

            float thumbScale = (1f - (difference / gooScrollableReference.Width)) * 100f;
            _gooScrollThumb.SizeHorizontalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollThumb.SizeHorizontalValue.Float = Mathf.Max(thumbScale, 5f);

            float thumbPadding = ((_gooScrollThumb.Width / 2f) / _gooScrollTrack.Width) * 100f;
            _gooScrollThumb.PositionHorizontalAlignment   = AlignmentHorizontal.CENTRE;
            _gooScrollThumb.PositionHorizontalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollThumb.PositionHorizontalValue.Float = Mathf.Lerp(-50 + thumbPadding, 50f - thumbPadding, normal);

            float scrollablePosition = (difference / gooScrollableReference.Width) * 100f;
            _gooScrollable.PositionHorizontalAlignment   = AlignmentHorizontal.LEFT;
            _gooScrollable.PositionHorizontalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollable.PositionHorizontalValue.Float = Mathf.Lerp(0, -scrollablePosition, normal);
        }

        private void Update()
        {
            _normal = Mathf.Clamp01(_normal);
            Scroll(_normal);
        }
    }
}
