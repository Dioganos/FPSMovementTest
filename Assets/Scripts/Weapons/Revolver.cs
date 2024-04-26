using UnityEngine;

public class Revolver : Weapons
{
    public GameObject projectile;
    ObjectPooling objectPooler = new ObjectPooling();

    private void OnEnable()
    {
        weaponMesh = gameObject;
    }
    public override void Shoot(Transform transform)
    {
        GameObject a = objectPooler.PoolRequest(projectile);
        a.GetComponent<Rigidbody>().velocity = Vector3.zero;
        a.transform.position = transform.position;
        a.transform.rotation = projectile.transform.rotation;
        a.GetComponent<Rigidbody>().AddForce(transform.forward * 50, ForceMode.Impulse);
    }
}
