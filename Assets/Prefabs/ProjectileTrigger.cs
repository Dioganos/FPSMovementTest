using UnityEngine;

public class ProjectileTrigger : MonoBehaviour
{
    [HideInInspector]public MagicStaff magicStaff;
    private void OnCollisionEnter(Collision collision)
    {
        magicStaff.Effect(transform);
        gameObject.SetActive(false);
    }
}
