using UnityEngine;

namespace SnowballBattleRoyale.Domain
{
    /// <summary>
    /// How cold hands spoil aim. Below the threshold throws go exactly where the thrower looks;
    /// from the threshold up they scatter within a cone that widens with cold.
    /// </summary>
    public sealed class ThrowAccuracy
    {
        private readonly float _coldThreshold;
        private readonly float _spreadAtThreshold;
        private readonly float _spreadAtMaxCold;

        public ThrowAccuracy(float coldThreshold, float spreadAtThreshold, float spreadAtMaxCold)
        {
            _coldThreshold = coldThreshold;
            _spreadAtThreshold = spreadAtThreshold;
            _spreadAtMaxCold = spreadAtMaxCold;
        }

        /// <summary>Half-angle of the scatter cone, in degrees, for a cold percentage (0-100).</summary>
        public float SpreadDegrees(float cold)
        {
            if (cold < _coldThreshold)
            {
                return 0f;
            }

            float t = Mathf.Clamp01((cold - _coldThreshold) / Mathf.Max(1e-4f, PlayerStats.MaxCold - _coldThreshold));
            return Mathf.Lerp(_spreadAtThreshold, _spreadAtMaxCold, t);
        }

        /// <summary>
        /// Picks a direction inside a cone of <paramref name="spreadDegrees"/> around
        /// <paramref name="aim"/>. The two 0-1 inputs are random numbers supplied by the caller,
        /// which keeps this deterministic and testable; the square root spreads samples evenly
        /// over the cone's cross-section instead of bunching them at the centre.
        /// </summary>
        public static Vector3 Deviate(Vector3 aim, float spreadDegrees, float radius01, float angle01)
        {
            Vector3 forward = aim.normalized;
            if (spreadDegrees <= 0f)
            {
                return forward;
            }

            Vector3 reference = Mathf.Abs(Vector3.Dot(forward, Vector3.up)) > 0.99f ? Vector3.right : Vector3.up;
            Vector3 right = Vector3.Cross(reference, forward).normalized;
            Vector3 up = Vector3.Cross(forward, right);

            float offset = spreadDegrees * Mathf.Sqrt(Mathf.Clamp01(radius01)) * Mathf.Deg2Rad;
            float around = Mathf.Clamp01(angle01) * Mathf.PI * 2f;
            Vector3 sideways = (right * Mathf.Cos(around)) + (up * Mathf.Sin(around));

            return ((forward * Mathf.Cos(offset)) + (sideways * Mathf.Sin(offset))).normalized;
        }
    }
}
