using System;

namespace RayTracer
{
    /// <summary>
    /// Class to represent an (infinite) plane in a scene.
    /// </summary>
    public class Sphere : SceneEntity
    {
        private Vector3 center;
        private double radius;
        private Material material;

        /// <summary>
        /// Construct a sphere given its center point and a radius.
        /// </summary>
        /// <param name="center">Center of the sphere</param>
        /// <param name="radius">Radius of the spher</param>
        /// <param name="material">Material assigned to the sphere</param>
        public Sphere(Vector3 center, double radius, Material material)
        {
            this.center = center;
            this.radius = radius;
            this.material = material;
        }

        /// <summary>
        /// Determine if a ray intersects with the sphere, and if so, return hit data.
        /// </summary>
        /// <param name="ray">Ray to check</param>
        /// <returns>Hit data (or null if no intersection)</returns>
        public RayHit Intersect(Ray ray)
        {
            Vector3 oc = ray.Origin - this.center;
            double a = ray.Direction.Dot(ray.Direction);
            double b = 2.0 * oc.Dot(ray.Direction);
            double c = oc.Dot(oc) - this.radius * this.radius;
            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                double t1 = (-b - Math.Sqrt(discriminant)) / (2.0 * a);
                double t2 = (-b + Math.Sqrt(discriminant)) / (2.0 * a);

                double t = (t1 > 1e-6) ? t1 : t2;

                if (t > 1e-6)
                {
                    Vector3 hitPoint = ray.Origin + ray.Direction * t;
                    Vector3 hitNormal = (hitPoint - this.center).Normalized();
                    return new RayHit(hitPoint, hitNormal, ray.Direction, this.material);
                }
            }

            return null;
        }

        /// <summary>
        /// The material of the sphere.
        /// </summary>
        public Material Material => this.material;

        /// <summary>
        /// Gets a random point on the surface of the sphere.
        /// </summary>
        /// <param name="rand">A random number generator.</param>
        /// <returns>A random point on the surface.</returns>
        public Vector3 GetRandomPointOnSurface(Random rand)
        {
            double u = rand.NextDouble();
            double v = rand.NextDouble();
            double theta = 2 * Math.PI * u;
            double phi = Math.Acos(2 * v - 1);
            
            double x = this.center.X + this.radius * Math.Sin(phi) * Math.Cos(theta);
            double y = this.center.Y + this.radius * Math.Sin(phi) * Math.Sin(theta);
            double z = this.center.Z + this.radius * Math.Cos(phi);

            return new Vector3(x, y, z);
        }
    }

}
