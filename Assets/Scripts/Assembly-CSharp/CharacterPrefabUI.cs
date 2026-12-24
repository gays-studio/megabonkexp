using System;
using Cpp2IlInjected;

public class CharacterPrefabUI : SelectionButton
{
	public static Action<CharacterData> A_CharacterSelected;

	public static Action<CharacterPrefabUI> A_CharacterClicked;

	public CharacterData characterData;

	public void SetCharacter(CharacterData data)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2395D37) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	protected void OnCharacterSelected(CharacterData data)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2395E0B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2395EE2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	protected override void Cleanup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2395FF2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	protected override void OnClicked()
	{
	}

	protected override void OnSelectedCharacter()
	{
	}
}
