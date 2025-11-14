using System;
using UnityEngine;

namespace Gooey
{
    [Serializable]
    public class Value
    {
        public bool Dirty = true;
        public static float DirtyThreshold = 0.000001f;

        public float Float
        {
            get => _float;
            set
            {
                Dirty = Mathf.Abs(value - _float) > DirtyThreshold;
                _float = value;
            }
        }
        [SerializeField] private float _float = 0f;

        public ValueType Type
        {
            get => _type;
            set
            {
                Dirty = _type != value;
                _type = value;
            }
        }
        [SerializeField] public ValueType _type = ValueType.PERCENTAGE;

        public Value(ValueType type, float @float)
        {
            _type = type;
            _float = @float;

            Dirty = true;
        }
    }
}