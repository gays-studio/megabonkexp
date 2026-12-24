using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Cpp2IlInjected;
using UnityEngine;

public class GenericPowerupPrefab : MonoBehaviour
{
	public Pickup pickup;

	public ParticleSystem ps;

	public MeshRenderer minimapRenderer;

	public MeshRenderer iconRenderer;

	public Material hpMaterial;

	public Material nukeMaterial;

	public Material timeFreezeMaterial;

	public Material shieldMaterial;

	public Material rageMaterial;

	public Material hasteMaterial;

	public Material stonksMaterial;

	public Material magnetMaterial;

	private MaterialPropertyBlock propertyBlock;

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23139BC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Set(EPickup ePickup)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2313A50) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Material GetMinimapMaterial(EPickup ePickup)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2313C00) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}
