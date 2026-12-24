using System;
using UnityEngine;

namespace Assets.Scripts.Audio.Music
{
	[CreateAssetMenu(menuName = "Me/MusicTrack", order = 1)]
	public class MusicTrack : ScriptableObject, IComparable<MusicTrack>
	{
		public bool isEnabled = true;

		public bool isInJukebox = true;

		public bool isInRandomPool = true;

		public int maxStageCompatibility = 999;

		public MusicCategory category;

		public string trackName;

		public AudioClip intro;

		public AudioClip loop;

		public void LoadToMemory()
		{
			if (intro != null)
			{
				intro.LoadAudioData();
			}
			if (loop != null)
			{
				loop.LoadAudioData();
			}
		}

		public void UnloadFromMemory()
		{
			if (intro != null)
			{
				intro.UnloadAudioData();
			}
			if (loop != null)
			{
				loop.UnloadAudioData();
			}
		}

		public bool IsLoadedInMemory()
		{
			bool flag = intro == null || intro.loadState == AudioDataLoadState.Loaded;
			bool flag2 = loop == null || loop.loadState == AudioDataLoadState.Loaded;
			return flag && flag2;
		}

		public int CompareTo(MusicTrack other)
		{
			if (other == null)
			{
				return 1;
			}
			return category.CompareTo(other.category);
		}
	}
}
