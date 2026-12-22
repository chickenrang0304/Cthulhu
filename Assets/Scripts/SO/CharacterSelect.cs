using UnityEngine;
using UnityEngine.SceneManagement;

// 선택한 캐릭터를 저장하고 대화 씬으로 이동시키는 스크립트
public class CharacterSelect : MonoBehaviour
{
    // 선택된 캐릭터. static이라 씬이 바뀌어도 값이 유지된다.
    public static CharacterData Selected { get; private set; }

    [SerializeField] private SceneManager sceneManager; // 직접 만든 SceneManager

    // 캐릭터 버튼의 OnClick에 연결하는 함수
    public void Select(CharacterData data)
    {
        Selected = data;                           // 선택한 캐릭터 저장
        sceneManager.ChangeCounselScene(); // 대화 씬으로 이동
    }
}