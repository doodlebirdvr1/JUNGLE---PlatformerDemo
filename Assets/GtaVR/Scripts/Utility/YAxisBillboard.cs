using UnityEngine;

public class YAxisBillboard : MonoBehaviour
{
    void Update()
    {
        if (Camera.main == null)
            return;
        
        Vector3 direction = transform.position - Camera.main.transform.position;
        direction.y = 0;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = targetRotation;
        }
    }
}
