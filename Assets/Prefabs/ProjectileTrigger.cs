using UnityEngine;

public class ProjectileTrigger : MonoBehaviour
{
    [HideInInspector]public MagicStaff magicStaff;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Dummy"))
        {
            collision.gameObject.GetComponent<Animator>().Play("pushed");
        }
        magicStaff.Effect(transform);
        gameObject.SetActive(false);
    }
}
