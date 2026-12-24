using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Hats;
using UnityEngine;

public class PlayerRenderer : MonoBehaviour
{
	public PlayerMovement playerMovement;

	public Animator animator;

	public Material damageFlash;

	private Material defaultMaterial;

	public SkinnedMeshRenderer renderer;

	private Transform hatTransform;

	private MeshRenderer hatRenderer;

	private MeshFilter hatFilter;

	public Transform hips;

	public Transform torso;

	private Quaternion desiredLookRotation;

	private float rotationSpeed = 15f;

	private float stoppedMovingAtTime;

	private float movingToIdleTimeout = 0.1f;

	private bool moving;

	private float resetMaterialTime;

	private GameObject rendererObject;

	public Action<CharacterData> A_CharacterSet;

	private CharacterData characterData;

	private SkinData skinData;

	public List<Renderer> subRenderers = new List<Renderer>();

	protected Material[] activeMaterials;

	private List<Material> allMaterials;

	private Color defaultGoochDarkColor = MyColorUtility.GetHexToColor("#808080");

	private HatData currentHat;

	private bool isDamageFlash;

	private Material[] beforeDamageFlashMaterials;

	private bool shieldActive;

	private Outline outline;

	private Outline hatOutline;

	public Color shieldColor;

	public Color colorFreeze;

	public Color colorMud;

	public Color poisonColor;

	public Color colorNothing = new Color(0f, 0f, 0f, 0f);

	private Vector3 smoothedNormal;

	private Vector3 lastValidMoveDirection;

	private float smoothingMultiplier = 1f;

	private void Awake()
	{
		hatTransform = new GameObject("PlayerHat").transform;
		hatTransform.gameObject.layer = LayerMask.NameToLayer("Player");
		hatTransform.SetParent(base.transform);
		hatRenderer = Unity.VisualScripting.ComponentHolderProtocol.AddComponent<MeshRenderer>(hatTransform);
		hatFilter = Unity.VisualScripting.ComponentHolderProtocol.AddComponent<MeshFilter>(hatTransform);
		hatTransform.gameObject.SetActive(false);
		MyTime.A_Pause += OnPause;
		PlayerHealth.A_TakeDamage += OnDamage;
		PlayerHealth.A_Heal += OnHeal;
		PlayerHealth.A_Died += OnDeath;
		PlayerStatusEffects.A_StatusEffectAdded += OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved += OnStatusEffectRemoved;
		PlayerMovement.A_StartedWallClimb += ForceWalkAnimation;
		MyPlayer.A_PlayerInventoryInitialized += OnInventoryInit;
	}

	private void OnDestroy()
	{
		MyTime.A_Pause -= OnPause;
		PlayerHealth.A_TakeDamage -= OnDamage;
		PlayerHealth.A_Heal -= OnHeal;
		PlayerHealth.A_Died -= OnDeath;
		PlayerStatusEffects.A_StatusEffectAdded -= OnStatusEffectAdded;
		PlayerStatusEffects.A_StatusEffectRemoved -= OnStatusEffectRemoved;
		PlayerMovement.A_StartedWallClimb -= ForceWalkAnimation;
		MyPlayer.A_PlayerInventoryInitialized -= OnInventoryInit;
	}

	private void OnInventoryInit(PlayerInventory inventory)
	{
		ChangeShield(inventory.playerHealth.shield > 0f);
	}

