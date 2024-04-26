using UnityEngine;

public abstract class Weapons : ScriptableObject
{
    public float energyCost;
    public abstract void Shoot(Transform transform);
}
