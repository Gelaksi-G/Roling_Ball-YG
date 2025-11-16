
using UnityEngine;

public class Button_rt : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private AnimationCurve _rotationAnimation;
    private int _directionChanger;
    private float _currentTime;
    private float _curveVolume;
    private bool _isActive;

    private void Start()
    {
        _currentTime = 0;
    }
    public void OnLeftButtonDown()
    {
        _directionChanger = 1;
        _isActive = true;
    }
    public void OnRightButtonDown()
    {
        _directionChanger = -1;
        _isActive = true;
    }
    public void OnButtonUp()
    {
        _isActive = false;
    }
    private void FixedUpdate()
    {
        if (_isActive)
        {
            if (_currentTime <= 1)
            {
                _currentTime += 0.05f;
            }
        }
        else
        {
            if (_currentTime >= 0)
            {
                _currentTime -= 0.05f;
            }
        }

        _curveVolume = _rotationAnimation.Evaluate(_currentTime);
        if (_curveVolume != 0)
        {
            _curveVolume *= _directionChanger;
        }

        transform.Rotate(0, 0, _rotateSpeed * _curveVolume * Time.deltaTime);
    }
}
