using System.Collections.Generic;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Debug
{
	public class DebugConsole : MonoBehaviour
	{
		public TextMeshProUGUI textField;

		public TextMeshProUGUI suggestionText;

		public TextMeshProUGUI inputFieldText;

		public TMP_InputField inputField;

		public ScrollRect scrollRect;

		public Transform suggestionParent;

		public GameObject suggestionPrefab;

		private List<CommandSuggestion> suggestionPrefabs;

		private List<DebugCommandBase> suggestions;

		private int suggestionIndex;

		public List<object> commandList;

		public static DebugConsole Instance;

		private bool isTyping;

		public GameObject consoleTransform;

		private bool oldPauseState;

		private bool movedIndexThisFrame;

		private int nSuggestions;

		private void OnEnable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2219C48) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2219CC3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2219EF6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221A36B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void CheckToggle()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221A39B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void CheckInput()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221A3BE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void StartTyping()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x221B634) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void StopTyping()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x221B6BC) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public bool IsActive()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221A59B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Toggle()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221A472) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void HandleInput()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221A6B1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AppendMessage(string msg)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2219445) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.UI.ScrollRect, actually {'this' (function parameter, type Assets.Scripts.UI.Debug.DebugConsole)}) and cannot be created as IL.");
		}

		public void TryAutoComplete()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x221B89D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void MoveSelectionIndex(int dir)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x221B50C) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void DoAutoComplete()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221B214) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}
