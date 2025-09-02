using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField]
    private float _maxVisibleDistance = 20f;

    [SerializeField] 
    private Image _fillImage;

    [SerializeField] 
    private bool _debugShow = false;
    
    private float _showDuration = 15f;
    private float _lastVisibleTime = -Mathf.Infinity;
    private Transform _targetPlayer;
    
    public void SetHealth(float current, float max, float showDuration = 15f)
    {
        _fillImage.fillAmount = current / max;
        _lastVisibleTime = Time.time;
        _showDuration = showDuration;
        if (current != max)
        {
            gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (Camera.main == null)
            return;
        
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        bool inRange = distance <= _maxVisibleDistance;
        bool recentlyHit = Time.time <= _lastVisibleTime + _showDuration;

        gameObject.SetActive(_debugShow || (inRange && recentlyHit));
    }
}