using System;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

[ExecuteInEditMode]
public class TextSizer : MonoBehaviour
{
	[Flags]
	public enum Mode
	{
		None = 0,
		Horizontal = 1,
		Vertical = 2,
		Both = Horizontal | Vertical
	}

	public TMP_Text Text;

	public bool ResizeTextObject;

	public Vector2 Padding;

	public Vector2 MaxSize;

	public Vector2 MinSize;

	public Mode ControlAxes;

	private string _lastText;

	private Mode _lastControlAxes;

	private Vector2 _lastSize;

	private bool _forceRefresh;

	private bool _isTextNull;

	private RectTransform _textRectTransform;

	private RectTransform _selfRectTransform;

	protected virtual float MinX
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B3478) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	protected virtual float MinY
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B34A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	protected virtual float MaxX
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B34E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	protected virtual float MaxY
	{
		get
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B3518) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	private void Start()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	protected virtual void Update()
	{
		Recalculate();
	}

	public void Recalculate()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21B2CDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public virtual void Refresh()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B35AF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public TextSizer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B3670) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
