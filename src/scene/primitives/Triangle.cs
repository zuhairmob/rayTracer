using System;

namespace RayTracer
{
    /// <summary>
    /// Class to represent a triangle in a scene represented by three vertices.
    /// </summary>
    public class Triangle : SceneEntity
    {
        private Vector3 v0, v1, v2;
        private Material material;

        /// <summary>
        /// Construct a triangle object given three vertices.
        /// </summary>
        /// <param name="v0">First vertex position</param>
        /// <param name="v1">Second vertex position</param>
        /// <param name="v2">Third vertex position</param>
        /// <param name="material">Material assigned to the triangle</param>
        public Triangle(Vector3 v0, Vector3 v1, Vector3 v2, Material material)
        {
            this.v0 = v0;
            this.v1 = v1;
            this.v2 = v2;
            this.material = material;
        }

        /// <summary>
        /// Determine if a ray intersects with the triangle, and if so, return hit data.
        /// </summary>
        /// <param name="ray">Ray to check</param>
        /// <returns>Hit data (or null if no intersection)</returns>
        public RayHit Intersect(Ray ray)
        {
            const double Epsilon = 1e-8;

            Vector3 edge1 = this.v1 - this.v0;
            Vector3 edge2 = this.v2 - this.v0;
            Vector3 h = ray.Direction.Cross(edge2);
            double a = edge1.Dot(h);

            if (a > -Epsilon && a < Epsilon)
                return null; // This ray is parallel to this triangle.

            double f = 1.0 / a;
            Vector3 s = ray.Origin - this.v0;
            double u = f * s.Dot(h);

            if (u < 0.0 || u > 1.0)
                return null;

            Vector3 q = s.Cross(edge1);
            double v = f * ray.Direction.Dot(q);

            if (v < 0.0 || u + v > 1.0)
                return null;

            // At this stage we can compute t to find out where the intersection point is on the line.
            double t = f * edge2.Dot(q);

            if (t > Epsilon) // ray intersection
            {
                Vector3 hitPoint = ray.Origin + ray.Direction * t;
                Vector3 normal = edge1.Cross(edge2).Normalized();
                return new RayHit(hitPoint, normal, ray.Direction, this.material);
            }
            else // This means that there is a line intersection but not a ray intersection.
                return null;
        }

        /// <summary>
        /// The material of the triangle.
        /// </summary>
        public Material Material => this.material;

        /// <summary>
        /// Gets a random point on the surface of the triangle.
        /// </summary>
        /// <param name="rand">A random number generator.</param>
        /// <returns>A random point on the surface.</returns>
        public Vector3 GetRandomPointOnSurface(Random rand)
        {
            double r1 = rand.NextDouble();
            double r2 = rand.NextDouble();

            // Use square root of r1 to ensure uniform distribution
            double sqrtR1 = Math.Sqrt(r1);

            // Barycentric coordinates for a random point within the triangle
            double u = 1 - sqrtR1;
            double v = r2 * sqrtR1;
            
            // The third barycentric coordinate w is implicitly (1 - u - v)
            
            // Calculate the point using the barycentric coordinates
            return (1 - u - v) * this.v0 + u * this.v1 + v * this.v2;
        }
    }
}
