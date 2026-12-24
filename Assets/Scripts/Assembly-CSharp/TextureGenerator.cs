using Cpp2IlInjected;
using UnityEngine;

public static class TextureGenerator
{
	public static Texture2D textureFromColorMap(Color[] colorMap, int width, int height)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234EAC5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static Texture2D TextureFromHeightMap(float[,] heightMap)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234EB5A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static Texture2D ColorTextureFromHeightMap(float[,] heightMap, TextureData textureData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234ECEC) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
	}

	public static Color GetColor(float height, TextureData textureData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234EE84) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
