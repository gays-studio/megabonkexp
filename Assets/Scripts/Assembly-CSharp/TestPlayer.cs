using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game;
using Assets.Scripts.Managers;
using UnityEngine;

public class TestPlayer : MonoBehaviour
{
	public ECharacter character;

	public MyPlayer player;

	public MapData testMapData;

	public StageData testStageData;

	private void Awake()
	{
		Testing.isTesting = true;
		CharacterMenu.selectedCharacter = character;
		MapController.TestMap(testMapData, testStageData);
	}

	private void Start()
	{
		player.Spawn(base.transform.position, Vector3.right);
		PlayerCamera.Instance.SetCameraState(PlayerCamera.ECameraState.Player3rd);
		GameManager.Instance.StartPlaying();
		UiManager.Instance.hud.SetActive(value: true);
	}
}
