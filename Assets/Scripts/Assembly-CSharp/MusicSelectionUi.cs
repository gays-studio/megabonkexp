using System.Collections.Generic;
using Assets.Scripts.Audio.Music;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class MusicSelectionUi : MonoBehaviour
{
	private static int index;

	public TextMeshProUGUI t_trackName;

	private List<MusicTrack> tracks;

	public MapSelectionUi mapSelection;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AE1B1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23AE2D1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AE392) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void Flip(int dir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AE6E6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateTrack(bool playTrack)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AE3CD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton btn, MapData mapData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AE832) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private int NumSongs()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AE7CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
