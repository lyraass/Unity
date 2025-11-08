using UnityEngine;

public class Portal : MonoBehaviour
{
    public Animator animator;  // Assign in Inspector
    public string triggerName = "Activate";  // Animation Trigger name in Animator

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetTrigger(triggerName);
        }
    }
}
