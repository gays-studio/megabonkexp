using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class MapGenerationFinalBoss : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CGenerateMap_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MapGenerationFinalBoss _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D5E54) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D5EA4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CGenerateMap_003Ed__15(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22D58C9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D5E70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public MapData testMapData;

	public StageData testStageData;

	public GameManager gameManager;

	public Transform spawnTransform;

	public GrassChunkManager grassRenderer;

	public GameObject colliderBox;

	public MinimapMesh minimapMesh;

	public GameObject spawnPortal;

	public MeshRenderer worldMeshRenderer;

	public MeshFilter worldMeshFilter;

	public MeshRenderer[] renderersForMaterial;

	public Light sunLight;

	private Vector3 spawnPosition;

	private Vector3 spawnDirection;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D577D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CGenerateMap_003Ed__15))]
	private IEnumerator GenerateMap()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D57FD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public GameObject Spawn()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D1B4C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
