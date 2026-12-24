using System;
using Assets.Scripts.UI.Debug;
using Assets.Scripts.UI.HUD.Chatbox;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Chatbox : MonoBehaviour
{
	public enum EChatUserType
	{
		Game = 0,
		Server = 1,
		Player = 2,
		OtherPlayerStatus = 3,
		Lobby = 4
	}

	public CanvasGroup overlay;

	public bool isTyping;

	private bool cooldown;

	public TextMeshProUGUI messages;

	public TMP_InputField inputField;

	public ScrollRect ScrollRect;

	private float chatFadeTimer;

	private float chatFadeTime;

	public static Action<ulong, string, string> A_NewMessage;

	private static string storedChat;

	public static Chatbox Instance;

	private const int chatTokenMax = 5;

	private const float chatTokenAddInterval = 1.5f;

	private float chatSentAtTime;

	private float currentTokens;

	private void Awake()
	{
		if ((bool)Instance)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		messages.text = storedChat;
	}

	private void OnDestroy()
	{
		storedChat = messages.text;
	}

	private void Update()
	{
		if (SaveManager.Instance == null)
		{
			if (overlay.alpha >= 0f)
			{
				overlay.alpha = 0f;
			}
		}
		else
		{
			CheckInput();
			CheckFade();
		}
	}

	private void CheckFade()
	{
		if (!isTyping && (!(overlay.alpha <= 0f) || !(chatFadeTimer <= 0f)))
		{
			chatFadeTimer -= Time.deltaTime;
			if (chatFadeTimer >= 1f)
			{
				overlay.alpha = 1f;
			}
			else
			{
				overlay.alpha = chatFadeTimer;
			}
		}
	}

	private void CheckInput()
	{
		if (WindowManager.HasOpenWindow() || DebugConsole.Instance.IsActive())
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Return))
		{
			if (isTyping)
			{
				SendMessage();
			}
			else
			{
				StartTyping();
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			StopTyping();
		}
	}

	private void StartTyping()
	{
		isTyping = true;
		inputField.Select();
		inputField.placeholder.gameObject.SetActive(false);
		chatFadeTimer = chatFadeTime;
		overlay.alpha = 1f;
	}

	private void StopTyping()
	{
		isTyping = false;
		inputField.text = "";
		inputField.ReleaseSelection();
		EventSystem.current.SetSelectedGameObject(null);
		inputField.placeholder.gameObject.SetActive(true);
	}

	private void SendMessage()
	{
		string text = inputField.text;
		StopTyping();
		if (TrySendMessage() && !string.IsNullOrWhiteSpace(text) && !(text == ""))
		{
			text = ChatUtility.SanitizeString(text);
			if (!(text == ""))
			{
				ScrollRect.verticalNormalizedPosition = 0f;
				AppendMessage(SteamManager.steamId, text);
			}
		}
	}

	public void AppendMessage(ulong fromUser, string msg)
	{
		string text = ChatboxUtility.ColorPlayerName(fromUser);
		string text2 = ChatUtility.SanitizeString(msg);
		text2 = ChatUtility.RemoveRichEmbedding(text2);
		messages.text = messages.text + "\n" + text + " : " + text2;
		if (messages.text.Length > 4500)
		{
			messages.text = messages.text.Substring(2500);
		}
		chatFadeTimer = chatFadeTime;
		A_NewMessage?.Invoke(fromUser, msg, text2);
	}

	public bool TrySendMessage()
	{
		int num = Mathf.FloorToInt((Time.time - chatSentAtTime) / 1.5f);
		float num2 = Mathf.Min(currentTokens + (float)num, 5f);
		if (num2 <= 0f)
		{
			AppendMessage(EChatUserType.Server, "Your message was not sent. You're sending too many messages.");
			return false;
		}
		currentTokens = Mathf.Min(num2 - 1f, 5f);
		chatSentAtTime = Time.time;
		return true;
	}

	public void AppendMessage(EChatUserType fromUser, string msg)
	{
		AppendMessage((ulong)fromUser, msg);
	}

	private void Cooldown()
	{
		cooldown = false;
	}

	public static bool IsTyping()
	{
		return Instance.isTyping;
	}

	public Chatbox()
	{
		chatFadeTime = 8f;
		currentTokens = 5f;
	}
}
