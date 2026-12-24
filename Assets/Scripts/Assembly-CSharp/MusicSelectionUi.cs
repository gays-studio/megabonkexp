using System.Collections.Generic;
using Assets.Scripts.Audio.Music;
using TMPro;
using UnityEngine;

public class MusicSelectionUi : MonoBehaviour
{
	private static int index = -1;

	public TextMeshProUGUI t_trackName;

	private List<MusicTrack> tracks;

	public MapSelectionUi mapSelection;

	private void Awake()
	{
		MapSelectionUi.A_MapSelected += OnMapSelected;
	}

	private void OnDestroy()
	{
		MapSelectionUi.A_MapSelected -= OnMapSelected;
	}

	private void Start()
	{
		UpdateTrack(playTrack: false);
	}

	public void Flip(int dir)
	{
		if (index + dir >= -1 && index + dir < NumSongs())
		{
			index += dir;
			UpdateTrack(playTrack: true);
		}
	}

	private void UpdateTrack(bool playTrack)
	{
		if (index < 0)
		{
			t_trackName.text = "Random";
		}
		else
		{
			t_trackName.text = MusicUtility.GetTracks()[index].trackName ?? "";
		}
		if (playTrack && index >= 0)
		{
			MusicController.Instance.PlayMusicTrack(MusicUtility.GetTracks()[index]);
		}
		else
		{
			MusicController.Instance.PlayMenuTrack();
		}
		mapSelection.runConfig.musicTrackIndex = index;
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton btn, MapData mapData)
	{
		UpdateTrack(playTrack: false);
	}

	private int NumSongs()
	{
		return MusicUtility.GetTracks().Count;
	}
}
