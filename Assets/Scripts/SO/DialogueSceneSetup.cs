using UnityEngine;
using Yarn.Unity;

// 대화 씬이 시작될 때 선택된 캐릭터의 데이터를 씬에 적용하는 스크립트
public class DialogueSceneSetup : MonoBehaviour
{
    // 배경이 UI Image라면 맨 위에 using UnityEngine.UI; 를 추가하고
    // 아래 SpriteRenderer를 Image로 바꾸면 된다.
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private MonsterAppearanceController appearanceController;
    [SerializeField] private DialogueRunner dialogueRunner;

    [Tooltip("선택 씬을 거치지 않고 대화 씬만 바로 실행할 때 쓸 캐릭터")]
    [SerializeField] private CharacterData testData;

    private void Start()
    {
        // 선택된 캐릭터가 없으면 테스트용 데이터 사용
        CharacterData data = CharacterSelect.Selected != null
            ? CharacterSelect.Selected
            : testData;

        if (data == null)
        {
            Debug.LogError("[DialogueSceneSetup] 적용할 CharacterData가 없습니다.");
            return;
        }

        backgroundRenderer.sprite = data.background;  // 배경 적용
        appearanceController.SetCharacter(data);      // 캐릭터 스프라이트 데이터 전달
        dialogueRunner.StartDialogue(data.startNode); // 해당 캐릭터의 노드부터 대화 시작
    }
}