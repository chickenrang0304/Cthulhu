using UnityEditor.U2D.Animation;
using UnityEngine;
using Yarn.Unity;

// 대화 상대를 고르면 해당 캐릭터의 대본을 시작시키는 스크립트
public class CounselSelector : MonoBehaviour
{
    // 인스펙터에서 씬의 Dialogue Runner를 끌어다 넣음
    [SerializeField] private DialogueRunner dialogueRunner;

    // 선택 버튼의 OnClick에서 호출 (버튼마다 다른 CharacterData를 넘김)
    public void SelectCharacter(CharacterData character)
    {
        // 이미 다른 대화가 진행 중이면 먼저 멈춤 (겹쳐 실행되는 것 방지)
        if (dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.Stop();
        }

        // 고른 캐릭터의 시작 노드부터 대화를 시작
        dialogueRunner.StartDialogue(character.startNode);
    }
}