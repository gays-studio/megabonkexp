using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class FullMap : MonoBehaviour
{
	public Camera mapCamera;

	private float worldSize;

	private int textureSize;

	private float revealRadius;

	private Texture2D fogTexture;

	private Color32[] pixels;

	public Material mapMaterial;

	public Transform mapDisplayTransform;

	public GameObject statsWindow;

	private int mapsOpen;

	private bool[] fullyRevealed;

	private bool[] visitedCords;

	private HashSet<int> revealedIndices;

	private Vector3 lastPos;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237EE96) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237F066) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnMapToggle(bool on)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x237F1B6) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void OnGenerationComplete()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237F1F2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void InitFogTexture()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x237F32B) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237F4A1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237F62A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void QueueRevealFog(Vector3 worldPos)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237F703) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsMapOpen()
	{
		throw new AnalysisFailedException("An action of type GreaterThanRegisterSetAction at (0x237F9C4) is corrupt (Missing a comparison argument) and cannot be created as IL.");
	}

	private void RevealFog()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237FA58) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public FullMap()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237FED7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
