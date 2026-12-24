using Assets.Scripts.Actors.Player;
using UnityEngine;

public class SlideEffect : MonoBehaviour
{
	public PlayerMovement playerMovement;

	public GameObject parent;

	public GameObject dirtParticles;

	private float minSpeed = 8f;

	private void Awake()
	{
		base.transform.SetParent(null);
	}

	private void Update()
	{
		if (MyPlayer.Instance?.playerMovement.GetRb() == null || MyPlayer.Instance.character == ECharacter.TonyMcZoom)
		{
			base.gameObject.SetActive(false);
			return;
		}
		float speed = playerMovement.GetSpeed();
		if (playerMovement.IsSliding() && speed >= minSpeed)
		{
			if (!parent.activeInHierarchy)
			{
				parent.SetActive(true);
			}
			base.transform.position = playerMovement.GetRbFeetPosition() + playerMovement.GetRb().velocity.normalized * 0.8f;
			base.transform.rotation = Quaternion.LookRotation(playerMovement.GetRb().velocity.normalized);
			if (playerMovement.grounded && !dirtParticles.activeInHierarchy)
			{
				dirtParticles.SetActive(true);
			}
			else if (!playerMovement.grounded && dirtParticles.activeInHierarchy)
			{
				dirtParticles.SetActive(false);
			}
		}
		else if (parent.activeInHierarchy)
		{
			parent.SetActive(false);
		}
	}
}
