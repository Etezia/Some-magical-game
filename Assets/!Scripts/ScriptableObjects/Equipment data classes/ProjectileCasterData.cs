using UnityEngine;
using Game.Gameplay;

[CreateAssetMenu(fileName = "ProjectileCasterData", menuName = "Scriptable Objects/Projectile Caster Data")]
public class ProjectileCasterData : ScriptableObject
{
	[field: SerializeField] public Projectile projectile { get; private set; }
	[field: SerializeField] public float projectileLaunchForce { get; private set; }
}
