using Cpp2IlInjected;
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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234BE51) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	public float meshWorldSize
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234BEF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	public MeshSettings()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234BF70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static MeshSettings()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x234BFC4) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
