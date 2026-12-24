using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class Water : MonoBehaviour
{
	public MeshRenderer waterUpper;

	public MeshRenderer waterUnder;

	private bool isCameraUnder;

	private bool isPlayerUnder;

	private bool isDamageZone;

	private MapData mapData;

	private StageData stageData;

	public static Action<Water> A_CameraEnterWater;

	public static Action<Water> A_CameraExitWater;

	public static Action<Water> A_PlayerEnterWater;

	public static Action<Water> A_PlayerExitWater;

	private GameObject splashFx;

	public GameObject lavaSplashFx;

	public Material lavaMaterial;

	private float nextDamageTime;

	private float damageInterval;

	private float damage;

	private float threshold;

	private float nextSplashTime;

	private float splashInterval;

	public Color color
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22FA5EA) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public void Set(MapData mapData, StageData stageData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FA685) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetFloorIsLava()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FA751) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22FA7F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22FAA0A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Water()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22FB1EE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
