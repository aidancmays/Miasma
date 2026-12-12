using System.Collections.Generic;
using UnityEngine;

namespace Miasma
{
    /// <summary>
    /// On a light: how much that one light shows in the fog, on top of Miasma Fog's Other Lights. 0 = it lights surfaces
    /// but the fog ignores it (a fill light that shouldn't haze the view). Lights without this show in full.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Light))]
    [AddComponentMenu("Miasma/Light In Fog")]
    public sealed class LightInFog : MonoBehaviour
    {
        [Tooltip("How much this light shows in the fog. 0 = not at all, 1 = like any other light.")]
        [Min(0f)] public float strength = 1f;

        static readonly Dictionary<Light, LightInFog> all = new();
        Light source;

        /// <summary>How much a light shows in the fog (1 without a Light In Fog).</summary>
        public static float StrengthOf(Light light) =>
            light != null && all.TryGetValue(light, out LightInFog own) && own != null ? Mathf.Max(0f, own.strength) : 1f;

        void OnEnable()
        {
            source = GetComponent<Light>();
            if (source != null) all[source] = this;
        }

        void OnDisable()
        {
            if (!ReferenceEquals(source, null)) all.Remove(source);
        }
    }
}
