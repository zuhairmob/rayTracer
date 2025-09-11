using System;

namespace RayTracer
{
    /// <summary>
    /// Represents a material that emits its own light. This is used to create area light sources.
    /// </summary>
    public class EmissiveMaterial : Material
    {
        public Color EmissiveColor { get; private set; }

        /// <summary>
        /// Constructs a new emissive material.
        /// </summary>
        /// <param name="emissiveColor">The color of the light emitted by this material.</param>
        public EmissiveMaterial(Color emissiveColor)
            // Base material properties are set to non-reflective/refractive values,
            // as this material's primary purpose is to emit light.
            : base(new Color(0, 0, 0), new Color(0, 0, 0), new Color(0, 0, 0), 0, 0, 0, 1)
        {
            this.EmissiveColor = emissiveColor;
        }
    }
}
