// [recovered] Coffee.UIEffect v3.0 (MIT, mob-sakai) - from the original ISIL (Packer.txt)
using UnityEngine;

namespace Coffee.UIExtensions
{
    public static class Packer
    {
        const int PRECISION = (1 << 12) - 1; // 4095, the shader unpacks with % 4096 / 4095

        /// Two values in [0, 1] as one float: 12 bits each (y in the high bits).
        public static float ToFloat(float x, float y)
        {
            x = x < 0 ? 0 : 1 < x ? 1 : x;
            y = y < 0 ? 0 : 1 < y ? 1 : y;
            return (Mathf.FloorToInt(y * PRECISION) << 12) + Mathf.FloorToInt(x * PRECISION);
        }

        public static float ToFloat(Vector2 factor) => ToFloat(factor.x, factor.y);
    }
}
