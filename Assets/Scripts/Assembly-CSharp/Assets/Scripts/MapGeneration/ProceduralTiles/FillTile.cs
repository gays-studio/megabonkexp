using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.MapGeneration.ProceduralTiles
{
	public class FillTile : MonoBehaviour
	{
		public MeshRenderer renderer;

		public EFillType fillType;

		public bool cross;

		public bool useEdge;

		public void SetFillType(EFillType type, StageData stageData, bool useEdgeTextures = false)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2250CF9) is corrupt (Mismatched instance parameter. Expecting an instance of StageData, actually {'local4' (type System.Int32)}) and cannot be created as IL.");
		}

		private void OnValidate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2250D45) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}
