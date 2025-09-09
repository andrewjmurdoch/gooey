using System;

namespace Gooey
{
    public enum AlignmentHorizontal
    {
        CENTRE,
        LEFT,
        RIGHT
    }

    public enum AlignmentVertical
    {
        CENTRE,
        TOP,
        BOTTOM
    }

    public enum AlignmentLock
    {
        NONE,
        HORIZONTAL,
        VERTICAL
    }

    public enum PositionConstraintHorizontal
    {
        NONE,
        LEFT,
        RIGHT,
        BOTH
    }

    public enum PositionConstraintVertical
    {
        NONE,
        TOP,
        BOTTOM,
        BOTH
    }

    public enum Size
    {
        EXPAND,
        SHRINK
    }

    public enum SizeMatching
    {
        NONE,
        HORIZONTAL,
        VERTICAL,
        MIN,
        MAX
    }

    public enum SizeConstraintHorizontal
    {
        NONE,
        LEFT,
        RIGHT,
        BOTH
    }

    public enum SizeConstraintVertical
    {
        NONE,
        TOP,
        BOTTOM,
        BOTH
    }

    public enum SizeChaining
    {
        NONE,
        HORIZONTAL,
        VERTICAL,
    }

    public enum ValueType
    {
        PERCENTAGE,
        VALUE,
        DELTA
    }

    [Serializable]
    public class Value
    {
        public float Float = 0f;
        public ValueType Type = ValueType.PERCENTAGE;

        public Value(ValueType type, float @float)
        {
            Type = type;
            Float = @float;
        }
    }

    public enum Layout
    {
        NONE,
        SHRINK,
        EXPAND
    }

    public enum LayoutMode
    {
        BOUNDS,
        PIVOT
    }
}