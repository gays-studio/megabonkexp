using Assets.Scripts.Managers;
using UnityEngine;

public class AmbienceController : MonoBehaviour
{
	public AudioClip dungeonAmbience;

	public AudioSource audioSource;

	private void Start()
	{
		audioSource.clip = MapController.currentMap.ambience;
		audioSource.Play();
		if (GameManager.Instance != null && GameManager.Instance.isCrypt)
		{
			audioSource.clip = dungeonAmbience;
			audioSource.Play();
		}
	}

	private void Awake()
	{
		GameManager.A_DungeonStarted += OnDungeonStarted;
		GameManager.A_DungeonEnded += OnDungeonEnded;
	}

	private void OnDestroy()
	{
		GameManager.A_DungeonStarted -= OnDungeonStarted;
		GameManager.A_DungeonEnded -= OnDungeonEnded;
	}

	private void OnDungeonStarted()
	{
		audioSource.clip = dungeonAmbience;
		audioSource.Play();
	}

	private void OnDungeonEnded()
	{
		audioSource.clip = MapController.currentMap.ambience;
		audioSource.Play();
	}
}
