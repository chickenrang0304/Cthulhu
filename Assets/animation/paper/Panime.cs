using UnityEngine;
using UnityEngine.InputSystem;

public class panime : MonoBehaviour
{
    private const string OpenParameter = "isSel";
    private const float ClipOpenY = -221f;
    private const float ClipRestY = -807f;

    private InputAction spaceOnOff;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private Animator animator;
    [SerializeField] private RectTransform reportImage;

    private RectTransform paper;
    private RectTransform placement;
    private RectTransform canvasRect;
    private float authoredVerticalScale;
    private Vector2 lastCanvasSize;

    public bool IsOpen => animator != null && animator.isActiveAndEnabled && animator.isInitialized &&
        (animator.GetBool(OpenParameter) || !animator.GetCurrentAnimatorStateInfo(0).IsName("Pnone"));

    private void Start()
    {
        // Some scenes use only the report's click handler, without a Paper action.
        spaceOnOff = InputSystem.actions?.FindAction("Paper");
        if (reportImage != null && popupPanel != null)
        {
            paper = popupPanel.transform as RectTransform;
            placement = paper.parent as RectTransform;
            canvasRect = placement.parent as RectTransform;
            authoredVerticalScale = paper.localScale.y * placement.localScale.y;
            RefreshPlacement();
        }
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

        animator.SetBool(OpenParameter, !animator.GetBool(OpenParameter));
    }

    private void Update()
    {
        // 버튼형 액션: 이번 프레임에 눌렸는지
        if (!DialogueMenuPause.IsBlockingInput && spaceOnOff != null &&
            spaceOnOff.WasPressedThisFrame())
            SetOnOff();
    }

    private void LateUpdate() => RefreshPlacement();

    private void RefreshPlacement()
    {
        if (canvasRect == null) return;
        var view = canvasRect.rect.size;
        if (view == lastCanvasSize || view.x <= 0f || view.y <= 0f) return;
        lastCanvasSize = view;

        float height = reportImage.rect.height * authoredVerticalScale;
        float centerOffset = (paper.rect.yMax + reportImage.anchoredPosition.y + reportImage.rect.center.y) * authoredVerticalScale;
        // Adapt the clips' vertical travel to the viewport while keeping the authored size.
        float travelScale = (view.y / 2f + height / 2f - 48f) / (ClipOpenY - ClipRestY);
        var placementScale = placement.localScale;
        placementScale.y = travelScale;
        placement.localScale = placementScale;
        var position = placement.anchoredPosition;
        position.y = -centerOffset - ClipOpenY * travelScale;
        placement.anchoredPosition = position;
        var paperScale = paper.localScale;
        paperScale.y = authoredVerticalScale / travelScale;
        paper.localScale = paperScale;
    }
}
