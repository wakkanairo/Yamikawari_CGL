using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackCurrentWeapon : MonoBehaviour
{
    [SerializeField] private WeaponSlot _startingWeaponConfig;
    
    private bool _isHoldingBow;

    private InputSystem _inputSystem;

    private void Awake() =>_inputSystem = new InputSystem();
    
    private void OnEnable()
    {
        _inputSystem.Enable();
        _inputSystem.Player.Attack.started += OnAttackStarted;
        _inputSystem.Player.Attack.canceled += OnAttackCanceled;
    }

    private void OnDisable()
    {
        _inputSystem.Player.Attack.started -= OnAttackStarted;
        _inputSystem.Player.Attack.canceled -= OnAttackCanceled;

        _inputSystem.Disable();
    }

    private void OnAttackStarted(InputAction.CallbackContext context)
    {
        if (_startingWeaponConfig.CurrentWeapon == null) return;

        if (_startingWeaponConfig.CurrentWeapon is RangedWeapon)
        {
            _isHoldingBow = true;
            // invoke shake animation 
        }
        else
        {
            _startingWeaponConfig.Attack();
        }
    }

    private void OnAttackCanceled(InputAction.CallbackContext context)
    {
        if (_isHoldingBow)
        {
            StopBowShake();
            // _currentWeapon?.TryAttack(transform);
        }
    }

    private void StopBowShake()
    {
        _isHoldingBow = false;
        //stop shake anim
    }
}