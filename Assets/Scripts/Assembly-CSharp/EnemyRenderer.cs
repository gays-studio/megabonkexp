using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Utility;
using UnityEngine;

public class EnemyRenderer : MonoBehaviour
{
	public Enemy enemy;

	public Renderer enemyRenderer;

	private MaterialPropertyBlock propertyBlock;

	private Color freezeColorSpecular = MyColorUtility.GetHexToColor("#009A9A");

	private Color freezeColorAlbedo = MyColorUtility.GetHexToColor("#A8FEFF");

	private Color stunColorSpecular = MyColorUtility.GetHexToColor("#918200");

	private Color stunColorAlbedo = MyColorUtility.GetHexToColor("#FFFF88");

	private Color echoColorSpecular = MyColorUtility.GetHexToColor("#00D182");

	private Color echoColorAlbedo = MyColorUtility.GetHexToColor("#94FFCD");

	private Color charmColorAlbedo = MyColorUtility.GetHexToColor("#FFD5E9");

	private Color charmColorSpecular = MyColorUtility.GetHexToColor("#C11B85");

	private Color lastSetSpecularColor;

	private string specularColorKey = "_SpecularColor";

	private string albedoColorKey = "_AlbedoColor";

	private string rimColorKey = "_RimColor";

	private void Awake()
	{
		enemy.A_DebuffAdded += OnDebuffAdded;
		enemy.A_DebuffRemoved += OnDebuffRemoved;
	}

	private void OnDestroy()
	{
		enemy.A_DebuffAdded -= OnDebuffAdded;
		enemy.A_DebuffRemoved -= OnDebuffRemoved;
	}

	public void Reset()
	{
	}

	public void Set(EnemyData enemyData)
	{
		if (propertyBlock == null)
		{
			propertyBlock = new MaterialPropertyBlock();
		}
		enemyRenderer.sharedMaterial = enemyData.material;
		enemyRenderer.GetPropertyBlock(propertyBlock, 0);
		propertyBlock.Clear();
		enemyRenderer.SetPropertyBlock(propertyBlock, 0);
	}

	private void OnDebuffAdded(EDebuff debuff)
	{
		RefreshColor(debuff);
	}

	private void GetDebuffColor(out Color specular, out Color albedo)
	{
		specular = Color.black;
		albedo = Color.white;
		if (enemy.debuffs.Count <= 0)
		{
			return;
		}
		if (enemy.debuffs.ContainsKey(EDebuff.Echo))
		{
			specular = echoColorSpecular;
			albedo = echoColorAlbedo;
		}
		foreach (KeyValuePair<EDebuff, EnemyDebuff> debuff in enemy.debuffs)
		{
			switch (debuff.Key)
			{
			case EDebuff.Freeze:
				specular = freezeColorSpecular;
				albedo = freezeColorAlbedo;
				break;
			case EDebuff.Stun:
				specular = stunColorSpecular;
				albedo = stunColorAlbedo;
				break;
			}
			break;
		}
	}

	private void OnDebuffRemoved(EDebuff debuff)
	{
		RefreshColor(debuff);
	}

	public void SetInvulnerable(bool invulnerable)
	{
		enemyRenderer.GetPropertyBlock(propertyBlock, 0);
		Color cyan = Color.cyan;
		if (!invulnerable)
		{
			cyan.a = 0f;
		}
		propertyBlock.SetColor(rimColorKey, cyan);
		enemyRenderer.SetPropertyBlock(propertyBlock, 0);
	}

	private void RefreshColor(EDebuff debuff)
	{
		GetDebuffColor(out var specular, out var albedo);
		if (!(lastSetSpecularColor == specular))
		{
			lastSetSpecularColor = specular;
			enemyRenderer.GetPropertyBlock(propertyBlock, 0);
			propertyBlock.SetColor(specularColorKey, specular);
			propertyBlock.SetColor(albedoColorKey, albedo);
			enemyRenderer.SetPropertyBlock(propertyBlock, 0);
		}
	}
}
