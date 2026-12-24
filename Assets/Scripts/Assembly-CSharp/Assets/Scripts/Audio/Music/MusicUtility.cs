using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;

namespace Assets.Scripts.Audio.Music
{
	public class MusicUtility
	{
		private static List<MusicTrack> tracks;

		private static List<MusicTrack> tracksOther;

		private static Dictionary<EMap, int> mapTrackRotation = new Dictionary<EMap, int>();

		private static MusicTrack themeTrackPlayedLastRound = null;

		public static MusicTrack GetMusicTrackToPlay(RunConfig runConfig)
		{
			if (MapController.IsFinalBossStage() && runConfig.mapData.bossTrack != null)
			{
				return runConfig.mapData.bossTrack;
			}
			if (runConfig.musicTrackIndex != -1)
			{
				return GetTracks()[runConfig.musicTrackIndex];
			}
			int numRuns = SaveManager.Instance.progression.GetCharacterProgression(CharacterMenu.selectedCharacter).numRuns;
			if (DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong != null)
			{
				bool flag = UnityEngine.Random.Range(0f, 1f) < 0.15f;
				if (numRuns <= 0 || flag)
				{
					themeTrackPlayedLastRound = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter).themeSong;
					return themeTrackPlayedLastRound;
				}
			}
			themeTrackPlayedLastRound = null;
			if (UnityEngine.Random.Range(0f, 1f) < 0.15f)
			{
				List<MusicTrack> list = GetTracksOther();
				if (list != null && list.Count > 0)
				{
					return list[UnityEngine.Random.Range(0, list.Count)];
				}
			}
			if (!mapTrackRotation.ContainsKey(runConfig.mapData.eMap))
			{
				mapTrackRotation.Add(runConfig.mapData.eMap, UnityEngine.Random.Range(0, runConfig.mapData.musicTracks.Length));
			}
			int num = mapTrackRotation[runConfig.mapData.eMap];
			int stageIndex = MapController.GetStageIndex();
			for (int i = 0; i <= 100; i++)
			{
				if (stageIndex <= runConfig.mapData.musicTracks[num].maxStageCompatibility)
				{
					break;
				}
				num = (num + 1) % runConfig.mapData.musicTracks.Length;
			}
			mapTrackRotation[runConfig.mapData.eMap] = (num + 1) % runConfig.mapData.musicTracks.Length;
			return runConfig.mapData.musicTracks[num];
		}

		public static List<MusicTrack> GetTracks()
		{
			if (tracks != null)
			{
				return tracks;
			}
			tracks = new List<MusicTrack>();
			foreach (MusicTrack item in DataManager.Instance.unsortedMusic)
			{
				if (item.isEnabled && item.isInJukebox)
				{
					tracks.Add(item);
				}
			}
			tracks.Sort();
			return tracks;
		}

		public static List<MusicTrack> GetTracksOther()
		{
			if (tracksOther != null)
			{
				return tracksOther;
			}
			tracksOther = new List<MusicTrack>();
			foreach (MusicTrack item in DataManager.Instance.unsortedMusic)
			{
				if (item.isEnabled && item.isInJukebox && item.isInRandomPool && item.category == MusicCategory.Other)
				{
					tracksOther.Add(item);
				}
			}
			tracksOther.Sort();
			return tracksOther;
		}
	}
}
