using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetOfInterestPrefab : MonoBehaviour
{
	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_hp;

	public TextMeshProUGUI t_armor;

	public RawImage hpBar;

	public RawImage bloodmark;

	public RawImage poison;

	public CanvasGroup canvasGroup;

	public Color defaultColor;

	public Color invulnerableColor;

	private Enemy enemy;

	private float fadeTimer;

	private float fadeTime;

	private float debuffLerpSpeed;

	private float bloodmarkRatio;

	private float poisonRatio;

	private float poisonTargetRatio;

	private float bloodmarkTargetRatio;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237CD3B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x237D0EB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetEnemy(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237D42F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x237DB69) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void UpdateHp()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237D6C1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateDebuffs()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237DC1E) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Actors.Enemies.Enemy, actually {'this' (function parameter, type TargetOfInterestPrefab)}) and cannot be created as IL.");
	}

	private void OnDamage(Enemy enemy, DamageContainer dc)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237E04B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnInvulnerableChanged(Enemy enemy, bool invulnerable)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237E0C0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnHealthChange(Enemy enemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237E17B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnArmorChange(Enemy enemy, int current, int max)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x237D9FF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}
