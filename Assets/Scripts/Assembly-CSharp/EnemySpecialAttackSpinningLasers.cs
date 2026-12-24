using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Assets.Scripts.Managers;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class EnemySpecialAttackSpinningLasers : EnemySpecialAttackPrefab
{
	public Rigidbody rb;

	public Transform disk;

	public Transform laserParent;

	private Transform[] lasers;

	private float overAtTime;

	private float startedAtTime;

	private float laserLength = 250f;

	private float maxLaserLength = 250f;

	private Vector3 defaultScale;

	private float defaultVolume;

	public AudioSource audio;

	private float audioFadeTime = 1f;

	private float damageCooldown = 0.1f;

	private float nextDamageReadyTime;

	public float defaultSpinSpeed;

	public float diskRotationSpeed;

	private float spinSpeed;

	private float spinAngle;

	private float spinPhaseOffset;

	protected override void Init()
	{
		if (defaultScale == Vector3.zero)
		{
			OnceInit();
		}
		startedAtTime = MyTime.time;
		overAtTime = startedAtTime + base.specialAttack.duration;
		nextDamageReadyTime = startedAtTime + 0.75f;
		laserLength = 1f;
		audio.volume = 0f;
		spinSpeed = defaultSpinSpeed;
		if (MapController.GetStageIndex() > 0)
		{
			spinSpeed *= 1f + (float)MapController.GetStageIndex() * 0.4f;
		}
	}

	private void OnceInit()
	{
		defaultScale = base.transform.localScale;
		defaultVolume = audio.volume;
		lasers = new Transform[laserParent.transform.childCount];
		for (int i = 0; i < laserParent.transform.childCount; i++)
		{
			lasers[i] = laserParent.transform.GetChild(i);
		}
	}

	private void FixedUpdate()
	{
		if (MyTime.time >= overAtTime)
		{
			ReturnToPool();
			base.gameObject.SetActive(value: false);
			return;
		}
		if (MyTime.time - startedAtTime < audioFadeTime)
		{
			float num = (MyTime.time - startedAtTime) / audioFadeTime;
			audio.volume = Mathf.Lerp(0f, defaultVolume, num);
			laserLength = Mathf.Lerp(0f, maxLaserLength, Easing.InCirc(num));
		}
		else if (MyTime.time >= overAtTime - audioFadeTime)
		{
			float t = (MyTime.time - (overAtTime - audioFadeTime)) / audioFadeTime;
			audio.volume = Mathf.Lerp(defaultVolume, 0f, t);
			laserLength = Mathf.Lerp(maxLaserLength, 0f, t);
		}
		else
		{
			audio.volume = defaultVolume;
			laserLength = maxLaserLength;
		}
		Vector3 position = enemy.GetCenterPosition() + Vector3.down * enemy.GetHeight() * 0.15f;
		rb.MovePosition(position);
		RotationStuff();
		Transform[] array = lasers;
		foreach (Transform transform in array)
		{
			if (Physics.Raycast(transform.transform.position, transform.transform.forward, out var hitInfo, laserLength, GameManager.Instance.whatIsGroundAndObjects))
			{
				transform.transform.localScale = new Vector3(1f, 1f, hitInfo.distance);
			}
			else
			{
				transform.transform.localScale = new Vector3(1f, 1f, laserLength);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(MyTime.time < nextDamageReadyTime))
		{
			nextDamageReadyTime = MyTime.time + damageCooldown;
			float damage = base.specialAttack.GetDamage(enemy);
			MyPlayer.Instance.inventory.playerHealth.DamagePlayerExternal(damage, 0f, Vector3.up, ignoreShield: false, "Enemy", GetDamageFlags());
		}
	}

	private void RotationStuff()
	{
		Vector3 forward = MyPlayer.Instance.transform.position - disk.position;
		Quaternion b = Quaternion.LookRotation(forward, Vector3.up);
		disk.rotation = Quaternion.Slerp(disk.rotation, b, diskRotationSpeed * MyTime.fixedDeltaTime);
		spinAngle = Mathf.Repeat(spinAngle + spinSpeed * MyTime.fixedDeltaTime, 360f);
		Vector3 up = disk.up;
		Vector3 vector = Vector3.ProjectOnPlane(Vector3.right, up);
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.ProjectOnPlane(Vector3.forward, up);
		}
		vector.Normalize();
		Quaternion quaternion = Quaternion.LookRotation(Vector3.Cross(vector, up), up);
		Quaternion quaternion2 = Quaternion.AngleAxis(spinAngle + spinPhaseOffset, up);
		laserParent.transform.SetPositionAndRotation(disk.position, quaternion2 * quaternion);
	}
}
