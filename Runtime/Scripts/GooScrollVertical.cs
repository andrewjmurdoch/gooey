using UnityEngine;

namespace Gooey
{
    [ExecuteInEditMode]
    public class GooScrollVertical : MonoBehaviour
    {
        [SerializeField] private Goo _gooScrollThumb = null;
        [SerializeField] private Goo _gooScrollTrack = null;
        [SerializeField] private Goo _gooScrollable  = null;

        [SerializeField] private float _normal = 0f;

        public void Scroll(float normal)
        {
            if (_gooScrollThumb == null || _gooScrollTrack == null || _gooScrollable == null)
                return;

            if (!_gooScrollable.GetReferenceSizeVertical(out Goo gooScrollableReference))
                return;

            float difference = Mathf.Max(0f, _gooScrollable.Height - gooScrollableReference.Height);

            float thumbScale = (1f - (difference / gooScrollableReference.Height)) * 100f;
            _gooScrollThumb.SizeVerticalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollThumb.SizeVerticalValue.Float = Mathf.Max(thumbScale, 5f);

            float thumbPadding = ((_gooScrollThumb.Height / 2f) / _gooScrollTrack.Height) * 100f;
            _gooScrollThumb.PositionVerticalAlignment   = AlignmentVertical.CENTRE;
            _gooScrollThumb.PositionVerticalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollThumb.PositionVerticalValue.Float = Mathf.Lerp(50 - thumbPadding, -50f + thumbPadding, normal);

            float scrollablePosition = (difference / gooScrollableReference.Height) * 100f;
            _gooScrollable.PositionVerticalAlignment   = AlignmentVertical.TOP;
            _gooScrollable.PositionVerticalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollable.PositionVerticalValue.Float = Mathf.Lerp(0, -scrollablePosition, normal);
        }

        private void Update()
        {
            _normal = Mathf.Clamp01(_normal);
            Scroll(_normal);
        }
    }
}
