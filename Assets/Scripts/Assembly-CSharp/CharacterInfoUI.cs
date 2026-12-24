using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterInfoUI : MonoBehaviour
{
	public CharacterMenu characterMenu;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_weaponName;

	public TextMeshProUGUI t_weaponDesc;

	public TextMeshProUGUI t_passiveName;

	public TextMeshProUGUI t_passiveDesc;

	public RawImage i_weapon;

	public RawImage i_passive;

	public SkinSelection skinSelection;

	public RequirementsContainer reqContainer;

	[Header("Ranks and runs")]
	public TextMeshProUGUI t_rank;

	public TextMeshProUGUI t_runs;

	public RawImage i_rankFrame;

	public RawImage i_rankIcon;

	public RawImage progressBar;

	public RawImage i_character;

	public RawImage i_runs;

	public GameObject star;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2392831) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2392951) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnCharacterSelected(MyButtonCharacter btn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2392B20) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
