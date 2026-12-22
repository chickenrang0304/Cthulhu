using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

// SAN 연동 필터(모에화/본모습)와 얀 스피너 표정 시스템을 하나로 통합한 컨트롤러.
// 스프라이트는 CharacterData(SO)에서 가져오고,
// 매 프레임 (현재 폼 x 현재 표정) 조합으로 무엇을 보여줄지 결정한다.
public class MonsterAppearanceController : MonoBehaviour
{
    [Header("비주얼")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("SAN 연동")]
    [SerializeField] private SanityManager sanityManager;
    [SerializeField] private float sanityDrainPerSecond = 1f;

    [Header("Dialogue Runner 연결")]
    [SerializeField] private DialogueRunner dialogueRunner;

    public FilterOnOffUI FilterUI;

    // 현재 캐릭터의 데이터. DialogueSceneSetup이 SetCharacter()로 넣어준다.
    private CharacterData characterData;

    // 현재 표정 상태. Yarn 커맨드로 값이 바뀌고, Update()는 이 값을 참고만 한다.
    private string currentExpression = "default";

    private void OnEnable()
    {
        // <<expression happy>> 형태로 호출할 수 있게 커맨드 등록
        if (dialogueRunner != null)
        {
            dialogueRunner.AddCommandHandler<string>("expression", SetExpression);
        }
    }

    private void OnDisable()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.RemoveCommandHandler("expression");
        }
    }

    // 표시할 캐릭터를 지정하는 함수
    public void SetCharacter(CharacterData data)
    {
        characterData = data;
        currentExpression = "default"; // 캐릭터가 바뀌면 표정도 기본으로 초기화
    }

    private void Update()
    {
        if (FilterManager.Instance == null)
        {
            return; // FilterManager가 아직 씬에 없으면 아무것도 안 함
        }

        // Tab 키로 필터 전환
        if (!DialogueMenuPause.IsBlockingInput && Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            FilterManager.Instance.ToggleFilter();
        }

        bool filterOn = FilterManager.Instance.FilterOn;

        // 본모습일 때만 SAN 드레인
        if (!filterOn)
        {
            sanityManager.DrainSanity(sanityDrainPerSecond * Time.deltaTime);
        }

        // 현재 폼과 표정에 맞는 스프라이트 적용
        ApplySprite(filterOn);

        FilterUI.SetOnOff(filterOn);
    }

    // 표정 이름을 받아서 상태만 갱신. 실제 적용은 Update()에서 처리한다.
    private void SetExpression(string expressionName)
    {
        string normalized = expressionName.ToLower();

        // 유효한 표정 이름인지 검증 (오타 방지)
        if (normalized != "happy" && normalized != "angry" && normalized != "default")
        {
            Debug.LogWarning($"[MonsterAppearanceController] 알 수 없는 표정 이름: {expressionName}");
            return;
        }

        currentExpression = normalized;
    }

    // 현재 폼과 표정을 조합해서 SO에 있는 스프라이트를 적용
    private void ApplySprite(bool filterOn)
    {
        // 아직 캐릭터가 지정되지 않았으면 아무것도 안 함
        if (characterData == null)
        {
            return;
        }

        Sprite target;

        if (filterOn)
        {
            // 모에화 폼
            target = currentExpression switch
            {
                "happy" => characterData.normalHappy,
                "angry" => characterData.normalAngry,
                _ => characterData.normalDefault,
            };
        }
        else
        {
            // 본모습 폼
            target = currentExpression switch
            {
                "happy" => characterData.trueHappy,
                "angry" => characterData.trueAngry,
                _ => characterData.trueDefault,
            };
        }

        spriteRenderer.sprite = target;
    }
}