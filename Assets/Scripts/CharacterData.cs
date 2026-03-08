using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character/Data")]
public class CharacterData : ScriptableObject
{
    public int characterID;
    public Sprite icon;
    public RuntimeAnimatorController animatorController; // 해당 캐릭터의 애니메이터(혹은 오버라이드)
    public float jumpPower;
}
/*[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character/Data")]
 * 
 * public class CharacterData : ScriptableObject
 * {
 * public int characterId;
 *  public sprite icon;
 *  public RuntimeAnimatorController animatorcontroller*/