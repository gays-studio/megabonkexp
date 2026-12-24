using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class MenuEnts : MonoBehaviour
{
	private class EntData
	{
		public GameObject obj;

		public int dir;

		public float speed;
	}

	public GameObject entPrefab;

	public Transform leftPos;

	public Transform rightPos;

	private float baseSpeed;

	private List<EntData> ents;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2354CDB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235531D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FaceDirection(Transform tr, int dir)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23551ED) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MenuEnts()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23557B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}
