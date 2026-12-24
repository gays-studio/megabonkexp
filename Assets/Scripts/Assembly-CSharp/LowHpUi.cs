using Assets.Scripts.Actors.Player;
using UnityEngine;
using UnityEngine.UI;

public class LowHpUi : MonoBehaviour
{
	public RawImage vignette;

	private Color vignetteColor;

	private float maxOpacity;

	private void Awake()
	{
	}

	private void Update()
	{
		Color color = vignette.color;
		color.a = MyPlayer.Instance.playerEffects.GetDangerRatio() * maxOpacity;
		vignette.color = color;
	}

	public LowHpUi()
	{
		maxOpacity = 1f;
	}
}
