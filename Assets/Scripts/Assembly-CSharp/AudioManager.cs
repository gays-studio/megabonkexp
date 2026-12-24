using Cpp2IlInjected;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
	public AudioSource xp;

	public AudioSource gold;

	public AudioSource silver;

	public AudioSource dungeonDoorEnter;

	private float xpPitch;

	private float xpPitchDefault;

	private float xpPitchMax;

	private float baseXpVolume;

	private float baseGoldVolume;

	public RandomSfx uiClick;

	public RandomSfx uiSelect;

	public RandomSfx uiInputSet;

	public RandomSfx uiAbort;

	public RandomSfx customSfx;

	public RandomSfx purchaseSfx;

	public RandomSfx bullseye;

	public RandomSfx newMenuButton;

	public static AudioManager Instance;

	private float xpAndGoldVolume;

	private int xpPerInterval;

	private int goldPerInterval;

	private float interval;

	private float nextIntervalCheck;

	private int maxPerInterval;

	private int minPerInterval;

	private float xpVolumeMultiplier;

	private float goldVolumeMultiplier;

	private float nextMenuSelectTime;

	private float nextMenuEnterTime;

	private float minSelectInterval;

	private bool queueSelect;

	private bool queueEnter;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217C737) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217C877) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x217CA67) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSettingUpdate(string settingName, object oldValue, object newValue)
	{
		UpdateVolumes();
	}

	private void UpdateVolumes()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CBF5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayXp()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CD8B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayGold()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CDBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlaySilver()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CDE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayNewMenuButton()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CE0B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217CF7F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217D1F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayButtonSelect()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D236) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void PlayButtonEnter()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x217D286) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void PlaySfx(AudioClip clip)
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x217D2FD) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	public void Bullseye()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217D37B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayDungeonDoorEnter()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x217D3A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public AudioManager()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x217D3CE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
