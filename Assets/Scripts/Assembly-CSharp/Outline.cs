using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
	public enum Mode
	{
		OutlineAll = 0,
		OutlineVisible = 1,
		OutlineHidden = 2,
		OutlineAndSilhouette = 3,
		SilhouetteOnly = 4
	}

	[Serializable]
	private class ListVector3
	{
		public List<Vector3> data;
	}

	private static HashSet<Mesh> registeredMeshes;

	[SerializeField]
	private Mode outlineMode;

	[SerializeField]
	private Color outlineColor;

	[SerializeField]
	[Range(0f, 10f)]
	private float outlineWidth;

	[Header("Optional")]
	[SerializeField]
	[Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
	private bool precomputeOutline;

	[SerializeField]
	[HideInInspector]
	private List<Mesh> bakeKeys;

	[SerializeField]
	[HideInInspector]
	private List<ListVector3> bakeValues;

	private Renderer[] renderers;

	private Material outlineMaskMaterial;

	private Material outlineFillMaterial;

	private bool needsUpdate;

	public Mode OutlineMode
	{
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BFA23) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		set
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BFA33) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}

	public Color OutlineColor
	{
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BFA4A) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		set
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BFA57) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}

	public float OutlineWidth
	{
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BFA65) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		set
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BFA75) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BFB18) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C0139) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C02E4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C0644) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C0899) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(this);
		UnityEngine.Object.Destroy(this);
	}

	private void Bake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C040D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void LoadSmoothNormals()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BFD75) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private List<Vector3> SmoothNormals(Mesh mesh)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C0ADC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void CombineSubmeshes(Mesh mesh, Material[] materials)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C1767) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateMaterialProperties()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C06AE) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Material, actually {'this' (function parameter, type Outline)}) and cannot be created as IL.");
	}

	public Outline()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C1846) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static Outline()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C190F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
