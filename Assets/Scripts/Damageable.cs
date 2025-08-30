// Scripts/Combat/Damageable.cs
using UnityEngine;

public class Damageable : MonoBehaviour
{
	public int maxHP = 100;
	private int currentHP;

	void Awake() { currentHP = maxHP; }

	public void TakeDamage(int amount)
	{
		currentHP -= amount;
		if (currentHP <= 0)
		{
			Die();
		}
		else
		{
			// 播放受击动画
		}
	}

	void Die()
	{
		// 死亡处理
	}
}