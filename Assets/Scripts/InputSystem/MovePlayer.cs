using Unity.VisualScripting;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    [SerializeField] private float _speed;
    private InputSystem _inputsystem;
    
    private void Awake()
    {
        _inputsystem = new InputSystem();
    }

    private void OnEnable() => _inputsystem.Player.Enable();
    private void OnDisable() => _inputsystem.Player.Disable();

    private void Update()
    {
        OnMove();
    }
    
    private void OnMove()
    {
        Vector2 move = _inputsystem.Player.Move.ReadValue<Vector2>();
        transform.Translate(move*(Time.deltaTime*_speed));
    }
}
