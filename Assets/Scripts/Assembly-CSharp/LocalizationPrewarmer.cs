using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class LocalizationPrewarmer : MonoBehaviour
{
	[Header("Font Assets per script group")]
	public TMP_FontAsset mainFont;

	public TMP_FontAsset notoDefault;

	public TMP_FontAsset notoJp;

	public TMP_FontAsset notoKo;

	public TMP_FontAsset notoSc;

	public TMP_FontAsset notoTc;

	public TMP_FontAsset notoTh;

	public List<string> tableNamesToPreload;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23415A1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23416F9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLocaleChanged(Locale locale)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2341635) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void PrewarmFontAsset(TMP_FontAsset fontAsset, Locale locale)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2341A19) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SortFallbacks(TMP_FontAsset fontAsset)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23421CF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private TMP_FontAsset GetFontAsset(Locale locale)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23417AD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public LocalizationPrewarmer()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2342639) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
