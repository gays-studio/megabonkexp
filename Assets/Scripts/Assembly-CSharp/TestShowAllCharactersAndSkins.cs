using Cpp2IlInjected;
using UnityEngine;

public class TestShowAllCharactersAndSkins : MonoBehaviour
{
	public CharacterData[] characters;

	public SkinData[] skins;

	public Transform startPoint;

	public GameObject playerRendererPrefab;

	public float xSpacing;

	public float zSpacing;

	private void Start()
	{
		SpawnAllCharactersAndSkins();
	}

	private void SpawnAllCharactersAndSkins()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235E2BB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
