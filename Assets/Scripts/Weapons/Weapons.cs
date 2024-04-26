using UnityEngine;

public abstract class Weapons : MonoBehaviour
{
    public float energyCost;
    public GameObject weaponMesh;
    public abstract void Shoot(Transform transform);
}
