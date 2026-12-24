using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Utility;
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

	private float fadeTime = 0.5f;

	private float debuffLerpSpeed = 5f;

	private float bloodmarkRatio;

	private float poisonRatio;

	private float poisonTargetRatio;

	private float bloodmarkTargetRatio;

	private void Awake()
	{
		Enemy.A_Damage += OnDamage;
		Enemy.A_HealthChange += OnHealthChange;
		Enemy.A_ArmorChanged += OnArmorChange;
		Enemy.A_InvulnerableChanged += OnInvulnerableChanged;
	}

	private void OnDestroy()
	{
		Enemy.A_Damage -= OnDamage;
		Enemy.A_HealthChange -= OnHealthChange;
		Enemy.A_ArmorChanged -= OnArmorChange;
		Enemy.A_InvulnerableChanged -= OnInvulnerableChanged;
	}

	public void SetEnemy(Enemy enemy)
	{
		if (!(this.enemy == enemy))
		{
			this.enemy = enemy;
			hpBar.color = defaultColor;
			base.gameObject.SetActive(enemy != null);
			if (!(enemy == null))
			{
				t_name.text = enemy.enemyData.GetName();
				UpdateHp();
				canvasGroup.alpha = 0f;
				fadeTimer = 0f;
				t_armor.gameObject.SetActive(value: false);
				if (enemy.armorMax > 0)
				{
					OnArmorChange(enemy, enemy.armorCurrent, enemy.armorMax);
				}
				bloodmarkRatio = 0f;
				poisonRatio = 0f;
				poisonTargetRatio = 0f;
				bloodmarkTargetRatio = 0f;
				bloodmark.transform.localScale = Vector3.zero;
				poison.transform.localScale = Vector3.zero;
			}
		}
	}

	private void Update()
	{
		UpdateDebuffs();
		if (fadeTimer < 1f)
		{
			fadeTimer += MyTime.deltaTime / fadeTime;
			canvasGroup.alpha = Mathf.Clamp01(fadeTimer);
		}
	}

	private void UpdateHp()
	{
		if (!(enemy == null))
		{
			float num = Mathf.Round(enemy.hp);
			float num2 = Mathf.Round(enemy.maxHp);
			t_hp.text = DamageNumbers.FormatDamageNumber(num) + " / " + DamageNumbers.FormatDamageNumber(num2);
			hpBar.transform.localScale = new Vector3(Mathf.Clamp01(num / num2), 1f, 1f);
			if (poisonTargetRatio + bloodmarkTargetRatio > 1f)
			{
				poisonTargetRatio = 1f - bloodmarkTargetRatio;
			}
		}
	}

	private void UpdateDebuffs()
	{
		if (enemy.HasDebuff(EDebuff.Bloodmark))
		{
			DebuffBloodmark debuffBloodmark = (DebuffBloodmark)enemy.debuffs[EDebuff.Bloodmark];
			bloodmarkTargetRatio = Mathf.Clamp01(debuffBloodmark.GetDamage() / enemy.maxHp);
		}
		else
		{
			bloodmarkTargetRatio = 0f;
		}
		if (enemy.HasDebuff(EDebuff.Poison))
		{
			DebuffPoison debuffPoison = (DebuffPoison)enemy.debuffs[EDebuff.Poison];
			poisonTargetRatio = Mathf.Clamp01(debuffPoison.GetDamageForHpBar() / enemy.maxHp);
		}
		else
		{
			poisonTargetRatio = 0f;
		}
		bloodmarkRatio = Mathf.Lerp(bloodmarkRatio, bloodmarkTargetRatio, MyTime.deltaTime * debuffLerpSpeed);
		poisonRatio = Mathf.Lerp(poisonRatio, poisonTargetRatio, MyTime.deltaTime * debuffLerpSpeed);
		float x = hpBar.transform.localScale.x;
		bloodmarkRatio = Mathf.Min(bloodmarkRatio, x);
		poisonRatio = Mathf.Min(poisonRatio, x - bloodmarkRatio);
		float width = hpBar.rectTransform.rect.width;
		bloodmark.transform.localScale = new Vector3(bloodmarkRatio, 1f, 1f);
		poison.transform.localScale = new Vector3(poisonRatio, 1f, 1f);
		poison.rectTransform.anchoredPosition = new Vector2(x * width - poisonRatio * width + 2f, 0f);
	}

	private void OnDamage(Enemy enemy, DamageContainer dc)
	{
		if (this.enemy == enemy)
		{
			UpdateHp();
		}
	}

	private void OnInvulnerableChanged(Enemy enemy, bool invulnerable)
	{
		if (!(this.enemy != enemy))
		{
			hpBar.color = (invulnerable ? invulnerableColor : defaultColor);
		}
	}

	private void OnHealthChange(Enemy enemy)
	{
		if (!(enemy != this.enemy))
		{
			UpdateHp();
		}
	}

	private void OnArmorChange(Enemy enemy, int current, int max)
	{
		if (this.enemy != enemy)
		{
			return;
		}
		t_armor.gameObject.SetActive(value: true);
		t_armor.text = string.Empty;
		for (int i = 0; i < max; i++)
		{
			t_armor.text += ((i < current) ? "<sprite name=Shield>" : "<sprite name=ShieldBroken>");
		}
	}
}
