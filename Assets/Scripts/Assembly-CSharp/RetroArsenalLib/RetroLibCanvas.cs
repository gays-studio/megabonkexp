using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenalLib
{
	public class RetroLibCanvas : MonoBehaviour
	{
		public static RetroLibCanvas GlobalAccess;

		public bool MouseOverButton;

		public Text PENameText;

		public Text ToolTipText;

		private RaycastHit rayHit;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22F34DA) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F3552) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22F3605) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void UpdateToolTip(string toolTipText)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F375A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void ClearToolTip()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F37F2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void SelectPreviousPE()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F3887) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SelectNextPE()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F39B7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SpawnCurrentParticleEffect()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F3654) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void UIButtonClick(string buttonTypeClicked)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F3DA1) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}
	}
}
