using Cpp2IlInjected;
using Inventory__Items__Pickups.Xp_and_Levels;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XpBarUI : MonoBehaviour
{
	public TextMeshProUGUI t_levelText;

	public RawImage xpBar;

	private Color defaultColor;

	public Material rainbow;

	private Material defaultMaterial;

	private float desiredRatio;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2375237) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23757F5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2375BD5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Refresh(PlayerXp playerXp)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2375C7A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void SetLevelText(int level)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2375671) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnInventoryInitialized(PlayerInventory pInventory)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2375D37) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnXpIncrease(PlayerXp pXp, int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2375CC9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2375DBA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnLevelUp(int level)
	{
		SetLevelText(level);
	}

	private void OnLevelupShow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2375EEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnLevelupHide()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2375F1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
