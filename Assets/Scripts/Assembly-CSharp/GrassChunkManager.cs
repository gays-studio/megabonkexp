using System;
using System.Collections.Generic;
using UnityEngine;

public class GrassChunkManager : MonoBehaviour
{
	private struct GrassInstance
	{
		public Vector3 position;

		public float rotationY;
	}

	private struct GrassData
	{
		public Matrix4x4 transform;
	}

	public Mesh grassMesh;

	public Material grassMaterial;

	public int grassPerChunk = 500;

	public int chunkSize = 16;

	public int renderDistance = 3;

	public float yThreshold = 7f;

	public LayerMask layerMask;

	public bool testWithoutPlayer;

	private int currentGrassPerChunk;

	private Vector2Int currentChunk;

	private Dictionary<Vector2Int, List<GrassInstance>> precomputedGrassPositions = new Dictionary<Vector2Int, List<GrassInstance>>();

	private List<GrassData> allGrassDataList = new List<GrassData>();

	private ComputeBuffer allGrassBuffer;

	private ComputeBuffer argsBuffer;

	private readonly uint[] args = new uint[5];

	public void Set(Material material, int grassPerChunk)
	{
		grassMaterial = material;
		this.grassPerChunk = grassPerChunk;
	}

	private void Awake()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Combine(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
		currentGrassPerChunk = grassPerChunk;
		argsBuffer = new ComputeBuffer(1, args.Length * 4, ComputeBufferType.IndirectArguments);
	}

	private void Start()
	{
		if (SaveManager.Instance?.config != null)
		{
			UpdateGrassQuality(SaveManager.Instance.config.cfVideoSettings.grass_quality);
		}
	}

	private void Update()
	{
		if (!testWithoutPlayer)
		{
			if (PlayerCamera.Instance == null)
			{
				return;
			}
			base.transform.position = PlayerCamera.Instance.transform.position;
		}
		Vector2Int playerChunk = GetPlayerChunk();
		if (playerChunk != currentChunk)
		{
			currentChunk = playerChunk;
			UpdateChunks();
		}
		RenderGrass();
		grassMaterial.SetVector("_PlayerPos", base.transform.position);
		grassMaterial.SetFloat("_RenderDistance", chunkSize * renderDistance);
	}

	private Vector2Int GetPlayerChunk()
	{
		Vector3 position = base.transform.position;
		int x = Mathf.FloorToInt(position.x / (float)chunkSize);
		int y = Mathf.FloorToInt(position.z / (float)chunkSize);
		return new Vector2Int(x, y);
	}

	private void UpdateChunks()
	{
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (Vector2Int key in precomputedGrassPositions.Keys)
		{
			if (Vector2Int.Distance(key, currentChunk) > (float)renderDistance)
			{
				list.Add(key);
			}
		}
		foreach (Vector2Int item in list)
		{
			precomputedGrassPositions.Remove(item);
		}
		for (int i = -renderDistance; i <= renderDistance; i++)
		{
			for (int j = -renderDistance; j <= renderDistance; j++)
			{
				Vector2Int vector2Int = new Vector2Int(currentChunk.x + i, currentChunk.y + j);
				if (!precomputedGrassPositions.ContainsKey(vector2Int))
				{
					GenerateGrassForChunk(vector2Int);
				}
			}
		}
		RebuildGrassBuffer();
	}

	private void GenerateGrassForChunk(Vector2Int chunkCoord)
	{
		List<GrassInstance> list = new List<GrassInstance>();
		for (int i = 0; i < currentGrassPerChunk; i++)
		{
			float x = (float)(chunkCoord.x * chunkSize) + UnityEngine.Random.Range(0f, chunkSize);
			float z = (float)(chunkCoord.y * chunkSize) + UnityEngine.Random.Range(0f, chunkSize);
			if (GetTerrainHeight(x, z, out var height))
			{
				float rotationY = UnityEngine.Random.Range(0f, 360f);
				list.Add(new GrassInstance
				{
					position = new Vector3(x, height, z),
					rotationY = rotationY
				});
			}
		}
		precomputedGrassPositions[chunkCoord] = list;
	}

