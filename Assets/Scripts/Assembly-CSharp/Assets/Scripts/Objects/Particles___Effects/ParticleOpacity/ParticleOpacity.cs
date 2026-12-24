using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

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
			if (effectPlayer != null)
			{
				effectPlayer.A_Played += Refresh;
			}
			if (subscribeToOpacityChange)
			{
				CurrentSettings.A_SettingUpdated += OnSettingUpdated;
			}
		}

		private void OnDestroy()
		{
			if (effectPlayer != null)
			{
				effectPlayer.A_Played -= Refresh;
			}
			if (subscribeToOpacityChange)
			{
				CurrentSettings.A_SettingUpdated -= OnSettingUpdated;
			}
		}

		private void OnEnable()
		{
			queueRefresh = true;
		}

		private void Refresh()
		{
			Refresh(force: false);
		}

		private void Refresh(bool force = false)
		{
			if (Time.time < readyAtTime && !force)
			{
				return;
			}
			readyAtTime = Time.time + cooldown;
			float num = SaveManager.Instance.config.cfVisualsSettings.particle_opacity * GetAutoOpacity();
			if (opacityCurve == EOpacityCurve.OutCirc)
			{
				num = Easing.OutCubic(num);
			}
			else if (opacityCurve == EOpacityCurve.Custom)
			{
				num = customCurve.Evaluate(num);
			}
			if (num > 0f && Mathf.Abs(num - lastSetOpacity) < 0.01f && lastSetOpacity > 0f)
			{
				return;
			}
			lastSetOpacity = num;
			if (num <= 0f)
			{
				isHidden = true;
				ParticleSystem[] array = particleSystems;
				foreach (ParticleSystem particleSystem in array)
				{
					ParticleSystem.EmissionModule emission = particleSystem.emission;
					emission.enabled = false;
					particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
				}
				TrailRenderer[] array2 = trails;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].enabled = false;
				}
				LineRenderer[] array3 = lines;
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i].enabled = false;
				}
				MeshRenderer[] array4 = meshRenderer;
				for (int i = 0; i < array4.Length; i++)
				{
					array4[i].enabled = false;
				}
				return;
			}
			if (isHidden)
			{
				isHidden = false;
				ParticleSystem[] array = particleSystems;
				for (int i = 0; i < array.Length; i++)
				{
					ParticleSystem.EmissionModule emission2 = array[i].emission;
					emission2.enabled = true;
				}
				TrailRenderer[] array2 = trails;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].enabled = true;
				}
				LineRenderer[] array3 = lines;
				for (int i = 0; i < array3.Length; i++)
				{
					array3[i].enabled = true;
				}
				MeshRenderer[] array4 = meshRenderer;
				for (int i = 0; i < array4.Length; i++)
				{
					array4[i].enabled = true;
				}
			}
			for (int j = 0; j < particleSystems.Length; j++)
			{
				ParticleSystem.MainModule main = particleSystems[j].main;
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				Color color = startColor.color;
				float num2 = ((defaultOpacitiesParticles != null && j < defaultOpacitiesParticles.Length) ? defaultOpacitiesParticles[j] : color.a);
				color.a = num2 * num;
				startColor.color = color;
				main.startColor = startColor;
			}
			for (int k = 0; k < trails.Length; k++)
			{
				Color startColor2 = trails[k].startColor;
				Color endColor = trails[k].endColor;
				float num3 = ((defaultOpacitiesTrailsStart != null && k < defaultOpacitiesTrailsStart.Length) ? defaultOpacitiesTrailsStart[k] : startColor2.a);
				startColor2.a = num3 * num;
				float num4 = ((defaultOpacitiesTrailsEnd != null && k < defaultOpacitiesTrailsEnd.Length) ? defaultOpacitiesTrailsEnd[k] : endColor.a);
				endColor.a = num4 * num;
				trails[k].startColor = startColor2;
				trails[k].endColor = endColor;
			}
			for (int l = 0; l < lines.Length; l++)
			{
				Color startColor3 = lines[l].startColor;
				Color endColor2 = lines[l].endColor;
				float num5 = ((defaultOpacitiesLinesStart != null && l < defaultOpacitiesLinesStart.Length) ? defaultOpacitiesLinesStart[l] : startColor3.a);
				startColor3.a = num5 * num;
				float num6 = ((defaultOpacitiesLinesEnd != null && l < defaultOpacitiesLinesEnd.Length) ? defaultOpacitiesLinesEnd[l] : endColor2.a);
				endColor2.a = num6 * num;
				lines[l].startColor = startColor3;
				lines[l].endColor = endColor2;
			}
			MeshRenderer[] array5 = meshRenderer;
			foreach (MeshRenderer obj in array5)
			{
				Color color2 = obj.sharedMaterial.color;
				color2.a = num;
				obj.sharedMaterial.color = color2;
			}
		}

		private float GetAutoOpacity()
		{
			if (!useProjectileAutoOpacity || (!useScaleWithoutProjectileData && projectileBase?.weaponBase == null))
			{
				return 1f;
			}
			if (SaveManager.Instance.config.cfVisualsSettings.particle_auto_opacity == 0)
			{
				return 1f;
			}
			WeaponBase weaponBase = (useScaleWithoutProjectileData ? constantAttack.weaponBase : projectileBase.weaponBase);
			float attackSizeMultiplier = WeaponUtility.GetAttackSizeMultiplier(weaponBase);
			if (attackSizeMultiplier < autoMinSize)
			{
				return 1f;
			}
			float t = (attackSizeMultiplier - autoMinSize) / (autoMaxSize - autoMinSize);
			return Mathf.Lerp(1f, minOpacity, t);
		}

		public void TryValidate()
		{
			particleSystems = GetComponentsInChildren<ParticleSystem>();
			defaultOpacitiesParticles = new float[particleSystems.Length];
			for (int i = 0; i < particleSystems.Length; i++)
			{
				defaultOpacitiesParticles[i] = particleSystems[i].main.startColor.color.a;
			}
			trails = GetComponentsInChildren<TrailRenderer>();
			defaultOpacitiesTrailsStart = new float[trails.Length];
			defaultOpacitiesTrailsEnd = new float[trails.Length];
			for (int j = 0; j < trails.Length; j++)
			{
				defaultOpacitiesTrailsStart[j] = trails[j].startColor.a;
				defaultOpacitiesTrailsEnd[j] = trails[j].endColor.a;
			}
			lines = GetComponentsInChildren<LineRenderer>();
			defaultOpacitiesLinesStart = new float[lines.Length];
			defaultOpacitiesLinesEnd = new float[lines.Length];
			for (int k = 0; k < lines.Length; k++)
			{
				defaultOpacitiesLinesStart[k] = lines[k].startColor.a;
				defaultOpacitiesLinesEnd[k] = lines[k].endColor.a;
			}
			effectPlayer = GetComponentInChildren<EffectPlayer>();
			if (useProjectileAutoOpacity)
			{
				projectileBase = GetComponent<ProjectileBase>();
			}
		}

		private void OnSettingUpdated(string name, object oldValue, object newValue)
		{
			if (name == particleOpacitySettingName)
			{
				queueRefreshForce = true;
			}
		}

		private void Update()
		{
			if (MyTime.paused)
			{
				return;
			}
			if (queueRefreshForce)
			{
				queueRefreshForce = false;
				Refresh(force: true);
				ParticleSystem[] array = particleSystems;
				foreach (ParticleSystem obj in array)
				{
					obj.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
					obj.Play();
				}
			}
			if (queueRefresh)
			{
				queueRefresh = false;
				Refresh(force: false);
			}
		}

		public ParticleOpacity()
		{
			cooldown = 1f;
			lastSetOpacity = 0.5f;
			autoMinSize = 4f;
			autoMaxSize = 8f;
			minOpacity = 0.1f;
			particleOpacitySettingName = "particle_opacity";
		}
	}
}
