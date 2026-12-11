using UnityEngine;
using UnityEngine.InputSystem;

public class panime : MonoBehaviour
{
    private InputAction spaceOnOff;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Animator animator;

    private void Start()
    {
        // Some scenes use only the report's click handler, without a Paper action.
        spaceOnOff = InputSystem.actions?.FindAction("Paper");
    }

    public void SetOnOff()
    {
        if (animator == null && popupPanel != null)
        {
            animator = popupPanel.GetComponent<Animator>();
        }

        if (animator == null || !animator.isActiveAndEnabled ||
            animator.runtimeAnimatorController == null)
        {
            return;
        }

        bool tf = animator.GetBool("isSel");
        animator.SetBool("isSel", !tf);
    }

    private void Update()
    {
        // 버튼형 액션: 이번 프레임에 눌렸는지
        if (!DialogueMenuPause.IsBlockingInput && spaceOnOff != null &&
            spaceOnOff.WasPressedThisFrame())
            SetOnOff();
    }
}