	private void RebuildGrassBuffer()
	{
		allGrassDataList.Clear();
		foreach (List<GrassInstance> value in precomputedGrassPositions.Values)
		{
			foreach (GrassInstance item in value)
			{
				Matrix4x4 transform = Matrix4x4.TRS(item.position, Quaternion.Euler(0f, item.rotationY, 0f), Vector3.one);
				allGrassDataList.Add(new GrassData
				{
					transform = transform
				});
			}
		}
		allGrassBuffer?.Release();
		if (allGrassDataList.Count != 0)
		{
			allGrassBuffer = new ComputeBuffer(allGrassDataList.Count, 64);
			allGrassBuffer.SetData(allGrassDataList);
			args[0] = grassMesh.GetIndexCount(0);
			args[1] = (uint)allGrassDataList.Count;
			args[2] = grassMesh.GetIndexStart(0);
			args[3] = grassMesh.GetBaseVertex(0);
			args[4] = 0u;
			argsBuffer.SetData(args);
		}
	}

	private void RenderGrass()
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		// WebGL does not support DrawMeshInstancedIndirect or StructuredBuffer-backed
		// compute buffers; skip rendering to avoid an exception every frame.
		return;
#else
		if (allGrassBuffer != null && allGrassDataList.Count != 0)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			materialPropertyBlock.SetBuffer("_GrassBuffer", allGrassBuffer);
			grassMaterial.SetBuffer("_GrassBuffer", allGrassBuffer);
			Bounds bounds = new Bounds(base.transform.position, new Vector3(renderDistance * chunkSize * 2, 50f, renderDistance * chunkSize * 2));
			Graphics.DrawMeshInstancedIndirect(grassMesh, 0, grassMaterial, bounds, argsBuffer, 0, materialPropertyBlock);
		}
#endif
	}

	private bool GetTerrainHeight(float x, float z, out float height)
	{
		height = 0f;
		if (Physics.Raycast(new Vector3(x, 200f, z), Vector3.down, out var hitInfo, 9999f, layerMask) && hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Ground") && hitInfo.normal.y >= 0.8746197f && hitInfo.point.y >= yThreshold)
		{
			height = hitInfo.point.y;
			return true;
		}
		return false;
	}

	private void UpdateGrassQuality(int quality)
	{
		switch (quality)
		{
		case 0:
			currentGrassPerChunk = Mathf.RoundToInt((float)grassPerChunk * 0.05f);
			break;
		case 1:
			currentGrassPerChunk = Mathf.RoundToInt((float)grassPerChunk * 0.35f);
			break;
		case 2:
			currentGrassPerChunk = grassPerChunk;
			break;
		}
		precomputedGrassPositions.Clear();
		UpdateChunks();
	}

	private void OnSettingUpdated(string setting, object oldValue, object newValue)
	{
		if (setting == "grass_quality")
		{
			UpdateGrassQuality((int)newValue);
		}
	}

	private void OnDestroy()
	{
		CurrentSettings.A_SettingUpdated = (Action<string, object, object>)Delegate.Remove(CurrentSettings.A_SettingUpdated, new Action<string, object, object>(OnSettingUpdated));
		allGrassBuffer?.Release();
		argsBuffer?.Release();
	}

	private void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Gizmos.color = Color.green;
		foreach (Vector2Int key in precomputedGrassPositions.Keys)
		{
			Vector3 center = new Vector3((float)(key.x * chunkSize) + (float)chunkSize * 0.5f, 0f, (float)(key.y * chunkSize) + (float)chunkSize * 0.5f);
			Gizmos.DrawWireCube(center, new Vector3(chunkSize, 1f, chunkSize));
		}
		Gizmos.color = Color.yellow;
		Vector2Int playerChunk = GetPlayerChunk();
		Vector3 center2 = new Vector3((float)(playerChunk.x * chunkSize) + (float)chunkSize * 0.5f, 0f, (float)(playerChunk.y * chunkSize) + (float)chunkSize * 0.5f);
		Gizmos.DrawWireCube(center2, new Vector3(chunkSize, 1f, chunkSize));
	}
}
