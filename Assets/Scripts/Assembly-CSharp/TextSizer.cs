using System;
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

	public bool ResizeTextObject = true;

	public Vector2 Padding;

	public Vector2 MaxSize = new Vector2(1000f, float.PositiveInfinity);

	public Vector2 MinSize;

	public Mode ControlAxes = Mode.Both;

	private string _lastText;

	private Mode _lastControlAxes;

	private Vector2 _lastSize;

	private bool _forceRefresh;

	private bool _isTextNull = true;

	private RectTransform _textRectTransform;

	private RectTransform _selfRectTransform;

	protected virtual float MinX
	{
		get
		{
			if ((ControlAxes & Mode.Horizontal) != 0)
			{
				return MinSize.x;
			}
			return _selfRectTransform.rect.width - Padding.x;
		}
	}

	protected virtual float MinY
	{
		get
		{
			if ((ControlAxes & Mode.Vertical) != 0)
			{
				return MinSize.y;
			}
			return _selfRectTransform.rect.height - Padding.y;
		}
	}

	protected virtual float MaxX
	{
		get
		{
			if ((ControlAxes & Mode.Horizontal) != 0)
			{
				return MaxSize.x;
			}
			return _selfRectTransform.rect.width - Padding.x;
		}
	}

	protected virtual float MaxY
	{
		get
		{
			if ((ControlAxes & Mode.Vertical) != 0)
			{
				return MaxSize.y;
			}
			return _selfRectTransform.rect.height - Padding.y;
		}
	}

	private void Start()
	{
		Refresh();
	}

	protected virtual void Update()
	{
		Recalculate();
	}

	public void Recalculate()
	{
		if (!_isTextNull && (Text.text != _lastText || _lastSize != _selfRectTransform.rect.size || _forceRefresh || ControlAxes != _lastControlAxes))
		{
			Vector2 preferredValues = Text.GetPreferredValues(MaxX, MaxY);
			preferredValues.x = Mathf.Clamp(preferredValues.x, MinX, MaxX);
			preferredValues.y = Mathf.Clamp(preferredValues.y, MinY, MaxY);
			preferredValues += Padding;
			if ((ControlAxes & Mode.Horizontal) != 0)
			{
				_selfRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredValues.x);
				if (ResizeTextObject)
				{
					_textRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredValues.x);
				}
			}
			if ((ControlAxes & Mode.Vertical) != 0)
			{
				_selfRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredValues.y);
				if (ResizeTextObject)
				{
					_textRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredValues.y);
				}
			}
			_lastText = Text.text;
			_lastSize = _selfRectTransform.rect.size;
			_lastControlAxes = ControlAxes;
			_forceRefresh = false;
		}
	}

	public virtual void Refresh()
	{
		_forceRefresh = true;
		_isTextNull = Text == null;
		if ((bool)Text)
		{
			_textRectTransform = Text.GetComponent<RectTransform>();
		}
		_selfRectTransform = GetComponent<RectTransform>();
	}

	private void OnValidate()
	{
		Refresh();
	}
}
