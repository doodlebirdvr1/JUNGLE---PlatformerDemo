using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tools
{
    public class Shapes
    {
        /// <summary>
        /// returns a list of vector3 points making a 2D circle
        /// </summary>
        /// <param name="center">center of the circle</param>
        /// <param name="radius"> radius</param>
        /// <param name="amountOfPoints">how many points in the list</param>
        /// <param name="positions">the list of values</param>
        public static void GenerateCircle(Vector3 center, float radius, int amountOfPoints, out List<Vector3> positions)
        {
            positions = new List<Vector3>();
            if (amountOfPoints <= 0)
            {
                Debug.LogError($"Cannot generate circle with {amountOfPoints} points");
                return;
            }
            float angle = 360 / amountOfPoints;

            for (float t = 0; t < 360; t += angle)
            {
                float rad = Mathf.Deg2Rad * t;
                float x = radius * Mathf.Sin(rad);
                float z = -radius * Mathf.Cos(rad);
                Vector3 position = new Vector3(center.x + x, 0, center.z + z);
                positions.Add(position);
            }
        }

        public static void GenerateV(Vector3 direction, int angle, out List<Vector3> positions)
        {
            positions = new List<Vector3>();
            //getting the normal to mirror the arc
            Vector3 reflectionNormal = new Vector3(-direction.z, 0, direction.x);

            float rad = angle * Mathf.Deg2Rad;
            float x = direction.x * Mathf.Cos(rad) + direction.z * Mathf.Sin(rad);
            float z = -direction.x * Mathf.Sin(rad) + direction.z * Mathf.Cos(rad);
            Vector3 result = new Vector3(x, 0, z);
            //getting the reflection
            Vector3 reflection = Vector3.Reflect(result, reflectionNormal);
            positions.Add(reflection);
            positions.Add(result);
        }

        public static void GenerateSightCone(Vector3 center, Vector3 direction, float angle, float range, out List<Vector3> positions, int resolution = 30)
        {
            positions = new List<Vector3>();
            Quaternion rotation = Quaternion.LookRotation(direction);
            // Draw the arc as a series of lines
            for (int i = 0; i <= resolution; i++)
            {
                float currentAngle = -angle * 0.5f + (angle / resolution) * i;
                Vector3 nextPoint = center + rotation * Quaternion.Euler(0, currentAngle, 0) * Vector3.forward * range;
                positions.Add(nextPoint);
            }
        }
    }

}