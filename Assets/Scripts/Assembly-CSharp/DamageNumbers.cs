using System;
using System.Collections;
using System.Text;
using Assets.Scripts.Objects.Pooling;
using TMPro;
using UnityEngine;

public class DamageNumbers : MonoBehaviour
{
	public TextMeshProUGUI damageText;

	private Vector3 randomDir;

	private Vector3 defaultScale;

	private float fadeTime = 0.4f;

	private float startFadeoutTime = 0.5f;

	private bool started;

	private IEnumerator shakeRoutine;

	private static StringBuilder sb = new StringBuilder();

	private float moveMultiplier = 1f;

	private float speed = 8f;

	private Vector3 moveDir;

	private static string[] suffixes = new string[13]
	{
		"", "K", "M", "B", "T", "Q", "Qi", "Sx", "Sp", "Oc",
		"No", "Dc", "Ud"
	};

	private float desiredScale = 4f;

	private void StartFadeOut()
	{
	}

	public void SetDamage(float dmg, Color color, Vector3 position, int textSize = 24)
	{
		string text = FormatDamageNumber(dmg);
		SetDamage(text, color, position, textSize);
	}

	public void SetDamage(string text, Color color, Vector3 position, int textSize = 24)
	{
		damageText.fontSize = textSize;
		base.gameObject.SetActive(value: true);
		speed = 8f;
		desiredScale = 5f;
		if (defaultScale == Vector3.zero)
		{
			defaultScale = base.transform.localScale;
		}
		base.transform.localScale = defaultScale * 0.1f;
		base.transform.position = position;
		base.transform.LookAt(PlayerCamera.Instance.transform.position);
		randomDir = UnityEngine.Random.insideUnitSphere;
		moveDir = Vector3.up + (randomDir + base.transform.forward) * moveMultiplier;
		damageText.color = color;
		damageText.text = text;
		Invoke("StartFadeOut", startFadeoutTime);
		Invoke("DestroySelf", startFadeoutTime + fadeTime);
		started = true;
	}

	private void Update()
	{
		if (started)
		{
			base.transform.position += moveDir * Time.deltaTime * speed;
			speed = Mathf.Lerp(speed, 0.02f, Time.deltaTime * 6f);
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, defaultScale * desiredScale, Time.deltaTime * 10f);
			desiredScale = Mathf.Lerp(desiredScale, 1f, Time.deltaTime * 4f);
		}
	}

	public static string FormatDamageNumber(float number, string decimalFormat = "0.0")
	{
		sb.Clear();
		if (number < 10000f)
		{
			sb.Append(number.ToString("N0"));
			return sb.ToString();
		}
		int num = 0;
		while (number >= 1000f && num < suffixes.Length - 1)
		{
			number /= 1000f;
			num++;
		}
		if (Math.Abs((double)number - Math.Round(number)) < 0.001f)
		{
			sb.Append(number.ToString("0"));
		}
		else
		{
			sb.Append(number.ToString(decimalFormat));
		}
		sb.Append(suffixes[num]);
		return sb.ToString();
	}

	private void DestroySelf()
	{
		PoolManager.Instance.damageNumbersPool.Release(base.gameObject);
		base.gameObject.SetActive(value: false);
	}
}
