using System;
using System.Collections.Generic;

namespace RayTracer
{
    /// <summary>
    /// Class to represent a ray traced scene, including the objects,
    /// light sources, and associated rendering logic.
    /// </summary>
    public class Scene
    {
        private SceneOptions options;
        private Camera camera;
        private Color ambientLightColor;
        private ISet<SceneEntity> entities;
        private ISet<PointLight> lights;
        private ISet<Animation> animations;

        /// <summary>
        /// Construct a new scene with provided options.
        /// </summary>
        /// <param name="options">Options data</param>
        public Scene(SceneOptions options = new SceneOptions())
        {
            this.options = options;
            this.camera = new Camera(Transform.Identity);
            this.ambientLightColor = new Color(0, 0, 0);
            this.entities = new HashSet<SceneEntity>();
            this.lights = new HashSet<PointLight>();
            this.animations = new HashSet<Animation>();
        }

        /// <summary>
        /// Set the camera for the scene.
        /// </summary>
        /// <param name="camera">Camera object</param>
        public void SetCamera(Camera camera)
        {
            this.camera = camera;
        }

        /// <summary>
        /// Set the ambient light color for the scene.
        /// </summary>
        /// <param name="color">Color object</param>
        public void SetAmbientLightColor(Color color)
        {
            this.ambientLightColor = color;
        }

        /// <summary>
        /// Add an entity to the scene that should be rendered.
        /// </summary>
        /// <param name="entity">Entity object</param>
        public void AddEntity(SceneEntity entity)
        {
            this.entities.Add(entity);
        }

        /// <summary>
        /// Add a point light to the scene that should be computed.
        /// </summary>
        /// <param name="light">Light structure</param>
        public void AddPointLight(PointLight light)
        {
            this.lights.Add(light);
        }

        /// <summary>
        /// Add an animation to the scene.
        /// </summary>
        /// <param name="animation">Animation object</param>
        public void AddAnimation(Animation animation)
        {
            this.animations.Add(animation);
        }

        private const int MaxRecursionDepth = 5;

        private Color Trace(Ray ray, int depth)
        {
            if (depth > MaxRecursionDepth)
            {
                return new Color(0, 0, 0);
            }

            // Find the closest intersection
            RayHit closestHit = null;
            SceneEntity closestEntity = null;
            double minDistance = double.PositiveInfinity;

            foreach (SceneEntity entity in this.entities)
            {
                RayHit hit = entity.Intersect(ray);
                if (hit != null)
                {
                    double distance = (hit.Position - ray.Origin).LengthSq();
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestHit = hit;
                        closestEntity = entity;
                    }
                }
            }

            if (closestEntity == null)
            {
                return new Color(0, 0, 0); // No hit, return black
            }

            // --- 1. Calculate Local Color (Phong Illumination) ---
            Color localColor = new Color(0, 0, 0);
            
            // Ambient term is added at the end with the other components

            // Add diffuse and specular from each light
            foreach (PointLight light in this.lights)
            {
                Vector3 lightDirection = (light.Position - closestHit.Position).Normalized();
                
                // Shadow check
                Ray shadowRay = new Ray(closestHit.Position + lightDirection * 1e-4, lightDirection);
                bool inShadow = false;
                double lightDistSq = (light.Position - closestHit.Position).LengthSq();

                foreach (SceneEntity otherEntity in this.entities)
                {
                    if (otherEntity == closestEntity) continue;
                    RayHit shadowHit = otherEntity.Intersect(shadowRay);
                    if (shadowHit != null && (shadowHit.Position - closestHit.Position).LengthSq() < lightDistSq)
                    {
                        inShadow = true;
                        break;
                    }
                }

                if (!inShadow)
                {
                    // Diffuse
                    double diffuseFactor = Math.Max(0, closestHit.Normal.Dot(lightDirection));
                    localColor += light.Color * closestEntity.Material.GetDiffuseColor(new TextureCoord(0,0)) * diffuseFactor;

                    // Specular
                    Vector3 viewDirection = -ray.Direction;
                    Vector3 reflectDirection = 2 * closestHit.Normal.Dot(lightDirection) * closestHit.Normal - lightDirection;
                    double specularFactor = Math.Max(0, viewDirection.Dot(reflectDirection));
                    specularFactor = Math.Pow(specularFactor, closestEntity.Material.Shininess);
                    localColor += light.Color * closestEntity.Material.SpecularColor * specularFactor;
                }
            }

