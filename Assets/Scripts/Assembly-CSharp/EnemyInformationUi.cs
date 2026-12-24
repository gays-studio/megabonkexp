using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyInformationUi : MonoBehaviour
{
	public GameObject parent;

	public TextMeshProUGUI t_enemies;

	public RawImage i_enemies;

	public ScalingEntry scalingEntryHp;

	public ScalingEntry scalingEntryDmg;

	public ScalingEntry scalingEntrySpeed;

	private float updateInterval;

	private float nextUpdateTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2362453) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2362583) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		Refresh();
	}

	private void OnSettingUpdate(string name, object oldVal, object newVal)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2362845) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2362672) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236295D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public EnemyInformationUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2362FC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
