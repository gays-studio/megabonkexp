using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Cpp2IlInjected;
using UnityEngine;

public class EnemyRenderer : MonoBehaviour
{
	public Enemy enemy;

	public Renderer enemyRenderer;

	private MaterialPropertyBlock propertyBlock;

	private Color freezeColorSpecular;

	private Color freezeColorAlbedo;

	private Color stunColorSpecular;

	private Color stunColorAlbedo;

	private Color echoColorSpecular;

	private Color echoColorAlbedo;

	private Color charmColorAlbedo;

	private Color charmColorSpecular;

	private Color lastSetSpecularColor;

	private string specularColorKey;

	private string albedoColorKey;

	private string rimColorKey;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2165549) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21656E9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Reset()
	{
	}

	public void Set(EnemyData enemyData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2165870) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDebuffAdded(EDebuff debuff)
	{
		RefreshColor(debuff);
	}

	private void GetDebuffColor(out Color specular, out Color albedo)
	{
		throw new AnalysisFailedException("An action of type RegToFieldAction at (0x2165B02) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	private void OnDebuffRemoved(EDebuff debuff)
	{
		RefreshColor(debuff);
	}

	public void SetInvulnerable(bool invulnerable)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2165CCD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshColor(EDebuff debuff)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216596C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public EnemyRenderer()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2165E0C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}
