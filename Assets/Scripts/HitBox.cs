// Scripts/Combat/Hitbox.cs
using UnityEngine;

public class Hitbox : MonoBehaviour
{
	public float radius = 1f;
	public LayerMask targetLayer;

	public void CheckHit(WeaponData weaponData)
	{
		Collider[] hits = Physics.OverlapSphere(transform.position, radius, targetLayer);
		foreach (var hit in hits)
		{
			var damageable = hit.GetComponent<Damageable>();
			if (damageable != null)
			{
				damageable.TakeDamage(weaponData.damage);
			}
		}
	}
}