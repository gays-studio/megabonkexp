using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.InGame.FullMap;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class FullMap : MonoBehaviour
{
	public Camera mapCamera;

	private float worldSize;

	private int textureSize = 64;

	private float revealRadius = 110f;

	private Texture2D fogTexture;

	private Color32[] pixels;

	public Material mapMaterial;

	public Transform mapDisplayTransform;

	public GameObject statsWindow;

	private int mapsOpen;

	private bool[] fullyRevealed;

	private bool[] visitedCords;

	private HashSet<int> revealedIndices = new HashSet<int>();

	private Vector3 lastPos;

	private void Awake()
	{
		MapGenerationController.A_GenerationComplete += OnGenerationComplete;
		FullMapUi.A_Toggle += OnMapToggle;
	}

	private void OnDestroy()
	{
		MapGenerationController.A_GenerationComplete -= OnGenerationComplete;
		FullMapUi.A_Toggle += OnMapToggle;
	}

	private void OnMapToggle(bool on)
	{
		mapsOpen += (on ? 1 : (-1));
	}

	private void OnGenerationComplete()
	{
		mapCamera.transform.SetParent(null);
		worldSize = MapInfo.mapSize.x;
		mapCamera.transform.position = Vector3.up * 1000f;
		mapCamera.orthographicSize = worldSize * 0.5f;
		InitFogTexture();
	}

	private void InitFogTexture()
	{
		fullyRevealed = new bool[textureSize * textureSize];
		visitedCords = new bool[textureSize * textureSize];
		fogTexture = new Texture2D(textureSize, textureSize, TextureFormat.R8, mipChain: false);
		fogTexture.filterMode = FilterMode.Bilinear;
		pixels = new Color32[textureSize * textureSize];
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i] = new Color32(0, 0, 0, byte.MaxValue);
		}
		fogTexture.SetPixels32(pixels);
		fogTexture.Apply();
		mapMaterial.SetTexture("_FogTex", fogTexture);
	}

	private void Update()
	{
		if (PlayerStats.HasStats())
		{
			bool flag = MyInputManager.GetButton(MyInputManager.MapOverlay) && !MyTime.paused;
			if (flag && !mapDisplayTransform.gameObject.activeInHierarchy)
			{
				mapDisplayTransform.gameObject.SetActive(value: true);
				statsWindow.SetActive(value: true);
			}
			else if (!flag && mapDisplayTransform.gameObject.activeInHierarchy)
			{
				mapDisplayTransform.gameObject.SetActive(value: false);
				statsWindow.SetActive(value: false);
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(fogTexture == null) && !ChallengesTracker.HasChallengeModifier("blind"))
		{
			QueueRevealFog(MyPlayer.Instance.transform.position);
			if (IsMapOpen())
			{
				RevealFog();
			}
		}
	}

	private void QueueRevealFog(Vector3 worldPos)
	{
		if (Vector3.Distance(MyPlayer.Instance.transform.position, lastPos) < 1f)
		{
			return;
		}
		lastPos = MyPlayer.Instance.transform.position;
		float num = (0f - worldSize) * 0.5f;
		float num2 = worldSize * 0.5f;
		if (!(worldPos.x < num) && !(worldPos.z > num2) && !(worldPos.x > num2) && !(worldPos.z < num))
		{
			int num3 = (int)((worldPos.x + num2) / worldSize * (float)textureSize);
			int num4 = (int)((worldPos.z + num2) / worldSize * (float)textureSize);
			int num5 = num4 * textureSize + num3;
			if (num5 >= 0 && num5 < textureSize * textureSize && !visitedCords[num5])
			{
				visitedCords[num5] = true;
				revealedIndices.Add(num5);
			}
		}
	}

	private bool IsMapOpen()
	{
		return mapsOpen > 0;
	}

	private void RevealFog()
	{
		if (revealedIndices.Count <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (int revealedIndex in revealedIndices)
		{
			int num = revealedIndex % textureSize;
			int num2 = revealedIndex / textureSize;
			int num3 = Mathf.CeilToInt(revealRadius / worldSize * (float)textureSize);
			int num4 = num3 * num3;
			for (int i = -num3; i <= num3; i++)
			{
				for (int j = -num3; j <= num3; j++)
				{
					int num5 = num + i;
					int num6 = num2 + j;
					if (num5 < 0 || num6 < 0 || num5 >= textureSize || num6 >= textureSize)
					{
						continue;
					}
					int num7 = num6 * textureSize + num5;
					if (fullyRevealed[num7])
					{
						continue;
					}
					int num8 = i * i + j * j;
					if (num8 <= num4)
					{
						float num9 = Easing.InPower(Mathf.Clamp01(Mathf.Sqrt(num8) / (float)num3), 5);
						byte b = (byte)((num9 < 0.01f) ? 255f : ((1f - num9) * 255f));
						if (b > pixels[num7].r)
						{
							pixels[num7] = new Color32(b, b, b, byte.MaxValue);
							flag = true;
							if (b == byte.MaxValue)
							{
								fullyRevealed[num7] = true;
							}
						}
					}
				}
			}
		}
		revealedIndices.Clear();
		if (flag)
		{
			fogTexture.SetPixels32(pixels);
			fogTexture.Apply();
		}
	}
}
