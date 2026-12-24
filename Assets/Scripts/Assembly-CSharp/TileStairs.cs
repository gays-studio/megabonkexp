using UnityEngine;

public class TileStairs : MonoBehaviour
{
	public Renderer renderer;

	public void Set(StageData stageData)
	{
		renderer.material = stageData.m_stairs;
	}
}
