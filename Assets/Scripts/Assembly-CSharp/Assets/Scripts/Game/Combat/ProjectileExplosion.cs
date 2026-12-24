using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat
{
	public class ProjectileExplosion : MonoBehaviour
	{
		private WeaponAttack weaponAttack;

		public GameObject collisionEffect;

		private Vector3 effectPos;

		private Vector3 effectDir;

		private bool useAudio;

		public void Set(WeaponAttack weaponAttack, float radius, Vector3 position, float defaultRadius)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C3697) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void CheckZone(WeaponBase weaponBase, float radius, GameObject hitEffect = null)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C38EE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void SpawnEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C3D2B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ProjectileExplosion()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C3D60) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
