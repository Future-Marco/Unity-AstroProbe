using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace AstroProbe.Core
{
    /// <summary>Helfer aus der Vorlage (L176-183).</summary>
    public static class MathUtil
    {
        public const float Tau = Mathf.PI * 2f;
        static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

        /// <summary>rand(a, b) = a + Math.random() * (b - a)</summary>
        public static float Rand(float a, float b) => a + UnityEngine.Random.value * (b - a);

        public static T Pick<T>(IReadOnlyList<T> items) => items[UnityEngine.Random.Range(0, items.Count)];

        public static float EaseOutBack(float x) =>
            1f + 2.2f * Mathf.Pow(x - 1f, 3f) + 1.2f * Mathf.Pow(x - 1f, 2f);

        /// <summary>Kürzeste Winkeldifferenz in (-π, π] (L1269).</summary>
        public static float AngleDiff(float a, float b) =>
            ((a - b + Mathf.PI) % Tau + Tau) % Tau - Mathf.PI;

        /// <summary>fmt(): JS-Rundung (halbe Werte nach oben) und deutsche Tausenderpunkte.</summary>
        public static string Fmt(double n) => Math.Floor(n + 0.5).ToString("N0", German);
    }
}
