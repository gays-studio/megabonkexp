using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu]
public class TerrainData : UpdateableData
{
	public float uniformScale;

	public bool useFalloff;

	public float heightMultiplier;

	public AnimationCurve heightCurve;

	public float minHeight
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234C03B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	public float maxHeight
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234C07B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	public TerrainData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234C0B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
