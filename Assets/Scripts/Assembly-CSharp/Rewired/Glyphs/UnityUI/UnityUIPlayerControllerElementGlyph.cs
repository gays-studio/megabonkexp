using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Player Controller Element Glyph")]
	public class UnityUIPlayerControllerElementGlyph : UnityUIPlayerControllerElementGlyphBase
	{
		[Tooltip("The Player id.")]
		[SerializeField]
		private int _playerId;

		[Tooltip("The Action name.")]
		[SerializeField]
		private string _actionName;

		[NonSerialized]
		private int _actionId;

		[NonSerialized]
		private bool _actionIdCached;

		public override int playerId
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F1236) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
			}
		}

		public override int actionId
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F125B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F13EF) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public string actionName
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F1577) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F1584) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		private void CacheActionId()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F12A5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public UnityUIPlayerControllerElementGlyph()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21F15A0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
