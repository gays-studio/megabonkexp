using System;

public class CharacterPrefabUI : SelectionButton
{
	public static Action<CharacterData> A_CharacterSelected;

	public static Action<CharacterPrefabUI> A_CharacterClicked;

	public CharacterData characterData;

	public void SetCharacter(CharacterData data)
	{
		characterData = data;
		t_name.text = characterData.GetName();
		i_icon.texture = characterData.GetIcon();
	}

	protected void OnCharacterSelected(CharacterData data)
	{
		if (data != characterData)
		{
			clicked = false;
			selected = false;
			selectionOverlay.SetActive(false);
		}
	}

	protected override void Init()
	{
		A_CharacterSelected = (Action<CharacterData>)Delegate.Combine(A_CharacterSelected, new Action<CharacterData>(OnCharacterSelected));
	}

	protected override void Cleanup()
	{
		A_CharacterSelected = (Action<CharacterData>)Delegate.Remove(A_CharacterSelected, new Action<CharacterData>(OnCharacterSelected));
	}

	protected override void OnClicked()
	{
		A_CharacterClicked?.Invoke(this);
	}

	protected override void OnSelectedCharacter()
	{
		A_CharacterSelected?.Invoke(characterData);
	}
}
