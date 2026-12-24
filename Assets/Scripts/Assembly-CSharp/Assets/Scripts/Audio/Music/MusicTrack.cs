using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Audio.Music
{
	[CreateAssetMenu(menuName = "Me/MusicTrack", order = 1)]
	public class MusicTrack : ScriptableObject, IComparable<MusicTrack>
	{
		public bool isEnabled;

		public bool isInJukebox;

		public bool isInRandomPool;

		public int maxStageCompatibility;

		public MusicCategory category;

		public string trackName;

		public AudioClip intro;

		public AudioClip loop;

		public void LoadToMemory()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E8597) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void UnloadFromMemory()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E8647) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public bool IsLoadedInMemory()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E86F9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public int CompareTo(MusicTrack other)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E87D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public MusicTrack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E8840) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
