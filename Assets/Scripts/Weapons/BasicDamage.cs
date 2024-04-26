using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BasicDamage", menuName = "Weapons/BasicDamage")]
public class BasicDamage : Weapons
{
    public GameObject projectile;
    public override void Shoot(Transform transform)
    {
        GameObject a = Instantiate(projectile, transform.position, Quaternion.identity);
        a.GetComponent<Rigidbody>().AddForce(transform.forward * 50, ForceMode.Impulse);
        Destroy(a,5);
    }
}
