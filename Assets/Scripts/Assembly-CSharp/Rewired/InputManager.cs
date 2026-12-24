using System.ComponentModel;
using Cpp2IlInjected;
using Rewired.Utils.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rewired
{
	[AddComponentMenu("Rewired/Input Manager")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class InputManager : InputManager_Base
	{
		private bool ignoreRecompile;

		protected override void OnInitialized()
		{
			SubscribeEvents();
		}

		protected override void OnDeinitialized()
		{
			UnsubscribeEvents();
		}

		protected override void DetectPlatform()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C6734) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected override void CheckRecompile()
		{
		}

		protected override IExternalTools GetExternalTools()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C67B7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private bool CheckDeviceName(string searchPattern, string deviceName, string deviceModel)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C6833) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		private void SubscribeEvents()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C663D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void UnsubscribeEvents()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C66E5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			OnSceneLoaded();
		}
	}
}
