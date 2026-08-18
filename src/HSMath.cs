namespace Hyeseong.Mathematics
{
    public static class HSMath
    {
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        public static float Normalize(float value)
        {
            if (value > 0f) return 1f;
            if (value < 0f) return -1f;
            
            return 0f;
        }
        public static int FloorToInt(float value)
        {
            int intValue = (int)value;
            return (value < intValue)? intValue - 1 : intValue;
        }
        public static int CeilToInt(float value)
        {
            int intValue = (int)value;
            return (value > intValue)? intValue + 1 : intValue;
        }
        public static bool IsBetweenInclusive(float value, float min, float max)
        {
            return (min <= value) && (value <= max);
        }
        public static bool IsBetweenExclusive(float value, float min, float max)
        {
            return (min < value) && (value < max);
        }
    }
}