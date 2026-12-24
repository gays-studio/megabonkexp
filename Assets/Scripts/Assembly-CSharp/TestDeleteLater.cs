using Assets.Scripts.Actors.Player;
using UnityEngine;

public class TestDeleteLater : MonoBehaviour
{
	public class Hoverboard
	{
		public void Do()
		{
		}
	}

	private Rigidbody[] rbs;

	public GameObject ragdoll;

	public GameObject torso;

	private void MakeRagdoll()
	{
		ragdoll.gameObject.SetActive(true);
		ragdoll.transform.SetParent(null);
		ragdoll.transform.position = MyPlayer.Instance.playerRenderer.transform.position;
		MyPlayer.Instance.playerRenderer.gameObject.SetActive(false);
		Vector3 velocity = MyPlayer.Instance.playerMovement.GetVelocity();
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		MyPlayer.Instance.playerMovement.GetRb().isKinematic = true;
		Rigidbody[] componentsInChildren2 = ragdoll.GetComponentsInChildren<Rigidbody>(includeInactive: true);
		foreach (Rigidbody obj in componentsInChildren2)
		{
			obj.velocity = velocity;
			obj.interpolation = RigidbodyInterpolation.Interpolate;
			obj.maxAngularVelocity = 99999f;
			obj.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			obj.AddTorque(UnityEngine.Random.insideUnitSphere * 10f, ForceMode.Impulse);
		}
		MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.CorruptSword, enable: false);
		MyPlayer.Instance.inventory.weaponInventory.ToggleWeapon(EWeapon.HeroSword, enable: false);
	}

	private void LateUpdate()
	{
	}

	public void HoverboardFlying()
	{
		new Hoverboard().Do();
	}
}
