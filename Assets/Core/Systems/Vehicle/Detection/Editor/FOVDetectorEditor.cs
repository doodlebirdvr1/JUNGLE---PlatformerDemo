using UnityEditor;
using UnityEngine;
using Interactions;

[CustomEditor(typeof(FOVDetector<>), true)]
public class FOVDetectorEditor : Editor
{
    private void OnSceneGUI()
    {
        var detector = (MonoBehaviour)target;
        SerializedObject so = new SerializedObject(detector);

        var originProp = so.FindProperty("_origin");
        var radiusProp = so.FindProperty("_radius");
        var angleProp = so.FindProperty("_angle");

        Transform origin = originProp.objectReferenceValue as Transform;
        if (origin == null)
            origin = detector.transform;

        Vector3 pos = origin.position;
        Vector3 forward = origin.forward;
        Vector3 up = origin.up;

        float radius = radiusProp.floatValue;
        float angle = angleProp.floatValue;

        Color arcColor = Color.green;
        Handles.color = new Color(arcColor.r, arcColor.g, arcColor.b, 0.3f);
        Handles.DrawSolidArc(
            pos,
            up,
            Quaternion.AngleAxis(-angle / 2f, up) * forward,
            angle,
            radius
        );

        Handles.color = arcColor;
        EditorGUI.BeginChangeCheck();

        Vector3 radiusHandlePos = pos + forward * radius;
        Vector3 newRadiusPos = Handles.PositionHandle(radiusHandlePos, Quaternion.identity);

        float newRadius = Vector3.Distance(pos, newRadiusPos);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(detector, "Modify FOV Radius");
            radiusProp.floatValue = newRadius;
            so.ApplyModifiedProperties();
        }

        Vector3 leftDir = Quaternion.AngleAxis(-angle / 2f, up) * forward;
        Vector3 rightDir = Quaternion.AngleAxis(angle / 2f, up) * forward;

        Vector3 leftPos = pos + leftDir * radius;
        Vector3 rightPos = pos + rightDir * radius;

        EditorGUI.BeginChangeCheck();
        Vector3 newLeftPos = Handles.PositionHandle(leftPos, Quaternion.identity);
        Vector3 newRightPos = Handles.PositionHandle(rightPos, Quaternion.identity);

        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(detector, "Modify FOV Angle");

            float leftAngle = Vector3.SignedAngle(forward, newLeftPos - pos, up);
            float rightAngle = Vector3.SignedAngle(forward, newRightPos - pos, up);
            float newAngle = Mathf.Clamp(rightAngle - leftAngle, 1f, 360f);

            angleProp.floatValue = newAngle;
            so.ApplyModifiedProperties();
        }
    }
}