            // --- 2. Calculate Reflected Color ---
            Color reflectedColor = new Color(0, 0, 0);
            double reflectivity = closestEntity.Material.Reflectivity;
            if (reflectivity > 0)
            {
                Vector3 reflectionDirection = ray.Direction - 2 * ray.Direction.Dot(closestHit.Normal) * closestHit.Normal;
                Ray reflectionRay = new Ray(closestHit.Position + reflectionDirection * 1e-4, reflectionDirection);
                reflectedColor = Trace(reflectionRay, depth + 1);
            }

            // --- 3. Calculate Refracted Color ---
            Color refractedColor = new Color(0, 0, 0);
            double transmissivity = closestEntity.Material.Transmissivity;
            if (transmissivity > 0)
            {
                double n1 = 1.0; // Assuming incident medium is air
                double n2 = closestEntity.Material.RefractiveIndex;
                Vector3 normal = closestHit.Normal;
                double cosI = -normal.Dot(ray.Direction);

                if (cosI < 0) // Ray is exiting the material
                {
                    cosI = -cosI;
                    (n1, n2) = (n2, n1); // Swap refractive indices
                    normal = -normal;    // Flip normal to point into the material
                }

                double eta = n1 / n2;
                double k = 1.0 - eta * eta * (1.0 - cosI * cosI);

                if (k >= 0) // No Total Internal Reflection
                {
                    Vector3 refractionDirection = eta * ray.Direction + (eta * cosI - Math.Sqrt(k)) * normal;
                    Ray refractionRay = new Ray(closestHit.Position + refractionDirection * 1e-4, refractionDirection.Normalized());
                    refractedColor = Trace(refractionRay, depth + 1);
                }
                else // Total Internal Reflection
                {
                    // The surface acts like a perfect mirror, so we only use the reflected color
                    // We can increase the reflectivity contribution in this case
                    reflectivity = 1.0; 
                    transmissivity = 0;
                }
            }
            
            // --- 4. Combine Colors ---
            Color ambientColor = new Color(0,0,0);
            if (this.options.AmbientLightingEnabled)
            {
                ambientColor = this.ambientLightColor * closestEntity.Material.AmbientColor;
            }

            // Whitted illumination model
            return ambientColor + localColor + reflectedColor * reflectivity + refractedColor * transmissivity;
        }

        /// <summary>
        /// Render the scene to an output image. This is where the bulk
        /// of your ray tracing logic should go... though you may wish to
        /// break it down into multiple functions as it gets more complex!
        /// </summary>
        /// <param name="outputImage">Image to store render output</param>
        /// <param name="time">Time since start in seconds</param>
        public void Render(Image outputImage, double time = 0)
        {
            double fov = 60 * (Math.PI / 180.0);
            double imagePlaneHeight = 2 * Math.Tan(fov / 2.0);
            double aspectRatio = (double)outputImage.Width / outputImage.Height;
            double imagePlaneWidth = imagePlaneHeight * aspectRatio;

            Vector3 origin = camera.Transform.Position;

            for (int y = 0; y < outputImage.Height; y++)
            {
                for (int x = 0; x < outputImage.Width; x++)
                {
                    double u = (x + 0.5) / outputImage.Width;
                    double v = (y + 0.5) / outputImage.Height;

                    double worldX = (u - 0.5) * imagePlaneWidth;
                    double worldY = -(v - 0.5) * imagePlaneHeight;
                    double worldZ = 1.0;

                    Vector3 direction = new Vector3(worldX, worldY, worldZ);
                    direction = camera.Transform.Rotation.Rotate(direction);
                    direction = direction.Normalized();
                    
                    Ray ray = new Ray(origin, direction);

                    outputImage.SetPixel(x, y, Trace(ray, 0));
                }
            }
        }
    }
}
