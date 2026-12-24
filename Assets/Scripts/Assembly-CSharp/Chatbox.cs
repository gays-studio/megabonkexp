using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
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
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2367776) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x236785E) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2367895) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckFade()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2367AB9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CheckInput()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23679EE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void StartTyping()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2367B54) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void StopTyping()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2367D1C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void SendMessage()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2367C13) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void AppendMessage(ulong fromUser, string msg)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2367F65) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public bool TrySendMessage()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2367DE6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void AppendMessage(EChatUserType fromUser, string msg)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2368183) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Cooldown()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2368190) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public static bool IsTyping()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23681DB) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	public Chatbox()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23681F0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
