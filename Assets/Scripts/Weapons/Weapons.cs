using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Weapons : ScriptableObject
{
    public float energyCost;
    public abstract void Shoot(Transform transform);
}
