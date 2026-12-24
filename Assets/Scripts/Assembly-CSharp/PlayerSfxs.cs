using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Movement;
using Assets.Scripts.Utility;
using UnityEngine;

public class PlayerSfxs : MonoBehaviour
{
	public static PlayerSfxs Instance;

	public RandomSfx sourceEvade;

	public RandomSfx sourceFlex;

	public RandomSfx slideStart;

	public AudioSource slideLoop;

	public AudioClip evade;

	public AudioClip evadePhantom;

	public AudioSource windAudio;

	private float maxVolume = 0.32f;

	private float maxPitch = 1.8f;

	private float minSpeed = 7f;

	private float maxSpeed = 55f;

	public GameObject grindFx;

	public RandomSfx sourceGrindAction;

	public RandomSfx sourceGrindLoop;

	public AudioClip grindStart;

	public AudioClip grindStop;

	private float avgSpeed;

	private bool wasPlayingGrind;

	private void Start()
	{
		MyTime.A_Pause = (Action<bool>)Delegate.Combine(MyTime.A_Pause, new Action<bool>(OnPause));
	}

	private void OnDestroy()
	{
		MyTime.A_Pause = (Action<bool>)Delegate.Remove(MyTime.A_Pause, new Action<bool>(OnPause));
	}

	private void Update()
	{
		if (!MyTime.paused && !(MyPlayer.Instance?.playerMovement.GetRb() == null))
		{
			UpdateSliding();
			UpdateWind();
		}
	}

	public void Evade(bool phantom)
	{
		sourceEvade.sounds = new AudioClip[1] { phantom ? evadePhantom : evade };
		sourceEvade.Play();
	}

	public void Flex()
	{
		sourceFlex.Play();
	}

	public void StartGrind()
	{
		sourceGrindAction.sounds = new AudioClip[1] { grindStart };
		sourceGrindAction.Play();
		sourceGrindLoop.Play();
		grindFx.SetActive(value: true);
	}

	public void StopGrind()
	{
		sourceGrindAction.sounds = new AudioClip[1] { grindStop };
		sourceGrindAction.Play();
		sourceGrindLoop.Stop();
		grindFx.SetActive(value: false);
	}

	private void UpdateSliding()
	{
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null || MyPlayer.Instance.character == ECharacter.TonyMcZoom)
		{
			return;
		}
		if (MyPlayer.Instance.IsDead())
		{
			if (slideLoop.isPlaying)
			{
				slideLoop.Stop();
			}
			return;
		}
		bool flag = (MyPlayer.Instance.playerMovement.GetMovementState() & EMovementState.Sliding) != 0 && (MyPlayer.Instance.playerMovement.GetMovementState() & EMovementState.Airborne) == 0;
		float b = (flag ? 0.35f : 0f);
		slideLoop.volume = Mathf.Lerp(slideLoop.volume, b, Time.deltaTime * 12f);
		if (flag)
		{
			if (!slideLoop.isPlaying)
			{
				slideStart.Play();
				slideLoop.Play();
			}
		}
		else if (slideLoop.volume <= 0.05f)
		{
			slideLoop.volume = 0f;
			slideLoop.Stop();
		}
	}

	private void UpdateWind()
	{
		if (!(MyPlayer.Instance == null))
		{
			float b = Mathf.Clamp(MyPlayer.Instance.playerMovement.GetVelocity().magnitude - minSpeed, 0f, maxSpeed);
			avgSpeed = Mathf.Lerp(avgSpeed, b, Time.deltaTime * 4f);
			float num = avgSpeed / maxSpeed;
			windAudio.volume = maxVolume * num;
			windAudio.pitch = 1f + num * maxPitch;
		}
	}

	private void OnPause(bool pause)
	{
		if (pause)
		{
			sourceGrindLoop.s.Pause();
			windAudio.Pause();
		}
		else
		{
			sourceGrindLoop.s.UnPause();
			windAudio.UnPause();
		}
	}
}
