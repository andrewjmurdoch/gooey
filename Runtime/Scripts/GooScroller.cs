using UnityEngine;

namespace Gooey
{
    [ExecuteInEditMode]
    public class GooScrollbarHorizontal : MonoBehaviour
    {
        [SerializeField] private Goo _gooThumb      = null;
        [SerializeField] private Goo _gooTrack      = null;
        [SerializeField] private Goo _gooScrollable = null;

        [SerializeField] private float _normal = 0f;

        public void Scroll(float normal)
        {
            if (!_gooScrollable.GetReferenceSizeHorizontal(out Goo gooScrollableReference))
                return;

            float paddingThumb = ((_gooThumb.Width / 2f) / _gooTrack.Width) * 100f;
            _gooThumb.PositionHorizontalValue.Float = Mathf.Lerp(-50 + paddingThumb, 50f - paddingThumb, normal);

            float max = Mathf.Max(0f, _gooScrollable.Width - gooScrollableReference.Width) / _gooScrollable.Scale.x;
            _gooScrollable.PositionHorizontalValue.Float = Mathf.Lerp(0, -max, normal);
        }

        private void Update()
        {
            _normal = Mathf.Clamp01(_normal);
            Scroll(_normal);
        }
    }
}
