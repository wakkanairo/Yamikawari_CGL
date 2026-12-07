using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private float _offsetMultiplier = 2f;
    [SerializeField] private float _smoothSpeed = 5f;
    private InputSystem _inputsystem;
    private Vector2 _mouseScreenPosition;

    private void Awake()
    {
        _inputsystem = new InputSystem();
        _inputsystem.Player.Look.performed += ctx => _mouseScreenPosition = ctx.ReadValue<Vector2>();
        _inputsystem.Player.Look.canceled += ctx => _mouseScreenPosition = Vector2.zero;
    }

    private void OnEnable() => _inputsystem.Enable();
    private void OnDisable() => _inputsystem.Disable();
    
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