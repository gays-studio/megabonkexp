using Assets.Scripts.Actors.Player;
using UnityEngine;

public class FootstepFx : MonoBehaviour
{
	public RandomSfx sfx;

	public ParticleSystem ps;

	private bool inited;

	private void Awake()
	{
		if (!inited)
		{
			inited = true;
			sfx.sounds = DataManager.Instance.GetCharacterData(MyPlayer.Instance.character).audioFootsteps;
		}
	}

	private void OnEnable()
	{
		sfx.Play();
		ps.Play();
	}
}
