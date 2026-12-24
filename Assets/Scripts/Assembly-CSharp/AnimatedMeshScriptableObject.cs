using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class AnimatedMeshScriptableObject : ScriptableObject
{
	[Serializable]
	public struct Animation
	{
		public string Name;

		public List<Mesh> Meshes;
	}

	public int AnimationFPS;

	public List<Animation> Animations;

	public AnimatedMeshScriptableObject()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2165179) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