	public void SetCharacter(CharacterData characterData, PlayerInventory inventory, Vector3 spawnDir)
	{
		hatTransform.SetParent(null);
		this.characterData = characterData;
		if (rendererObject != null)
		{
			UnityEngine.Object.Destroy(rendererObject);
			animator = null;
		}
		if (characterData == null)
		{
			return;
		}
		skinData = DataManager.Instance.GetSkin(characterData.eCharacter, SaveManager.Instance.config.preferences.characterSkins[characterData.eCharacter]);
		if (spawnDir != Vector3.zero)
		{
			base.transform.rotation = Quaternion.LookRotation(spawnDir);
			desiredLookRotation = Quaternion.LookRotation(spawnDir);
		}
		else
		{
			desiredLookRotation = Quaternion.identity;
		}
		lastValidMoveDirection = spawnDir;
		if (!(characterData.prefab == null))
		{
			rendererObject = UnityEngine.Object.Instantiate(characterData.prefab, base.transform);
			rendererObject.transform.localPosition = Vector3.zero;
			rendererObject.transform.localRotation = Quaternion.identity;
			animator = rendererObject.GetComponent<Animator>();
			renderer = rendererObject.GetComponentInChildren<SkinnedMeshRenderer>();
			SetSkin(skinData);
			if (rendererObject.layer != LayerMask.NameToLayer("Player"))
			{
				MyLogger.LogError("Character model MUST BE ON PLAYER LAYER!");
			}
			Transform[] componentsInChildren = rendererObject.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.gameObject.name.ToLower() == "torso")
				{
					torso = transform;
				}
				if (transform.gameObject.name.ToLower() == "hips")
				{
					hips = transform;
				}
				if (transform.gameObject.name.ToLower() == "root")
				{
					hips = transform;
				}
			}
			HatData hat = DataManager.Instance.GetHat(SaveManager.Instance.config.preferences.GetCharacterHat(characterData.eCharacter));
			SetHat(hat);
			A_CharacterSet?.Invoke(characterData);
		}
	}

	private void CreateMaterials(int amount)
	{
		if (allMaterials == null)
		{
			allMaterials = new List<Material>();
		}
		activeMaterials = new Material[amount];
		while (allMaterials.Count < amount)
		{
			allMaterials.Add(new Material(AlwaysManager.Instance.playerMaterialPreset));
		}
		for (int i = 0; i < amount; i++)
		{
			activeMaterials[i] = allMaterials[i];
		}
		Material[] array = new Material[activeMaterials.Length];
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = activeMaterials[j];
		}
		renderer.materials = array;
		for (int k = 0; k < activeMaterials.Length; k++)
		{
			MK.Toon.Properties.iridescenceColor.SetValue(activeMaterials[k], colorNothing);
			MK.Toon.Properties.albedoColor.SetValue(activeMaterials[k], Color.white);
			MK.Toon.Properties.emissionColor.SetValue(activeMaterials[k], Color.black);
			MK.Toon.Properties.goochDarkColor.SetValue(activeMaterials[k], defaultGoochDarkColor);
			activeMaterials[k].SetFloat("_IndirectFade", 1f);
		}
	}

	public void SetSkin(SkinData skinData)
	{
		CreateMaterials(skinData.materials.Length);
		int graphicsShaderLevel = SystemInfo.graphicsShaderLevel;
		for (int i = 0; i < activeMaterials.Length; i++)
		{
			if (graphicsShaderLevel < 45)
			{
				if (skinData.materials[i].mainTexture != null)
				{
					activeMaterials[i].SetTexture("_MainTex", skinData.materials[i].mainTexture);
				}
				if (activeMaterials[i].HasProperty("_Color"))
				{
					activeMaterials[i].SetColor("_Color", skinData.materials[i].color);
				}
				continue;
			}
			MK.Toon.Properties.albedoMap.SetValue(activeMaterials[i], skinData.materials[i].mainTexture);
			MK.Toon.Properties.albedoColor.SetValue(activeMaterials[i], skinData.materials[i].color);
			MK.Toon.Properties.emissionColor.SetValue(activeMaterials[i], skinData.materials[i].GetColor("_EmissionColor"));
			MK.Toon.Properties.emissionMap.SetValue(activeMaterials[i], skinData.materials[i].GetTexture("_EmissionMap"));
			MK.Toon.Properties.goochDarkColor.SetValue(activeMaterials[i], skinData.materials[i].GetColor("_GoochDarkColor"));
			activeMaterials[i].SetFloat("_IndirectFade", skinData.materials[i].GetFloat("_IndirectFade"));
			int @int = skinData.materials[i].GetInt("_RenderFace");
			if (@int == 0)
			{
				MK.Toon.Properties.renderFace.SetValue(activeMaterials[i], MK.Toon.RenderFace.DoubleSided);
				MK.Toon.Properties.alphaClipping.SetValue(activeMaterials[i], true);
				MK.Toon.Properties.alphaCutoff.SetValue(activeMaterials[i], 0.8f);
				MK.Toon.Properties.outline.SetValue(activeMaterials[i], MK.Toon.Outline.HullClip);
				MK.Toon.Properties.vertexAnimation.SetValue(activeMaterials[i], MK.Toon.VertexAnimation.Sine);
				MK.Toon.Properties.vertexAnimationIntensity.SetValue(activeMaterials[i], 0.05f);
				MK.Toon.Properties.vertexAnimationStutter.SetValue(activeMaterials[i], true);
				MK.Toon.Properties.vertexAnimationFrequency.SetValue(activeMaterials[i], Vector3.one * 6f);
			}
			else if (@int == 1)
			{
				MK.Toon.Properties.renderFace.SetValue(activeMaterials[i], MK.Toon.RenderFace.Front);
				MK.Toon.Properties.alphaClipping.SetValue(activeMaterials[i], false);
				MK.Toon.Properties.outline.SetValue(activeMaterials[i], MK.Toon.Outline.HullObject);
				MK.Toon.Properties.vertexAnimation.SetValue(activeMaterials[i], MK.Toon.VertexAnimation.Off);
			}
		}
	}

	public HatData GetCurrentHat()
	{
		return currentHat;
	}

	public void SetHat(HatData hatData)
	{
		currentHat = hatData;
		if (characterData.meshDefault != null)
		{
			renderer.sharedMesh = characterData.meshDefault;
		}
		Transform[] componentsInChildren = rendererObject.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.gameObject.name.ToLower() == "head" || transform.gameObject.name.ToLower() == "neck")
			{
				hatTransform.SetParent(transform);
				hatTransform.localPosition = Vector3.zero;
				hatTransform.localRotation = Quaternion.identity;
				break;
			}
		}
		if (hatData == null)
		{
			hatTransform.gameObject.SetActive(false);
			return;
		}
		ECharacter character = characterData.eCharacter;
		hatTransform.gameObject.SetActive(true);
		hatFilter.sharedMesh = hatData.mesh;
		hatRenderer.sharedMaterial = hatData.material;
		HatOrientation hatOrientation = hatData.orientations.Find((HatOrientation x) => x.character == character);
		if (hatOrientation != null)
		{
			hatTransform.localPosition = hatOrientation.pos;
			hatTransform.localRotation = Quaternion.Euler(hatOrientation.rot);
			hatTransform.localScale = hatOrientation.scale;
			if (hatOrientation.meshForHat == EMeshForHat.Low)
			{
				renderer.sharedMesh = characterData.meshLow;
			}
			else if (hatOrientation.meshForHat == EMeshForHat.Lowest)
			{
				renderer.sharedMesh = characterData.meshLowest;
			}
		}
	}

	private void LateUpdate()
	{
	}

	private bool HasRenderer()
	{
		return rendererObject != null;
	}

	public void ResetMaterial()
	{
		if (isDamageFlash)
		{
			isDamageFlash = false;
			renderer.sharedMaterials = beforeDamageFlashMaterials;
		}
	}

	public void ForceMoving(bool b)
	{
		animator.SetBool("moving", b);
	}

	private void Update()
	{
		if (activeMaterials == null || PlayerCamera.Instance?.GetCameraState() == PlayerCamera.ECameraState.Portal || playerMovement == null || animator == null || animator.speed <= 0f || MyTime.paused || !HasRenderer())
		{
			return;
		}
		if (isDamageFlash && MyTime.time >= resetMaterialTime)
		{
			ResetMaterial();
		}
		base.transform.position = playerMovement.feet.position;
		Vector3 wishDir = playerMovement.GetWishDir();
		if (ChallengesTracker.HasChallengeModifier("no_movement"))
		{
			wishDir = MyPlayer.Instance.playerInput.GetWishDir();
		}
		if (playerMovement.IsHoldingMovement() || playerMovement.IsWallClimbing())
		{
			animator.SetBool("moving", true);
			moving = true;
		}
		else if (moving)
		{
			stoppedMovingAtTime = MyTime.time;
			moving = false;
		}
		else if (MyTime.time >= stoppedMovingAtTime + movingToIdleTimeout)
		{
			animator.SetBool("moving", false);
		}
		if (wishDir != Vector3.zero)
		{
			lastValidMoveDirection = wishDir;
		}
		Vector3 b = Vector3.up;
		smoothingMultiplier = 1f;
		if (PlayerMovement.Instance.IsGrinding())
		{
			b = playerMovement.GetGrindNormal();
			lastValidMoveDirection = playerMovement.GetGrindDirection();
		}
		else if (playerMovement.IsWallClimbing())
		{
			b = (playerMovement.wallNormal + Vector3.up).normalized;
		}
		else if (Physics.Raycast(base.transform.position + Vector3.up, Vector3.down, out var hitInfo, 51f, GameManager.Instance.whatIsGround) && !hitInfo.collider.gameObject.CompareTag("CameraIgnore"))
		{
			b = hitInfo.normal;
			float t = Mathf.Clamp01((hitInfo.distance - 1f) / 3f);
			smoothingMultiplier = Mathf.Lerp(1f, 0.05f, t);
		}
		smoothedNormal = Vector3.Lerp(smoothedNormal, b, Time.deltaTime * 14f * smoothingMultiplier);
		Vector3 vector = Vector3.ProjectOnPlane(lastValidMoveDirection, smoothedNormal);
		if (vector != Vector3.zero)
		{
			desiredLookRotation = Quaternion.LookRotation(vector, smoothedNormal);
			base.transform.rotation = desiredLookRotation;
		}
		animator.SetBool("grounded", playerMovement.IsTouchingGround() || playerMovement.IsWallClimbing());
		animator.SetBool("jumping", playerMovement.RecentlyJumped());
		animator.SetBool("grinding", playerMovement.IsGrinding() || playerMovement.IsSlidingAnimation());
	}

	public void ForceRotation(Vector3 dir)
	{
		smoothedNormal = Vector3.up;
		lastValidMoveDirection = dir;
		Vector3 vector = Vector3.ProjectOnPlane(dir, smoothedNormal);
		if (vector != Vector3.zero)
		{
			desiredLookRotation = Quaternion.LookRotation(vector, smoothedNormal);
			base.transform.rotation = desiredLookRotation;
		}
	}

	private void ForceWalkAnimation()
	{
		animator.Play("Walking");
	}

	private void OnPause(bool paused)
	{
		if (!(animator == null))
		{
			animator.speed = (paused ? 0f : 1f);
		}
	}

	private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
	{
		if (!isDamageFlash)
		{
			ChangeShield(ph.shield > 0f);
			beforeDamageFlashMaterials = renderer.sharedMaterials;
			renderer.sharedMaterial = damageFlash;
			resetMaterialTime = MyTime.time + 0.15f;
			isDamageFlash = true;
		}
	}

	private void OnHeal(PlayerHealth ph, float amount, bool isShield)
	{
		ChangeShield(ph.shield > 0f);
	}

	private void ChangeShield(bool on)
	{
		if (shieldActive != on)
		{
			shieldActive = on;
			RefreshPlayerOutlines();
		}
	}

	private void RefreshPlayerOutlines()
	{
		if (shieldActive)
		{
			if (outline == null)
			{
				outline = renderer.gameObject.AddComponent<Outline>();
				outline.OutlineColor = shieldColor;
				outline.OutlineWidth = 6f;
				outline.OutlineMode = Outline.Mode.OutlineVisible;
			}
			outline.enabled = true;
			if (hatTransform.gameObject.activeInHierarchy)
			{
				if (hatOutline == null)
				{
					hatOutline = hatRenderer.gameObject.AddComponent<Outline>();
					hatOutline.OutlineColor = shieldColor;
					hatOutline.OutlineWidth = 6f;
					hatOutline.OutlineMode = Outline.Mode.OutlineVisible;
				}
				hatOutline.enabled = true;
			}
		}
		else
		{
			if (outline != null)
			{
				outline.enabled = false;
			}
			if (hatOutline != null)
			{
				hatOutline.enabled = false;
			}
		}
	}

	public void SetMaterial(Material mat)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.GetComponent<ParticleSystem>() != null))
			{
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					sharedMaterials[j] = mat;
				}
				renderer.sharedMaterials = sharedMaterials;
			}
		}
	}

	public void SetIdle()
	{
		if (!(animator == null))
		{
			animator.SetBool("grounded", true);
			animator.SetBool("moving", false);
			if (characterData.eCharacter == ECharacter.Calcium)
			{
				animator.SetBool("idle", true);
			}
		}
	}

	private void OnDeath()
	{
		animator.speed = 0f;
	}

	private void OnStatusEffectAdded(EStatusEffect effect, bool newEffect)
	{
		RefreshStatusEffectColor();
	}

	private void OnStatusEffectRemoved(EStatusEffect effect)
	{
		RefreshStatusEffectColor();
	}

	private void RefreshStatusEffectColor()
	{
		if (MyPlayer.Instance == null)
		{
			Material[] array = activeMaterials;
			foreach (Material material in array)
			{
				MK.Toon.Properties.iridescenceColor.SetValue(material, colorNothing);
			}
			return;
		}
		if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Freeze))
		{
			Material[] array = activeMaterials;
			foreach (Material material2 in array)
			{
				MK.Toon.Properties.iridescence.SetValue(material2, MK.Toon.Iridescence.On);
				material2.EnableKeyword("_IRIDESCENCE_ON");
				MK.Toon.Properties.iridescenceColor.SetValue(material2, colorFreeze);
				MK.Toon.Properties.iridescenceSize.SetValue(material2, 0.18f);
			}
			return;
		}
		if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Slow))
		{
			Material[] array = activeMaterials;
			foreach (Material material3 in array)
			{
				MK.Toon.Properties.iridescence.SetValue(material3, MK.Toon.Iridescence.On);
				material3.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
				MK.Toon.Properties.iridescenceColor.SetValue(material3, colorMud);
				MK.Toon.Properties.iridescenceSize.SetValue(material3, 0.18f);
			}
			return;
		}
		if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Bleed))
		{
			Material[] array = activeMaterials;
			foreach (Material material4 in array)
			{
				MK.Toon.Properties.iridescence.SetValue(material4, MK.Toon.Iridescence.On);
				material4.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
				MK.Toon.Properties.iridescenceColor.SetValue(material4, Color.red);
				MK.Toon.Properties.iridescenceSize.SetValue(material4, 0.18f);
			}
			return;
		}
		if (MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.Poison) || MyPlayer.Instance.inventory.statusEffects.HasStatusEffect(EStatusEffect.BossPoison))
		{
			Material[] array = activeMaterials;
			foreach (Material material5 in array)
			{
				MK.Toon.Properties.iridescence.SetValue(material5, MK.Toon.Iridescence.On);
				material5.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
				MK.Toon.Properties.iridescenceColor.SetValue(material5, poisonColor);
				MK.Toon.Properties.iridescenceSize.SetValue(material5, 0.5f);
			}
			return;
		}
		Material[] array2 = activeMaterials;
		foreach (Material material6 in array2)
		{
			MK.Toon.Properties.iridescenceColor.SetValue(material6, colorNothing);
			material6.EnableKeyword("_MK_IRIDESCENCE_DEFAULT");
		}
	}

	public void SetOutlineColor(Color color)
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			MK.Toon.Properties.outlineColor.SetValue(material, color);
		}
	}

	public void SetRim(Color color, float size)
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			MK.Toon.Properties.rim.SetValue(material, MK.Toon.Rim.Default);
			MK.Toon.Properties.rimColor.SetValue(material, color);
			MK.Toon.Properties.rimSize.SetValue(material, size);
		}
	}

	public void SetRimOff()
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			MK.Toon.Properties.rim.SetValue(material, MK.Toon.Rim.Off);
		}
	}
}
