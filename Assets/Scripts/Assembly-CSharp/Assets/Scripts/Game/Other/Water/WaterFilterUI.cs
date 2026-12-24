using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Game.Other.Water
{
	public class WaterFilterUI : MonoBehaviour
	{
		public CanvasGroup group;

		public RawImage i_color;

		private bool usingFilter;

		private float fadeSeconds;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C112E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C130E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnFilterEnter(global::Water filter)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C1484) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnFilterExit(global::Water filter)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C14F0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C150B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public WaterFilterUI()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C15D0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
