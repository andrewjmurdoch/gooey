using UnityEngine;

namespace Gooey
{
    [ExecuteInEditMode]
    public class GooScrollVertical : MonoBehaviour
    {
        [SerializeField] private Goo _gooScrollThumb = null;
        [SerializeField] private Goo _gooScrollTrack = null;
        [SerializeField] private Goo _gooScrollable = null;

        [SerializeField, Range(0f, 1f)]
        public float Normal             = 0f;
        private float _previousNormal   = 0f;

        [SerializeField]
        public float Position           = 0f;
        private float _previousPosition = 0f;

        private float _total            = 0f;
        private float _previousTotal    = 0f;

        private const float MIN_THUMB_SCALE = 5f;

        private void Update()
        {
            Tick();
        }

        public void Tick()
        {
            if (_gooScrollThumb == null || _gooScrollTrack == null || _gooScrollable == null)
                return;

            if (!_gooScrollable.GetReferenceSizeVertical(out Goo gooScrollableReference))
                return;

            _total = Mathf.Max(0f, (_gooScrollable.RectTransform.rect.height) - gooScrollableReference.RectTransform.rect.height);

            // no scrollable area
            if (_total <= 0)
            {
                Position = 0f;
                Normal   = 0f;

                if (_total == _previousTotal)
                    return;

                TickScroll();
                return;
            }

            // total scrollable are has changed
            if (_total != _previousTotal)
            {
                Position = Mathf.Clamp  (Position, 0f, _total);
                Normal   = Mathf.Clamp01(Position / _total);

                TickScroll();
                return;
            }

            // scrollable has changed via position value
            if (Position != _previousPosition)
            {
                // update position, and update normal based on position
                Position = Mathf.Clamp  (Position, 0f, _total);
                Normal   = Mathf.Clamp01(Position / _total);

                TickScroll();
                return;
            }

            // scrollable has changed via normal value
            if (Normal != _previousNormal)
            {
                // update normal, and update position based on normal
                Normal   = Mathf.Clamp01(Normal);
                Position = Normal * _total;

                TickScroll();
                return;
            }
        }

        private void TickScroll()
        {
            if (_gooScrollThumb == null || _gooScrollTrack == null || _gooScrollable == null)
                return;

            if (!_gooScrollable.GetReferenceSizeVertical(out Goo gooScrollableReference))
                return;

            // scale thumb in accordance to total scrollable area
            float thumbScale = (1f - (_total / gooScrollableReference.RectTransform.rect.height)) * 100f;
            _gooScrollThumb.SizeVerticalValue.Type = ValueType.PERCENTAGE;
            _gooScrollThumb.SizeVerticalValue.Float = Mathf.Max(thumbScale, MIN_THUMB_SCALE);
            _gooScrollThumb.Tick(true);

            // position thumb in accordance with normalized position / total
            float thumbPadding = ((_gooScrollThumb.Height / 2f) / _gooScrollTrack.Height) * 100f;
            _gooScrollThumb.PositionVerticalAlignment   = AlignmentVertical.CENTRE;
            _gooScrollThumb.PositionVerticalValue.Type  = ValueType.PERCENTAGE;
            _gooScrollThumb.PositionVerticalValue.Float = Mathf.Lerp(50f - thumbPadding, -50f + thumbPadding, Normal);

            // position scrollable
            _gooScrollable.PositionVerticalAlignment   = AlignmentVertical.TOP;
            _gooScrollable.PositionVerticalValue.Type  = ValueType.VALUE;
            _gooScrollable.PositionVerticalValue.Float = -Position;

            // update previous values
            _previousNormal   = Normal;
            _previousPosition = Position;
            _previousTotal    = _total;
        }
    }
}
