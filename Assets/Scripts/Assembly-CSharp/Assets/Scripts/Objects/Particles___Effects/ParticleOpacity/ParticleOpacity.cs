using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Objects.Particles___Effects.ParticleOpacity
{
	public class ParticleOpacity : MonoBehaviour
	{
		public enum EOpacityCurve
		{
			Linear = 0,
			OutCirc = 1,
			Custom = 2
		}

		public ParticleSystem[] particleSystems;

		public float[] defaultOpacitiesParticles;

		public TrailRenderer[] trails;

		public float[] defaultOpacitiesTrailsStart;

		public float[] defaultOpacitiesTrailsEnd;

		public LineRenderer[] lines;

		public float[] defaultOpacitiesLinesStart;

		public float[] defaultOpacitiesLinesEnd;

		public MeshRenderer[] meshRenderer;

		public EffectPlayer effectPlayer;

		public bool subscribeToOpacityChange;

		private bool queueRefreshForce;

		private bool queueRefresh;

		private float readyAtTime;

		private float cooldown;

		private float lastSetOpacity;

		private bool isHidden;

		public EOpacityCurve opacityCurve;

		public AnimationCurve customCurve;

		[Header("Projectile Auto Opacity")]
		public bool useProjectileAutoOpacity;

		public ProjectileBase projectileBase;

		public ConstantAttack constantAttack;

		public float autoMinSize;

		public float autoMaxSize;

		public float minOpacity;

		public bool useScaleWithoutProjectileData;

		private string particleOpacitySettingName;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224F397) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224F5A7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnEnable()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x224F730) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void Refresh()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224F742) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void Refresh(bool force = false)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x224F800) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private float GetAutoOpacity()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225031E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void TryValidate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225062C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnSettingUpdated(string name, object oldValue, object newValue)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2250A33) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2250A79) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ParticleOpacity()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2250BBF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
