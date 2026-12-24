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
			GlobalAccess = this;
		}

		private void Start()
		{
			if (PENameText != null)
			{
				PENameText.text = RetroVFXLibrary.GlobalAccess.GetCurrentPENameString();
			}
		}

		private void Update()
		{
			if (!MouseOverButton && Input.GetMouseButtonUp(0))
			{
				SpawnCurrentParticleEffect();
			}
		}

		public void UpdateToolTip(string toolTipText)
		{
			if (ToolTipText != null)
			{
				ToolTipText.text = toolTipText;
			}
		}

		public void ClearToolTip()
		{
			if (ToolTipText != null)
			{
				ToolTipText.text = "";
			}
		}

		private void SelectPreviousPE()
		{
			RetroVFXLibrary.GlobalAccess.PreviousParticleEffect();
			if (PENameText != null)
			{
				PENameText.text = RetroVFXLibrary.GlobalAccess.GetCurrentPENameString();
			}
		}

		private void SelectNextPE()
		{
			RetroVFXLibrary.GlobalAccess.NextParticleEffect();
			if (PENameText != null)
			{
				PENameText.text = RetroVFXLibrary.GlobalAccess.GetCurrentPENameString();
			}
		}

		private void SpawnCurrentParticleEffect()
		{
			if (Physics.Raycast(UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition), out rayHit))
			{
				RetroVFXLibrary.GlobalAccess.SpawnParticleEffect(rayHit.point);
			}
		}

		public void UIButtonClick(string buttonTypeClicked)
		{
			if (buttonTypeClicked == "Previous")
			{
				SelectPreviousPE();
			}
			else if (buttonTypeClicked == "Next")
			{
				SelectNextPE();
			}
		}
	}
}
