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
        private ISet<SceneEntity> areaLights;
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
            this.areaLights = new HashSet<SceneEntity>();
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
            if (entity.Material is EmissiveMaterial)
            {
                this.areaLights.Add(entity);
            }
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

            // If the ray hits an emissive object, return its emissive color
            if (closestEntity.Material is EmissiveMaterial emissiveMat)
            {
                return emissiveMat.EmissiveColor;
            }

            // --- 1. Calculate Local Color (Phong Illumination) ---
            Color localColor = new Color(0, 0, 0);
            Random rand = new Random();
            
            // Add diffuse and specular from each POINT light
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

            // Add diffuse and specular from each AREA light (for soft shadows)
            foreach (SceneEntity areaLight in this.areaLights)
            {
                if (areaLight is Plane) continue; // Skip infinite planes

                int shadowSamples = 16; // Number of samples for soft shadows
                double visibility = 0.0;

                for (int i = 0; i < shadowSamples; i++)
                {
                    Vector3 randomPointOnLight = areaLight.GetRandomPointOnSurface(rand);
                    Vector3 lightDirection = (randomPointOnLight - closestHit.Position).Normalized();
                    double lightDistSq = (randomPointOnLight - closestHit.Position).LengthSq();

                    Ray shadowRay = new Ray(closestHit.Position + lightDirection * 1e-4, lightDirection);
                    bool inShadow = false;
                    foreach (SceneEntity otherEntity in this.entities)
                    {
                        if (otherEntity == closestEntity || otherEntity == areaLight) continue;
                        RayHit shadowHit = otherEntity.Intersect(shadowRay);
                        if (shadowHit != null && (shadowHit.Position - closestHit.Position).LengthSq() < lightDistSq)
                        {
                            inShadow = true;
                            break;
                        }
                    }

                    if (!inShadow)
                    {
                        visibility += 1.0;
                    }
                }

                visibility /= shadowSamples;

                if (visibility > 0 && areaLight.Material is EmissiveMaterial lightMat)
                {
                    Vector3 lightDirection = (areaLight.GetRandomPointOnSurface(rand) - closestHit.Position).Normalized(); // Approximate direction
                    
                    // Diffuse
                    double diffuseFactor = Math.Max(0, closestHit.Normal.Dot(lightDirection));
                    localColor += lightMat.EmissiveColor * closestEntity.Material.GetDiffuseColor(new TextureCoord(0,0)) * diffuseFactor * visibility;

                    // Specular
                    Vector3 viewDirection = -ray.Direction;
                    Vector3 reflectDirection = 2 * closestHit.Normal.Dot(lightDirection) * closestHit.Normal - lightDirection;
                    double specularFactor = Math.Max(0, viewDirection.Dot(reflectDirection));
                    specularFactor = Math.Pow(specularFactor, closestEntity.Material.Shininess);
                    localColor += lightMat.EmissiveColor * closestEntity.Material.SpecularColor * specularFactor * visibility;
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
            Random rand = new Random();

            for (int y = 0; y < outputImage.Height; y++)
            {
                for (int x = 0; x < outputImage.Width; x++)
                {
                    Color totalColor = new Color(0, 0, 0);
                    int aaMultiplier = this.options.AAMultiplier;

                    for (int i = 0; i < aaMultiplier; i++)
                    {
                        for (int j = 0; j < aaMultiplier; j++)
                        {
                            // Add a random jitter for better anti-aliasing (stratified sampling)
                            double jitterX = (i + rand.NextDouble()) / aaMultiplier;
                            double jitterY = (j + rand.NextDouble()) / aaMultiplier;

                            double u = (x + jitterX) / outputImage.Width;
                            double v = (y + jitterY) / outputImage.Height;

                            double worldX = (u - 0.5) * imagePlaneWidth;
                            double worldY = -(v - 0.5) * imagePlaneHeight;
                            double worldZ = 1.0;

                            Vector3 direction = new Vector3(worldX, worldY, worldZ);
                            direction = camera.Transform.Rotation.Rotate(direction);
                            direction = direction.Normalized();

                            Ray ray;
                            if (this.options.ApertureRadius > 0)
                            {
                                // Calculate the focal point
                                Vector3 focalPoint = origin + direction * this.options.FocalLength;

                                // Get a random point on the aperture disk
                                Vector3 camRight = camera.Transform.Rotation.Rotate(new Vector3(1, 0, 0));
                                Vector3 camUp = camera.Transform.Rotation.Rotate(new Vector3(0, 1, 0));
                                
                                double r = this.options.ApertureRadius * Math.Sqrt(rand.NextDouble());
                                double theta = 2 * Math.PI * rand.NextDouble();
                                
                                Vector3 randomDiskPoint = camRight * r * Math.Cos(theta) + camUp * r * Math.Sin(theta);
                                Vector3 newOrigin = origin + randomDiskPoint;

                                // Create the new ray from the aperture to the focal point
                                Vector3 newDirection = (focalPoint - newOrigin).Normalized();
                                ray = new Ray(newOrigin, newDirection);
                            }
                            else
                            {
                                ray = new Ray(origin, direction);
                            }
                            
                            totalColor += Trace(ray, 0);
                        }
                    }

                    outputImage.SetPixel(x, y, totalColor / (aaMultiplier * aaMultiplier));
                }
            }
        }
    }
}
