using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class GoldCounter : MonoBehaviour
{
	public TextMeshProUGUI t_silver;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239C008) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239C3D2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Refresh(int delta)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239C23A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239C491) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}
