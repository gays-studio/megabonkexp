using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{
	[AddComponentMenu("Rewired/Rewired Event System")]
	public class RewiredEventSystem : EventSystem
	{
		[Tooltip("If enabled, the Event System will be updated every frame even if other Event Systems are enabled. Otherwise, only EventSystem.current will be updated.")]
		[SerializeField]
		private bool _alwaysUpdate;

		public bool alwaysUpdate
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E04E3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		protected override void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E053A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public RewiredEventSystem()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21E06EE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
