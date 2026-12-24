using Cpp2IlInjected;
using UnityEngine;

public class CharacterDisplay : MonoBehaviour
{
	public PlayerRenderer playerRenderer;

	public LayerMask layerMask;

	private CharacterData currentCharacter;

	public Material lockedMaterial;

	private bool usingNonOwnedSkin;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239C68B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnCharacterSelected(CharacterData characterData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239CBC9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnCharacterSelected(MyButtonCharacter btn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239CD74) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSkinSelected(SkinContainer skinContainer)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239CDC5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnMapSelectionEnabled()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239CEBD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnHatChanged()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x239D0CD) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnHatHover(HatData hatData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239D168) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239D26B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
