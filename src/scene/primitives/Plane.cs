using System;
using System.Numerics;

namespace RayTracer
{
    /// <summary>
    /// Class to represent an (infinite) plane in a scene.
    /// </summary>
    public class Plane : SceneEntity
    {
        private Vector3 center;
        private Vector3 normal;
        private Material material;

        /// <summary>
        /// Construct an infinite plane object.
        /// </summary>
        /// <param name="center">Position of the center of the plane</param>
        /// <param name="normal">Direction that the plane faces</param>
        /// <param name="material">Material assigned to the plane</param>
        public Plane(Vector3 center, Vector3 normal, Material material)
        {
            this.center = center;
            this.normal = normal.Normalized();
            this.material = material;
        }

        /// <summary>
        /// Determine if a ray intersects with the plane, and if so, return hit data.
        /// </summary>
        /// <param name="ray">Ray to check</param>
        /// <returns>Hit data (or null if no intersection)</returns>
        public RayHit Intersect(Ray ray)
        {
            double denominator = this.normal.Dot(ray.Direction);

            // If the ray is parallel to the plane, there is no intersection.
            // We use a small epsilon to account for floating-point inaccuracies.
            if (Math.Abs(denominator) > 1e-6)
            {
                Vector3 p0l0 = this.center - ray.Origin;
                double t = p0l0.Dot(this.normal) / denominator;

                // We are only interested in intersections in front of the ray's origin.
                if (t > 1e-6)
                {
                    Vector3 hitPoint = ray.Origin + ray.Direction * t;
                    Vector3 hitNormal = this.normal;

                    // Ensure the normal is pointing towards the ray's origin
                    if (denominator > 0)
                    {
                        hitNormal = -hitNormal;
                    }

                    return new RayHit(hitPoint, hitNormal, ray.Direction, this.material);
                }
            }

            return null;
        }

        /// <summary>
        /// The material of the plane.
        /// </summary>
        public Material Material => this.material;

        /// <summary>
        /// Getting a random point on an infinite plane is not well-defined for area light sampling.
        /// This method is not implemented.
        /// </summary>
        public Vector3 GetRandomPointOnSurface(Random rand)
        {
            throw new NotImplementedException("Cannot get a random point on an infinite plane.");
        }
    }

}
