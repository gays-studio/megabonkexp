using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Assets.Scripts.UI.HUD
{
	public class ObjectivePrefabUi : MonoBehaviour
	{
		public GameObject checkBox;

		public GameObject checkMark;

		public TextMeshProUGUI t_objective;

		public LayoutGroup content;

		public TextSizer textSizer;

		private EObjective eObjective;

		private LocalizedString localizedObjective;

		public RawImage overlay;

		private float padding;

		private int paddingWidth;

		private float slideTime;

		private float timer;

		private bool completed;

		private Color completedColor;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22162B1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22163D1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnItemAdded(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2216493) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void RefreshText()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2216537) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Set(LocalizedString localizedObjective, bool showCheckmark, EObjective eObjective = EObjective.Generic)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2216731) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22167DF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void PadAndRebuild()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2216D52) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Rebuild()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2216E1A) is corrupt (Mismatched instance parameter. Expecting an instance of TextSizer, actually {'this' (function parameter, type Assets.Scripts.UI.HUD.ObjectivePrefabUi)}) and cannot be created as IL.");
		}

		public void Complete()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217020) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type Assets.Scripts.UI.HUD.ObjectivePrefabUi)}) and cannot be created as IL.");
		}

		public ObjectivePrefabUi()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22170C0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
