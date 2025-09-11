using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace RayTracer
{
    /// <summary>
    /// Add-on option C. You should implement your solution in this class template.
    /// </summary>
    public class ObjModel : SceneEntity
    {
        private readonly List<SceneEntity> triangles = new List<SceneEntity>();
        private readonly Material material;

        /// <summary>
        /// Construct a new OBJ model.
        /// </summary>
        /// <param name="objFilePath">File path of .obj</param>
        /// <param name="transform">Transform to apply to each vertex</param>
        /// <param name="material">Material applied to the model</param>
        public ObjModel(string objFilePath, Transform transform, Material material)
        {
            this.material = material;
            var vertices = new List<Vector3>();

            string[] lines = File.ReadAllLines(objFilePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                string type = parts[0];
                if (type == "v")
                {
                    double x = double.Parse(parts[1], CultureInfo.InvariantCulture);
                    double y = double.Parse(parts[2], CultureInfo.InvariantCulture);
                    double z = double.Parse(parts[3], CultureInfo.InvariantCulture);
                    
                    Vector3 vertex = new Vector3(x, y, z);
                    
                    // Apply transform: scale, then rotate, then translate
                    vertex *= transform.Scale;
                    vertex = transform.Rotation.Rotate(vertex);
                    vertex += transform.Position;
                    
                    vertices.Add(vertex);
                }
                else if (type == "f")
                {
                    // Assuming format is f v1//vn1 v2//vn2 v3//vn3 or f v1 v2 v3
                    // We only care about the vertex indices for basic flat shading
                    int v1_idx = int.Parse(parts[1].Split('/')[0]);
                    int v2_idx = int.Parse(parts[2].Split('/')[0]);
                    int v3_idx = int.Parse(parts[3].Split('/')[0]);

                    // .obj indices are 1-based, so subtract 1 for 0-based list access
                    Vector3 v1 = vertices[v1_idx - 1];
                    Vector3 v2 = vertices[v2_idx - 1];
                    Vector3 v3 = vertices[v3_idx - 1];

                    this.triangles.Add(new Triangle(v1, v2, v3, this.material));
                }
                // Note: "vn" (vertex normals) are ignored in this implementation,
                // resulting in flat shading for the model.
            }
        }

        /// <summary>
        /// Given a ray, determine whether the ray hits the object
        /// and if so, return relevant hit data (otherwise null).
        /// </summary>
        /// <param name="ray">Ray data</param>
        /// <returns>Ray hit data, or null if no hit</returns>
        public RayHit Intersect(Ray ray)
        {
            RayHit closestHit = null;
            double minDistance = double.PositiveInfinity;

            foreach (var triangle in this.triangles)
            {
                RayHit hit = triangle.Intersect(ray);
                if (hit != null)
                {
                    double distance = (hit.Position - ray.Origin).LengthSq();
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestHit = hit;
                    }
                }
            }

            return closestHit;
        }

        /// <summary>
        /// The material attached to this object.
        /// </summary>
        public Material Material { get { return this.material; } }

        /// <summary>
        /// Gets a random point on the surface of the OBJ model.
        /// This is done by selecting a random triangle and then finding a random point on that triangle.
        /// </summary>
        /// <param name="rand">A random number generator.</param>
        /// <returns>A random point on the surface of the model.</returns>
        public Vector3 GetRandomPointOnSurface(Random rand)
        {
            if (this.triangles.Count == 0)
            {
                return new Vector3(0, 0, 0); 
            }

            // Select a random triangle from the model
            int randomIndex = rand.Next(this.triangles.Count);
            SceneEntity selectedTriangle = this.triangles[randomIndex];

            // Return a random point on the surface of that triangle
            return selectedTriangle.GetRandomPointOnSurface(rand);
        }
    }
}
