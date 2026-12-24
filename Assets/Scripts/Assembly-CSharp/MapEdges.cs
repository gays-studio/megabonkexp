using UnityEngine;

public class MapEdges : MonoBehaviour
{
	public MeshRenderer edgeBot;

	public MeshRenderer edgeTop;

	public void Set(Vector3 worldCenter, Vector3 worldSize, StageData stageData)
	{
		base.gameObject.SetActive(true);
		edgeBot.gameObject.SetActive(true);
		edgeTop.gameObject.SetActive(true);
		edgeBot.transform.position = worldCenter - Vector3.up * (worldSize.y * 0.5f);
		edgeTop.transform.position = worldCenter + Vector3.up * (worldSize.y * 0.5f);
		edgeBot.transform.localScale = new Vector3(worldSize.x * 0.5f, worldSize.y * 0.5f, worldSize.z * 0.5f);
		float y = edgeTop.transform.localScale.y;
		edgeTop.transform.localScale = new Vector3(worldSize.x * 0.5f, y, worldSize.z * 0.5f);
		edgeBot.material = stageData.triplanarMaterial;
		edgeTop.material = stageData.triplanarMaterial;
	}
}
