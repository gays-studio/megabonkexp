using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenal
{
	public class RetroFireProjectile : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CShoot_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RetroFireProjectile _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F69E4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F6A34) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CShoot_003Ed__17(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F694E) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F6A00) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public GameObject[] projectiles;

		[Header("GUI Links")]
		public Text missileNameText;

		public Toggle fullAutoButton;

		public Slider speedSlider;

		public bool cleanUpMissileName;

		[Header("Projectile Settings")]
		public Transform spawnPosition;

		[HideInInspector]
		public int currentProjectile;

		public float speed;

		public float spawnOffset;

		[Header("Firing Settings")]
		public float fireRate;

		public bool isFullAuto;

		[Header("Gun Settings")]
		public GameObject gunPrefab;

		public float gunOffset;

		private bool canShoot;

		private GameObject instantiatedGun;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F55F8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F5ACF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CShoot_003Ed__17))]
		private IEnumerator Shoot()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F60FD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void ShootProjectile()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F61DB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void UpdateGunPositionAndRotation()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F5C22) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void nextEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F6658) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void previousEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x22F6686) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateDisplayName()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F5913) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private string CleanUpMissileName(string name)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F679B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnSpeedSliderChanged(float value)
		{
		}

		public RetroFireProjectile()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F68EE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
