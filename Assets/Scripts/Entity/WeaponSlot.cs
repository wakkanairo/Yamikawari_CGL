using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponSlot : MonoBehaviour
{
    [SerializeField] private Transform _weaponPivot;
    [SerializeField] private WeaponConfig _startingWeaponConfig;

    private const int MaxSlots = 3;
    private IWeapon _currentWeapon;
    
    public float AttackRange => _currentWeapon?.AttackRange ?? 0f;
    public Transform WeaponPivot => _weaponPivot;
    public IWeapon CurrentWeapon => _currentWeapon;

    private readonly List<IWeapon> _unlockedSlot = new(1);

    private void Awake()
    {
        UnlockWeapon(_startingWeaponConfig);
        SelectWeaponSlot(0);
    }
    
    public void UnlockWeapon(WeaponConfig newWeaponConfig)
    {
        if (_unlockedSlot.Count >= MaxSlots || newWeaponConfig == null) 
            return;

        IWeapon newWeapon = newWeaponConfig.CreateInstance();
        Equip(newWeapon);
        _unlockedSlot.Add(newWeapon);
    }

    public void SelectWeaponSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _unlockedSlot.Count) 
            return;
        Equip(_unlockedSlot[slotIndex]);
    }

    public void Equip(IWeapon newWeapon)
    {
        if (_currentWeapon != null)
            _currentWeapon?.UnequipCleanup();
        _currentWeapon = newWeapon;
        _currentWeapon.EquipInit(_weaponPivot);

    }

    public void Attack(Transform target = null)
    {
        _currentWeapon?.TryAttack(transform, _currentWeapon);
    }
}