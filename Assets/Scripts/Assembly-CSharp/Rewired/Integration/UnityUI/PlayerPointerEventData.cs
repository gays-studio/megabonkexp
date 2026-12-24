using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Rewired.UI;
using UnityEngine.EventSystems;

namespace Rewired.Integration.UnityUI
{
	public class PlayerPointerEventData : PointerEventData
	{
		public int playerId
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E0166) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public int inputSourceIndex
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E0186) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public IMouseInputSource mouseSource
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E01A7) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21E01B7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public ITouchInputSource touchSource
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E01D7) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21E01E7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public PointerEventType sourceType
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E0206) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public int buttonIndex
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21E0226) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public PlayerPointerEventData(EventSystem eventSystem) : base(eventSystem)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21E024B) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public override string ToString()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21E02FA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
