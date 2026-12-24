using UnityEngine;

[CreateAssetMenu]
public class MeshSettings : UpdatableData
{
	public const int numSupportedLODs = 5;

	public const int numSupportedChunkSizes = 9;

	public const int numSupportedFlatshadedChunkSizes = 3;

	public static readonly int[] supportedChunkSizes;

	public float meshScale;

	public bool useFlatShading;

	[Range(0f, 8f)]
	public int chunkSizeIndex;

	[Range(0f, 2f)]
	public int flatshadedChunkSizeIndex;

	public int numVertsPerLine
	{
		get
		{
			return supportedChunkSizes[useFlatShading ? flatshadedChunkSizeIndex : chunkSizeIndex] + 5;
		}
	}

	public float meshWorldSize
	{
		get
		{
			return (float)(numVertsPerLine - 3) * meshScale;
		}
	}

	public MeshSettings()
	{
		meshScale = 2.5f;
	}

	static MeshSettings()
	{
		supportedChunkSizes = new int[9] { 48, 72, 96, 120, 144, 168, 192, 216, 240 };
	}
}
