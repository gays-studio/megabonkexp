using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class Lava : MonoBehaviour
{
	private bool isCameraUnder;

	private bool isPlayerUnder;

	private bool isDamageZone;

	private MapData mapData;

	private StageData stageData;

	public static Action A_CameraEnterWater;

	public static Action A_CameraExitWater;

	public static Action A_PlayerEnterWater;

	public static Action A_PlayerExitWater;

	public GameObject splashFx;

	private float nextDamageTime;

	private float damageInterval;

	private float damage;

	private string damageSource;

	private Collider collider;

	private Bounds bounds;

	private Vector3 lastPos;

	private float threshold;

	private float nextSplashTime;

	private float splashInterval;

	public Color color
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22DFBDA) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DFC29) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateBounds()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DFC9C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckBounds()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DFD0A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DFE19) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E00D9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Lava()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E07BE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
