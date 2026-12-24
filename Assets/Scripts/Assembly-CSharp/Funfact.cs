using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class Funfact : MonoBehaviour
{
	public TextMeshProUGUI t_text;

	private string[] facts;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239B84B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private string GetRandomFact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239B8A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239B8E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Funfact()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x239BBCA) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
