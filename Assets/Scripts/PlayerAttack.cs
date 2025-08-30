using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
	public WeaponData currentWeapon;
	public Animator animator;
	private bool canAttack = true;

	public void TryAttack(HandType hand)
	{
		if (!canAttack) return;
		// 播放攻击动画
		animator.Play(currentWeapon.GetAttackAnim(hand));
		canAttack = false;
	}

	// 动画事件调用
	public void TryHit()
	{
		// 激活Hitbox或射线检测
		// 检测命中目标
	}

	// 动画事件：攻击结束
	public void OnAttackEnd()
	{
		canAttack = true;
	}
}