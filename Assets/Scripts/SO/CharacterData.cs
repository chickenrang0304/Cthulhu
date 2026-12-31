using UnityEngine;
using Yarn.Unity;

// 캐릭터 한 명의 대화 씬 설정을 담는 데이터
[CreateAssetMenu(menuName = "VN/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("기본 정보")]
    public string characterName;  // 캐릭터 이름
    public Sprite background;     // 대화 씬 배경
    public string startNode;      // 시작할 Yarn 노드의 title


    [Header("YarnSpinner")]
    public YarnProject yarnProject;
       
    [Header("모에화 폼(필터 On) 표정별 스프라이트")]
    public Sprite normalDefault;
    public Sprite normalHappy;
    public Sprite normalAngry;

    [Header("본모습 폼(필터 Off) 표정별 스프라이트")]
    [Tooltip("본모습에서 표정 구분이 필요 없으면 3칸 모두 같은 스프라이트를 넣어도 된다")]
    public Sprite trueDefault;
    public Sprite trueHappy;
    public Sprite trueAngry;
}