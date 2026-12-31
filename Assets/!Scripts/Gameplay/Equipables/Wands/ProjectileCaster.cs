using FishNet.Object;
using Game.Gameplay;
using UnityEngine;

namespace Game.Gameplay
{
	[RequireComponent(typeof(WandBase))]
	public class ProjectileCaster : NetworkBehaviour
	{
		[SerializeField] private ProjectileCasterData projCasterData;
		[SerializeField] private Transform projectileSpawnPoint;

		private WandBase wand;

		private void Awake()
		{
			wand = GetComponent<WandBase>();
		}

		private void OnEnable()
		{
			wand.SpellCasted += OnSpellCasted;
		}

		private void OnDisable()
		{
			wand.SpellCasted -= OnSpellCasted;
		}

		private void OnSpellCasted() => LaunchProjectile();

		[ServerRpc(RequireOwnership = true)]
		public void LaunchProjectile()
		{
			var currProjectile = Instantiate(projCasterData.projectile, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
			Spawn(currProjectile.NetworkObject);

			currProjectile.RB.AddForce(currProjectile.transform.forward * projCasterData.projectileLaunchForce, ForceMode.VelocityChange);
		}
	}
}