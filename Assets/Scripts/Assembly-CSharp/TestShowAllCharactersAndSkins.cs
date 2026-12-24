using System.Collections.Generic;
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
		Dictionary<ECharacter, List<SkinData>> dictionary = new Dictionary<ECharacter, List<SkinData>>();
		SkinData[] array = skins;
		foreach (SkinData skinData in array)
		{
			if (!dictionary.ContainsKey(skinData.character))
			{
				dictionary.Add(skinData.character, new List<SkinData>());
			}
			dictionary[skinData.character].Add(skinData);
		}
		int num = 0;
		CharacterData[] array2 = characters;
		foreach (CharacterData characterData in array2)
		{
			num++;
			for (int k = 0; k < dictionary[characterData.eCharacter].Count; k++)
			{
				Vector3 position = startPoint.position + new Vector3((float)k * xSpacing, 0f, (float)num * zSpacing);
				GameObject gameObject = UnityEngine.Object.Instantiate(playerRendererPrefab, position, Quaternion.identity);
				gameObject.GetComponent<PlayerRenderer>().SetCharacter(characterData, null, gameObject.transform.forward);
				gameObject.GetComponent<PlayerRenderer>().SetSkin(dictionary[characterData.eCharacter][k]);
			}
		}
	}
}
