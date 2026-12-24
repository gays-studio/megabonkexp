using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace Rewired.Glyphs.UnityUI
{
	[AddComponentMenu("Rewired/Glyphs/Unity UI/Unity UI Text Mesh Pro Glyph Helper")]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class UnityUITextMeshProGlyphHelper : MonoBehaviour
	{
		private delegate bool ParseTagAttributesHandler(string text, int startIndex, int count, out string replacement);

		private abstract class Tag
		{
			public enum TagType
			{
				ControllerElement = 0,
				Action = 1,
				Player = 2
			}

			public abstract class Pool
			{
				public abstract bool Return(Tag obj);
			}

			public sealed class Pool<T> : Pool where T : Tag, new()
			{
				private readonly List<T> _list;

				public Pool()
				{
					throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x39BDED6) is corrupt (FieldRead is null) and cannot be created as IL.");
				}

				public T Get()
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x39BDF41) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public override bool Return(Tag obj)
				{
					throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x39BDFDE) is corrupt (FieldRead is null) and cannot be created as IL.");
				}
			}

			public readonly TagType tagType;

			private Pool _pool;

			protected Pool pool
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FA894) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21FA8A4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
				}
			}

			protected Tag(TagType tagType)
			{
			}

			public void ReturnToPool()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F404A) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			protected abstract void Clear();

			public static void Clear(List<Tag> list)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F4DA1) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private sealed class ControllerElementTag : Tag
		{
			public DisplayType type;

			public int playerId;

			public int actionId;

			public AxisRange actionRange;

			private readonly List<GlyphOrText> _glyphsOrText;

			public List<GlyphOrText> glyphsOrText
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FA8C4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			public override string ToString()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FA962) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public ControllerElementTag() : base(TagType.ControllerElement)
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FAB09) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			protected override void Clear()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FABA2) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, Pool<ControllerElementTag> pool, out ControllerElementTag result)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F5C22) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private sealed class ActionTag : Tag
		{
			public int actionId;

			public AxisRange actionRange;

			private string _displayName;

			public string displayName
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FABD4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21FABE4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
				}
			}

			public override string ToString()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FAC5E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public ActionTag() : base(TagType.Action)
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FAD7B) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			protected override void Clear()
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FADA9) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, Pool<ActionTag> pool, out ActionTag result)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F6D32) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private sealed class PlayerTag : Tag
		{
			public int playerId;

			private string _displayName;

			public string displayName
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FADC4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21FADD4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
				}
			}

			public override string ToString()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FAE32) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public PlayerTag() : base(TagType.Player)
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FAF0B) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			protected override void Clear()
			{
				throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FAF30) is corrupt (Instance or field is null) and cannot be created as IL.");
			}

			public static bool TryParseString(string text, int startIndex, int count, StringBuilder sb1, StringBuilder sb2, Dictionary<string, string> workDictionary, Pool<PlayerTag> pool, out PlayerTag result)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F76F4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private struct GlyphOrText : IEquatable<GlyphOrText>
		{
			public string glyphKey;

			public Sprite sprite;

			public string name;

			public override bool Equals(object obj)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FAF89) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public override int GetHashCode()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FB02D) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public bool Equals(GlyphOrText other)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB0EA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
			}

			public static bool operator ==(GlyphOrText a, GlyphOrText b)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB19C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
			}

			public static bool operator !=(GlyphOrText a, GlyphOrText b)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FA052) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
			}
		}

		private class Asset
		{
			public readonly uint id;

			private ITMProSpriteAsset _spriteAsset;

			private Material _material;

			private static uint s_idCounter;

			private static Shader __tmProShader;

			public ITMProSpriteAsset spriteAsset
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB214) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			public Material material
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB224) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			private static Shader tmProShader
			{
				get
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB4C8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
				}
			}

			public Asset(Material baseMaterial)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F9192) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public static Material CreateMaterial(Material baseMaterial, uint id)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB34F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public void Destroy()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F3F47) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		[Serializable]
		public struct TMProSpriteOptions : IEquatable<TMProSpriteOptions>
		{
			[Tooltip("Scale.")]
			[SerializeField]
			private float _scale;

			[Tooltip("This value will be multiplied by the Sprite width and height and applied to offset.")]
			[SerializeField]
			private Vector2 _offsetSizeMultiplier;

			[Tooltip("An extra offset that is cumulative with Offset Size Multiplier.")]
			[SerializeField]
			private Vector2 _extraOffset;

			[Tooltip("This value will be multiplied by the Sprite width applied to X Advance.")]
			[SerializeField]
			private float _xAdvanceWidthMultiplier;

			[Tooltip("An extra offset that is cumulative with X Advance Width Multiplier.")]
			[SerializeField]
			private float _extraXAdvance;

			public float scale
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB544) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public Vector2 offsetSizeMultiplier
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB565) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public Vector2 extraOffset
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB585) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public float xAdvanceWidthMultiplier
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB5A5) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public float extraXAdvance
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB5C5) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public static TMProSpriteOptions Default
			{
				get
				{
					throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FA675) is corrupt (Instance or field is null) and cannot be created as IL.");
				}
			}

			public override bool Equals(object obj)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FB609) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public override int GetHashCode()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB6BD) is corrupt (Mismatched instance parameter. Expecting an instance of System.Single, actually {'this' (function parameter, type Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper+TMProSpriteOptions)}) and cannot be created as IL.");
			}

			public bool Equals(TMProSpriteOptions other)
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB7E9) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
			}

			public static bool operator ==(TMProSpriteOptions a, TMProSpriteOptions b)
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB870) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
			}

			public static bool operator !=(TMProSpriteOptions a, TMProSpriteOptions b)
			{
				throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x21FB8FE) is corrupt (Missing a comparison argument) and cannot be created as IL.");
			}
		}

		[Serializable]
		public struct SpriteMaterialProperties
		{
			[Tooltip("Sprite material color.")]
			[SerializeField]
			private Color _color;

			public Color color
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FB929) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public static SpriteMaterialProperties Default
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FA68A) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}
		}

		private interface ITMProSprite
		{
			uint id { get; set; }

			float width { get; set; }

			float height { get; set; }

			float xOffset { get; set; }

			float yOffset { get; set; }

			float xAdvance { get; set; }

			Vector2 position { get; set; }

			Vector2 pivot { get; set; }

			float scale { get; set; }

			string name { get; set; }

			uint unicode { get; set; }

			int hashCode { get; set; }

			Sprite sprite { get; set; }
		}

		private interface ITMProSpriteAsset
		{
			int spriteCount { get; }

			Texture spriteSheet { get; set; }

			TMP_SpriteAsset GetSpriteAsset();

			ITMProSprite GetSprite(int index);

			void AddSprite(ITMProSprite sprite);

			bool Contains(string spriteName);

			void Clear();

			void UpdateLookupTables();

			void Destroy();
		}

		private static class TMProAssetVersionHelper
		{
			private static bool _isVersionSupportedChecked;

			private static bool CheckVersionSupported()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB95D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public static ITMProSprite CreateSprite()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F8F78) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public static ITMProSpriteAsset CreateSpriteAsset()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FB275) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private class TMProSprite_AssetV1_0_0 : ITMProSprite
		{
			public class TMPro_SpriteAsset : ITMProSpriteAsset
			{
				private TMP_SpriteAsset _spriteAsset;

				private readonly List<TMProSprite_AssetV1_0_0> _sprites;

				public int spriteCount
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC5E7) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public Texture spriteSheet
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC608) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC628) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public TMPro_SpriteAsset()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FBD38) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}

				public TMP_SpriteAsset GetSpriteAsset()
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FC654) is corrupt (Return value is missing) and cannot be created as IL.");
				}

				public ITMProSprite GetSprite(int index)
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FC6B0) is corrupt (Don't know what method is being called) and cannot be created as IL.");
				}

				public void AddSprite(ITMProSprite sprite)
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC71D) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void Clear()
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC8C3) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public bool Contains(string spriteName)
				{
					throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x21FC966) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void UpdateLookupTables()
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC9D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void Destroy()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FCA37) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
				}
			}

			public TMP_Sprite spriteInfo;

			public uint id
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC288) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC2A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float width
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC2C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC2E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float height
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC308) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC328) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float xOffset
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC348) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC368) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float yOffset
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC388) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC3A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float xAdvance
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC3C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC3E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public Vector2 position
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC408) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC428) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public Vector2 pivot
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC448) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC468) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float scale
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC488) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC4A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public string name
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC4C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC4E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public uint unicode
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC508) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC528) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public int hashCode
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC548) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC568) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public Sprite sprite
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC588) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FC5A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public TMProSprite_AssetV1_0_0()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FBBC7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		private class TMProSprite_AssetV1_1_0 : ITMProSprite
		{
			public class TMPro_SpriteCharacter
			{
				private const string typeFullName = "TMPro.TMP_SpriteCharacter";

				private readonly object _source;

				private readonly PropertyInfo _glyph;

				private readonly PropertyInfo _unicode;

				private readonly PropertyInfo _name;

				private readonly PropertyInfo _scale;

				private readonly PropertyInfo _glyphIndex;

				private static Type s_type;

				public object source
				{
					get
					{
						throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FDE24) is corrupt (Return value is missing) and cannot be created as IL.");
					}
				}

				public Glyph glyph
				{
					get
					{
						throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FDE5F) is corrupt (Mismatched instance parameter. Expecting an instance of System.Reflection.PropertyInfo, actually {'this' (function parameter, type Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper+TMProSprite_AssetV1_1_0+TMPro_SpriteCharacter)}) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FCFBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public uint unicode
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDBCB) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDCA2) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public string name
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDACB) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDB3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public float scale
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD97B) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDA4A) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public uint glyphIndex
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDEBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD0C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public TMPro_SpriteCharacter()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FCCED) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}

				private static Type GetReflectedType()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FDF73) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
				}
			}

			public class TMPro_SpriteGlyph
			{
				private const string typeFullName = "TMPro.TMP_SpriteGlyph";

				private readonly Glyph _source;

				private readonly FieldInfo _sprite;

				private static Type s_type;

				public Glyph source
				{
					get
					{
						throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FE0A4) is corrupt (Return value is missing) and cannot be created as IL.");
					}
				}

				public Sprite sprite
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDDA0) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDDFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public TMPro_SpriteGlyph()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FCABA) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}

				private static Type GetReflectedType()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FE123) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
				}

				private static void Initialize(Glyph glyph)
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE254) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public class TMPro_SpriteAsset : ITMProSpriteAsset
			{
				private readonly PropertyInfo _spriteCharacterTable;

				private readonly PropertyInfo _spriteGlyphTable;

				private readonly IList _spriteCharacterTableList;

				private readonly IList _spriteGlyphTableList;

				private readonly List<TMProSprite_AssetV1_1_0> _sprites;

				private TMP_SpriteAsset _spriteAsset;

				public int spriteCount
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE2A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public Texture spriteSheet
				{
					get
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE2C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
					set
					{
						throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE2E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
					}
				}

				public TMPro_SpriteAsset()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FBE9E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
				}

				public TMP_SpriteAsset GetSpriteAsset()
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FE314) is corrupt (Return value is missing) and cannot be created as IL.");
				}

				public ITMProSprite GetSprite(int index)
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FE370) is corrupt (Don't know what method is being called) and cannot be created as IL.");
				}

				public void AddSprite(ITMProSprite sprite)
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE3E2) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void Clear()
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE6A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public bool Contains(string spriteName)
				{
					throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x21FE81D) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void UpdateLookupTables()
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FE8D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}

				public void Destroy()
				{
					throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FE937) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
				}
			}

			private readonly TMPro_SpriteGlyph _spriteGlyph;

			private readonly TMPro_SpriteCharacter _spriteCharacter;

			private static bool? s_isVersionSupported;

			public TMPro_SpriteGlyph spriteGlyph
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FCFE4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			public TMPro_SpriteCharacter spriteCharacter
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FCFF4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			public uint id
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD008) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD02F) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float width
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD10A) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD196) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float height
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD2BA) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD346) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float xOffset
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD46A) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD4CC) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float yOffset
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD57A) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD5DC) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public float xAdvance
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD68A) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD6EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public Vector2 position
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD7B3) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD859) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public Vector2 pivot
			{
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FD8F3) is corrupt (Return value is missing) and cannot be created as IL.");
				}
				set
				{
				}
			}

			public float scale
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD918) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FD9CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public string name
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDA78) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDB08) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public uint unicode
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDB68) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDC1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public int hashCode
			{
				get
				{
					return 0;
				}
				set
				{
				}
			}

			public Sprite sprite
			{
				get
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDCF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
				set
				{
					throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FDDC8) is corrupt (One of the arguments is null) and cannot be created as IL.");
				}
			}

			public TMProSprite_AssetV1_1_0()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FBC43) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public static bool CheckVersionSupported()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FBA0F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
			}
		}

		private enum DisplayType
		{
			Glyph = 0,
			Text = 1,
			GlyphOrText = 2
		}

		[Tooltip("Enter text into this field and not in the TMPro Text field directly. Text will be parsed for special tags, and the final result will be passed on to the Text Mesh Pro Text component. See the documentation for special tag format.")]
		[SerializeField]
		[TextArea(3, 10)]
		private string _text;

		[Tooltip("Optional reference to an object that defines options. If blank, the global default options will be used.")]
		[SerializeField]
		private ControllerElementGlyphSelectorOptionsSOBase _options;

		[Tooltip("Options that control how Text Mesh Pro displays Sprites.")]
		[SerializeField]
		private TMProSpriteOptions _spriteOptions;

		[Tooltip("Optional material for Sprites. If blank, the default material will be used.\nMaterial is instantiated for each Sprite Asset, so making changes to values in the base material later will not affect Sprites. Changing the base material at runtime will copy only certain properties from the new material to Sprite materials.")]
		[SerializeField]
		private Material _baseSpriteMaterial;

		[Tooltip("If enabled, local values such as Sprite color will be used instead of the value on the base material.")]
		[SerializeField]
		private bool _overrideSpriteMaterialProperties;

		[Tooltip("These properties will override the properties on the Sprite material if Override Sprite Material Properties is enabled.")]
		[SerializeField]
		private SpriteMaterialProperties _spriteMaterialProperties;

		[NonSerialized]
		private TextMeshProUGUI _tmProText;

		[NonSerialized]
		private string _textPrev;

		[NonSerialized]
		private readonly StringBuilder _processTagSb;

		[NonSerialized]
		private readonly StringBuilder _tempSb;

		[NonSerialized]
		private readonly StringBuilder _tempSb2;

		[NonSerialized]
		private Asset _primaryAsset;

		[NonSerialized]
		private readonly List<Asset> _assignedAssets;

		[NonSerialized]
		private readonly List<Asset> _assetsPool;

		[NonSerialized]
		private readonly List<ActionElementMap> _tempAems;

		[NonSerialized]
		private readonly List<Sprite> _tempGlyphs;

		[NonSerialized]
		private readonly List<Asset> _dirtyAssets;

		[NonSerialized]
		private readonly List<string> _tempKeys;

		[NonSerialized]
		private readonly List<GlyphOrText> _glyphsOrTextTemp;

		[NonSerialized]
		private readonly List<Asset> _currentlyUsedAssets;

		[NonSerialized]
		private readonly List<Tag> _currentTags;

		[NonSerialized]
		private Dictionary<string, string> _tempStringDictionary;

		[NonSerialized]
		private bool _initialized;

		[NonSerialized]
		private bool _rebuildRequired;

		[NonSerialized]
		private Texture2D _stubTexture;

		private Tag.Pool<ControllerElementTag> __controllerElementTagPool;

		private Tag.Pool<ActionTag> __actionTagPool;

		private Tag.Pool<PlayerTag> __playerTagPool;

		[NonSerialized]
		private Dictionary<string, ParseTagAttributesHandler> __tagHandlers;

		private static string[] __s_displayTypeNames;

		private static DisplayType[] __s_displayTypeValues;

		private static string[] __s_axisRangeNames;

		private static AxisRange[] __s_axisRangeValues;

		private Tag.Pool<ControllerElementTag> controllerElementTagPool
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F2489) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private Tag.Pool<ActionTag> actionTagPool
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F2509) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private Tag.Pool<PlayerTag> playerTagPool
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F2589) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private Dictionary<string, ParseTagAttributesHandler> tagHandlers
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F2670) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public virtual string text
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F29A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F29B4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public virtual ControllerElementGlyphSelectorOptionsSOBase options
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F29E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F29F4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public virtual TMProSpriteOptions spriteOptions
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F2A22) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x21F2ACB) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public virtual Material baseSpriteMaterial
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F30B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21F3118) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public virtual bool overrideSpriteMaterialProperties
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F3353) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F33BC) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		public virtual SpriteMaterialProperties spriteMaterialProperties
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21F34BA) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F350F) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private static int shaderPropertyId_color
		{
			get
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F94DA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		private static string[] s_displayTypeNames
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F9524) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private static DisplayType[] s_displayTypeValues
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F9605) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private static string[] s_axisRangeNames
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F9705) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private static AxisRange[] s_axisRangeValues
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F97D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected virtual void OnEnable()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F3560) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected virtual void Start()
		{
			MainUpdate();
		}

		protected virtual void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F3A81) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F3BAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public virtual void ForceUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F4081) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual ControllerElementGlyphSelectorOptions GetOptionsOrDefault()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F41C7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool Initialize()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F35A6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void MainUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x21F36FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool ParseText(string text, out string newText)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F4C98) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private bool ProcessNextTag(ref string text, StringBuilder sb)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21F4EF1) is corrupt (Local local8 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		private bool ProcessTag_ControllerElement(string text, int startIndex, int count, out string replacement)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F59B9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool ProcessTag_Action(string text, int startIndex, int count, out string replacement)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F6B4D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool ProcessTag_Player(string text, int startIndex, int count, out string replacement)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F752D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryCreateTMProString(List<GlyphOrText> glyphs, out string result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F68D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryGetControllerElementGlyphsOrText(ControllerElementTag tag, List<GlyphOrText> results)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F44B3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryGetActionDisplayName(ActionTag tag, out string result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F4AF9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryGetPlayerDisplayName(PlayerTag tag, out string result)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F4BB9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool TryAssignSprite(Sprite sprite, string key)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F7C99) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void RequireRebuild()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21F29D0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void CreatePrimaryAsset()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F4318) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Asset GetOrCreateAsset(Sprite sprite)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F88BB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private Asset CreateAsset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21F93A2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void RemoveUnusedAssets()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F5521) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private void SetDirty(Asset asset)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F907F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void ForEachAsset(Action<Asset> callback)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F3239) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void ParseAttributes(string text, int startIndex, int count, StringBuilder sbKey, StringBuilder sbValue, Dictionary<string, string> results)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x21F98AD) is corrupt (Local local6 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		private static bool IsValidKeyChar(char c)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F9F98) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool IsValidTagNameChar(char c)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21F58F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool IsValidNonQuotedValueChar(char c)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F9FD8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool IsEqual(List<GlyphOrText> a, List<GlyphOrText> b)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F498F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void WriteSpriteKey(StringBuilder sb, string key)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21F8425) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool TryGetGlyphsOrText(ActionElementMap aem, DisplayType displayType, List<Sprite> glyphs, List<string> keys, List<GlyphOrText> results)
		{
			throw new AnalysisFailedException("A problem was encountered.");
		}

		private static bool IsGlyphAllowed(DisplayType displayType)
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x21F8476) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		private static bool IsTextAllowed(DisplayType displayType)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21F8480) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private static void CopyMaterialProperties(Material source, Material destination)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FA106) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void CopySpriteMaterialPropertiesToMaterial(SpriteMaterialProperties properties, Material material)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21F943C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public UnityUITextMeshProGlyphHelper()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21FA373) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}
