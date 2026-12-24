using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace MilkShake
{
	[AddComponentMenu("MilkShake/Shaker")]
	public class Shaker : MonoBehaviour
	{
		public static List<Shaker> GlobalShakers;

		[SerializeField]
		private bool addToGlobalShakers;

		private List<ShakeInstance> activeShakes;

		public static ShakeInstance ShakeAll(IShakeParameters shakeData, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220247D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void ShakeAllSeparate(IShakeParameters shakeData, List<ShakeInstance> shakeInstances = null, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220266A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void ShakeAllFromPoint(Vector3 point, float maxDistance, IShakeParameters shakeData, List<ShakeInstance> shakeInstances = null, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2202968) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void AddShakeAll(ShakeInstance shakeInstance)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2202544) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2202DE3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2202EB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2202FB6) is corrupt (Mismatched instance parameter. Expecting an instance of MilkShake.ShakeInstance, actually {'this' (function parameter, type MilkShake.Shaker)}) and cannot be created as IL.");
		}

		public ShakeInstance Shake(IShakeParameters shakeData, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22028B7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public ShakeInstance ShakeFromPoint(Vector3 point, float maxDistance, IShakeParameters shakeData, int? seed = null)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2202BA5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void AddShake(ShakeInstance shakeInstance)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2202D69) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public Shaker()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2203189) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static Shaker()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220320F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
