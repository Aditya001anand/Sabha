using UnityEngine;
using System.Collections.Generic;

public class SmellTriger : MonoBehaviour
{
    public Animator animator;
    public List<Collider2D> smellZones;
    private bool hasSmelled = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasSmelled && smellZones.Contains(other))
        {
            animator.SetTrigger("smellTrigger");
            hasSmelled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (smellZones.Contains(other))
        {
            hasSmelled = false; // Allow retriggering next time
        }
    }
}
