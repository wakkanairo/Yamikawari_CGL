using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private float _offsetMultiplier = 2f;
    [SerializeField] private float _smoothSpeed = 5f;
    private InputSystem _controls;
    private Vector2 _mouseScreenPosition;

    private void Awake()
    {
        _controls = new InputSystem();
        _controls.Player.Look.performed += ctx => _mouseScreenPosition = ctx.ReadValue<Vector2>();
        _controls.Player.Look.canceled += ctx => _mouseScreenPosition = Vector2.zero;
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();
    
    private void LateUpdate()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Vector2 mouseOffset = (_mouseScreenPosition - screenCenter) / screenCenter;

        Vector3 targetPosition = _player.position;
        targetPosition.x += mouseOffset.x * _offsetMultiplier;
        targetPosition.y += mouseOffset.y * _offsetMultiplier; 
        
        targetPosition.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, targetPosition, _smoothSpeed * Time.deltaTime);
    }
}