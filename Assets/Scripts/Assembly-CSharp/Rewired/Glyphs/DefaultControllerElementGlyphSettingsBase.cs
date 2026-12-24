using Cpp2IlInjected;
using UnityEngine;

namespace Rewired.Glyphs
{
	public abstract class DefaultControllerElementGlyphSettingsBase : MonoBehaviour
	{
		[Tooltip("The Controller element glyph options.")]
		[SerializeField]
		private ControllerElementGlyphSelectorOptions _options;

		[Tooltip("The prefab used for each glyph or text object.")]
		[SerializeField]
		private GameObject _glyphOrTextPrefab;

		public ControllerElementGlyphSelectorOptions options
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED154) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ED164) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public GameObject glyphOrTextPrefab
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21ED194) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21ED1A4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected virtual void OnEnable()
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void SetDefaults()
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		protected virtual void SetDefaultOptions()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x21ED25B) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		protected abstract void SetDefaultGlyphOrTextPrefab();
	}
}
