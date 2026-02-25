using UnityEngine;

public class EnemyHealth1 : Health
{
protected override void Die()
{
base.Die();
Debug.Log("Enemy died");
}
}
