using Cpp2IlInjected;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.Localization
{
	public abstract class LocalizedStringProviderBase : MonoBehaviour, ILocalizedStringProvider
	{
		[SerializeField]
		[Tooltip("Determines if localized strings should be fetched immediately in bulk when available. If false, strings will be fetched when queried.")]
		private bool _prefetch;

		public virtual bool prefetch
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21EB2B3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EB2EE) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		protected abstract bool initialized { get; }

		protected virtual void OnEnable()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21EB436) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void OnDisable()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21EB496) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void Update()
		{
		}

		protected virtual void TrySetLocalizedStringProvider()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21EB68E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected abstract bool Initialize();

		public virtual void Reload()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21EB8AB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected abstract bool TryGetLocalizedString(string key, out string result);

		bool ILocalizedStringProvider.TryGetLocalizedString(string key, out string result)
		{
			throw new AnalysisFailedException("No IL was generated.");
		}
	}
}
