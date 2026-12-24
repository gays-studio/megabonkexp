using UnityEngine;

namespace Assets.Scripts.UI.Debug
{
	public class CommandImplementation
	{
		private static int helpAttempts;

		public static void GetSeed()
		{
			DebugConsole.Instance.AppendMessage(RsgController.seed + " (Copied to clipboard)");
			GUIUtility.systemCopyBuffer = RsgController.seed.ToString();
		}

		public static void SetSeedCrypt(int seed)
		{
			RsgController.SetCustomSeed(seed);
			DebugConsole.Instance.AppendMessage("Set crypt seed to: " + seed);
			if (seed != 0)
			{
				DebugConsole.Instance.AppendMessage("NOTE: CANNOT unlock ghost skins, crypt challenges, Pot Item or Snek Item if using this. To return to random seeds, use 'set_seed_crypt 0'");
			}
		}

		public static void SetResetTime(float time)
		{
			SaveManager.Instance.config.cfGameSettings.quick_reset_time = Mathf.Clamp(time, 0.2f, 1f);
		}

		public static void Help()
		{
			if (helpAttempts <= 0)
			{
				DebugConsole.Instance.AppendMessage("no");
				helpAttempts++;
				return;
			}
			string text = "\n";
			foreach (object command in DebugConsole.Instance.commandList)
			{
				if (command is DebugCommandBase debugCommandBase)
				{
					text = text + debugCommandBase.commandId + " - " + debugCommandBase.commandDescription + "\n";
				}
			}
			DebugConsole.Instance.AppendMessage(text);
		}
	}
}
