using UnityEngine;

public class FilterOnOffUI : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetOnOff(bool tf)
    {
        // The filter indicator can be intentionally hidden in the current scene.
        if (!isActiveAndEnabled)
        {
            return;
        }

        // Calls from another component can arrive before this component's Start.
        if (animator == null && !TryGetComponent(out animator))
        {
            return;
        }

        if (!animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
        {
            return;
        }

        animator.SetBool("isOn", tf);
    }
}
