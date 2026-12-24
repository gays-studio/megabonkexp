using Assets.Scripts.Objects;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.HUD
{
	public class ColorFilterUI : MonoBehaviour
	{
		public CanvasGroup group;

		public RawImage i_color;

		private bool usingFilter;

		private float fadeSeconds;

		private float interpValue;

		public void ResetFilter()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2215D10) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2215D8E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2215F6E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnFilterEnter(ColorFilter filter)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22160E4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnFilterExit(ColorFilter filter)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2216150) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221616C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public ColorFilterUI()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2216240) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
