using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public List<Weapons> weapons;
    public List<GameObject> weaponMeshs;
    public int selectedWeapon = 0;
    Energy energy;
    private void Awake()
    {
        energy = GetComponent<Energy>();
    }
    public void Shoot()
    {
        if (weapons[selectedWeapon].energyCost <= energy.energy)
        {
            weapons[selectedWeapon].Shoot(Camera.main.transform);
            energy.ChangeEnergy(-weapons[selectedWeapon].energyCost);
        }
    }
    public void ChangeWeapon(int value)
    {
        selectedWeapon += value;
        if (selectedWeapon > weapons.Count - 1) selectedWeapon = 0;
        else if (selectedWeapon < 0) selectedWeapon = weapons.Count - 1;
        Debug.Log(selectedWeapon);
        // GORSELLESTIRME & INPUT CONTROL
        foreach (GameObject item in weaponMeshs)
        {
            item.SetActive(false);
        }
        weaponMeshs[selectedWeapon].SetActive(true);
    }

    internal void ChangeWeapon(float v)
    {
        throw new NotImplementedException();
    }
}
