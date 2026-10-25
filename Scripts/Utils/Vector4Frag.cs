using UnityEngine;

namespace JANOARG.Shared.Utils
{
    public struct Vector4Frag
    {
        private float? x { get;}
        private float? y { get;}
        private float? z { get;}
        private float? w { get;}

        public Vector4Frag(float? x = null, float? y = null, float? z = null, float? w = null)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static Vector4 operator *(Vector4 left, Vector4Frag right)
        {
            if (right.x.HasValue) left.x = right.x.Value;
            if (right.y.HasValue) left.y = right.y.Value;
            if (right.z.HasValue) left.z = right.z.Value;
            if (right.w.HasValue) left.w = right.w.Value;

            return left;
        }
        
        // Multiply a Unity Color with a Vector4Frag
        public static Color operator *(Color left, Vector4Frag right)
        {
            return new Color(
                right.x ?? left.r,  // Override red if x is defined
                right.y ?? left.g,  // Override green if y is defined
                right.z ?? left.b,  // Override blue if z is defined
                right.w ?? left.a   // Override alpha if w is defined
            );
        }
    }
}