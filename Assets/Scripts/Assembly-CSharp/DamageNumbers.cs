using System.Collections;
using System.Text;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class DamageNumbers : MonoBehaviour
{
	public TextMeshProUGUI damageText;

	private Vector3 randomDir;

	private Vector3 defaultScale;

	private float fadeTime;

	private float startFadeoutTime;

	private bool started;

	private IEnumerator shakeRoutine;

	private static StringBuilder sb;

	private float moveMultiplier;

	private float speed;

	private Vector3 moveDir;

	private static string[] suffixes;

	private float desiredScale;

	private void StartFadeOut()
	{
	}

	public void SetDamage(float dmg, Color color, Vector3 position, int textSize = 24)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B4532) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void SetDamage(string text, Color color, Vector3 position, int textSize = 24)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B4922) is corrupt (Mismatched instance parameter. Expecting an instance of TMPro.TMP_Text, actually {'this' (function parameter, type DamageNumbers)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B4C4B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static string FormatDamageNumber(float number, string decimalFormat = "0.0")
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B4594) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void DestroySelf()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B4E81) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DamageNumbers()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B4F5C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static DamageNumbers()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B5052) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
