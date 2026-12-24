using Coffee.UIExtensions;
using Cpp2IlInjected;
using UnityEngine;

public class MenuParticles : MonoBehaviour
{
	public GameObject coinEffect;

	public GameObject cointEffectParent;

	public UIParticleAttractor coinAttractor;

	public static MenuParticles Instance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x23426AA) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	public void CoinEffect(Vector3 position)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2342752) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void OnCoinCollected()
	{
	}
}
