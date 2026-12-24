using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives.ImplementationsFuckYou
{
	public class AbilityDash : ActiveAbility
	{
		private float dashDuration;

		private float dashOverAtTime;

		private bool isDashing;

		private Vector3 dashDir;

		private Vector3 preDashVel;

		private float dashSpeed;

		private float dashSpeedToUse;

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void UseImplementation()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B4EE5) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void DashFinished()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B5489) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B5653) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override float GetCooldown()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22B5728) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public AbilityDash()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B4E50) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
