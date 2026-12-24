using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Localization
{
	[AddComponentMenu("Rewired/Localization/Localized String Provider")]
	public class LocalizedStringProvider : LocalizedStringProviderBase
	{
		[SerializeField]
		[Tooltip("A JSON file containing localizied string key value pairs.")]
		private TextAsset _localizedStringsFile;

		[NonSerialized]
		private Dictionary<string, string> _dictionary;

		[NonSerialized]
		private bool _initialized;

		protected virtual Dictionary<string, string> dictionary
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EAF34) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EAF44) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public virtual TextAsset localizedStringsFile
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EAF54) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21EAF64) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected override bool initialized
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EAF93) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		protected override bool Initialize()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EAFB8) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected virtual bool TryLoadLocalizedStringData()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EB02B) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		protected override bool TryGetLocalizedString(string key, out string result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EB1CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public LocalizedStringProvider()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EB259) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
