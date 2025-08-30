using UnityEngine;

public enum AttackCheckType
{
	HitBox,   // 近战碰撞体
}

[CreateAssetMenu(menuName = "ARPG/WeaponData")]
public class WeaponData : ScriptableObject
{
	public string weaponName;
	public int damage;
	public float critRate;
	public bool isTwoHanded;
	public string leftAttackAnim;
	public string rightAttackAnim;
	public AttackCheckType attackCheckType; // 新增字段

	public string GetAttackAnim(HandType hand)
	{
		return hand == HandType.Left ? leftAttackAnim : rightAttackAnim;
	}
}