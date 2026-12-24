using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;

namespace Assets.Scripts.Audio.Music
{
	public class MusicUtility
	{
		private static List<MusicTrack> tracks;

		private static List<MusicTrack> tracksOther;

		private static Dictionary<EMap, int> mapTrackRotation;

		private static MusicTrack themeTrackPlayedLastRound;

		public static MusicTrack GetMusicTrackToPlay(RunConfig runConfig)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E888D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static List<MusicTrack> GetTracks()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E93E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static List<MusicTrack> GetTracksOther()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9066) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static MusicUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E96F2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
