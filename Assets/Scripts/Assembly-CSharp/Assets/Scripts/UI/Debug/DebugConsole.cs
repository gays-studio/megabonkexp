using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
			scrollRect.verticalNormalizedPosition = 0f;
		}

		private void Start()
		{
			if (!(Instance != this))
			{
				scrollRect.verticalNormalizedPosition = 0f;
				consoleTransform.SetActive(value: true);
				consoleTransform.SetActive(value: false);
			}
		}

		private void Awake()
		{
			if (Instance != null)
			{
				Destroy(base.gameObject);
				return;
			}
			Instance = this;
			commandList = new List<object>();
			commandList.Add(new DebugCommand("help", "List all commands", "", null, CommandImplementation.Help));
			commandList.Add(new DebugCommand("seed", "Get the current map seed and copy to clipboard.", "", null, CommandImplementation.GetSeed));
			commandList.Add(new DebugCommand<int>("set_seed_crypt", "Set the seed of crypt generation. CANNOT unlock ghost skins, challenges, Pot or Snek if using this. Use 0 (default) to get random generation.", "set_seed_crypt <seed>", null, CommandImplementation.SetSeedCrypt));
			commandList.Add(new DebugCommand<float>("reset_time", "Set how fast the quick reset should circle should fill (0.2 - 1)", "reset_time <time>", null, CommandImplementation.SetResetTime));
			suggestions = new List<DebugCommandBase>();
			suggestionPrefabs = new List<CommandSuggestion>();
		}

		private void Update()
		{
			CheckToggle();
			CheckInput();
		}

		private void CheckToggle()
		{
			if (Input.GetKeyDown(KeyCode.F10))
			{
				Toggle();
			}
		}

		private void CheckInput()
		{
			if (consoleTransform.activeInHierarchy)
			{
				movedIndexThisFrame = false;
				if (Input.GetKeyDown(KeyCode.Return))
				{
					HandleInput();
				}
				if (Input.GetKey(KeyCode.Tab))
				{
					DoAutoComplete();
				}
				if (Input.GetKeyDown(KeyCode.DownArrow))
				{
					MoveSelectionIndex(1);
				}
				if (Input.GetKeyDown(KeyCode.UpArrow))
				{
					MoveSelectionIndex(-1);
				}
			}
		}

		private void StartTyping()
		{
			isTyping = true;
			inputField.Select();
			inputField.placeholder.gameObject.SetActive(value: false);
		}

		private void StopTyping()
		{
			isTyping = false;
			inputField.text = "";
			inputField.ReleaseSelection();
			EventSystem.current.SetSelectedGameObject(null);
			inputField.placeholder.gameObject.SetActive(value: true);
		}

		public bool IsActive()
		{
			return consoleTransform.activeInHierarchy;
		}

		public void Toggle()
		{
			if (!LoadingScreen.isLoading && (!(UiManager.Instance != null) || UiManager.Instance.pause.IsPaused()))
			{
				consoleTransform.SetActive(!consoleTransform.activeInHierarchy);
				StopTyping();
				StartTyping();
			}
		}

		public void HandleInput()
		{
			string text = inputField.text;
			StopTyping();
			StartTyping();
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string[] array = text.Split(" ", StringSplitOptions.None);
			AppendMessage(text);
			bool flag = false;
			for (int i = 0; i < commandList.Count; i++)
			{
				DebugCommandBase debugCommandBase = commandList[i] as DebugCommandBase;
				if (array[0].ToLower().Equals(debugCommandBase.commandId.ToLower()))
				{
					if (commandList[i] is DebugCommand)
					{
						(commandList[i] as DebugCommand).Invoke();
					}
					else if (commandList[i] is DebugCommand<float>)
					{
						(commandList[i] as DebugCommand<float>).Invoke(float.Parse(array[1]));
					}
					else if (commandList[i] is DebugCommand<string>)
					{
						(commandList[i] as DebugCommand<string>).Invoke(array[1]);
					}
					else if (commandList[i] is DebugCommand<ulong>)
					{
						(commandList[i] as DebugCommand<ulong>).Invoke(ulong.Parse(array[1]));
					}
					else if (commandList[i] is DebugCommand<ushort>)
					{
						(commandList[i] as DebugCommand<ushort>).Invoke(ushort.Parse(array[1]));
					}
					else if (commandList[i] is DebugCommand<short>)
					{
						(commandList[i] as DebugCommand<short>).Invoke(short.Parse(array[1]));
					}
					else if (commandList[i] is DebugCommand<int>)
					{
						(commandList[i] as DebugCommand<int>).Invoke(int.Parse(array[1]));
					}
					flag = true;
				}
			}
			if (!flag)
			{
				AppendMessage("Command not found");
			}
		}

		public void AppendMessage(string msg)
		{
			scrollRect.verticalNormalizedPosition = 0f;
			textField.text = textField.text + "\n" + msg;
			if (textField.text.Length > 5000)
			{
				textField.text = textField.text.Substring(0, 2500);
			}
			suggestionText.text = "";
			inputField.text = "";
			inputField.caretPosition = 0;
		}

		public void TryAutoComplete()
		{
			if (movedIndexThisFrame)
			{
				return;
			}
			string text = inputField.text.ToLower();
			suggestions = new List<DebugCommandBase>();
			if (!string.IsNullOrWhiteSpace(text))
			{
				foreach (DebugCommandBase command in commandList)
				{
					if (text.Length <= command.commandId.Length && !(command.commandId.Substring(0, text.Length).ToLower() != text))
					{
						suggestions.Add(command);
					}
				}
			}
			foreach (CommandSuggestion item in suggestionPrefabs)
			{
				item.gameObject.SetActive(value: false);
			}
			nSuggestions = 0;
			for (int i = 0; i < suggestions.Count; i++)
			{
				if (i >= suggestionPrefabs.Count)
				{
					suggestionPrefabs.Add(Instantiate(suggestionPrefab, suggestionParent).GetComponent<CommandSuggestion>());
				}
				nSuggestions++;
				CommandSuggestion commandSuggestion = suggestionPrefabs[i];
				commandSuggestion.SetCommand(suggestions[i]);
				commandSuggestion.gameObject.SetActive(value: true);
			}
			suggestionIndex = -1;
		}

		private void MoveSelectionIndex(int dir)
		{
			movedIndexThisFrame = true;
			int num = suggestionIndex;
			suggestionIndex = Mathf.Clamp(suggestionIndex + dir, -1, nSuggestions - 1);
			if (num != -1)
			{
				suggestionPrefabs[num].Select(t: false);
			}
			if (suggestionIndex != -1)
			{
				suggestionPrefabs[suggestionIndex].Select(t: true);
				if (suggestionIndex != -1)
				{
					string text = suggestions[suggestionIndex].commandId + " ";
					inputField.text = text;
					inputField.caretPosition = text.Length;
				}
			}
		}

		private void DoAutoComplete()
		{
			string text = inputField.text;
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			foreach (DebugCommandBase command in commandList)
			{
				if (text.Length <= command.commandId.Length && !(command.commandId.Substring(0, text.Length) != text))
				{
					inputField.text = command.commandId;
					inputField.caretPosition = inputField.text.Length;
					break;
				}
			}
		}
	}
}
