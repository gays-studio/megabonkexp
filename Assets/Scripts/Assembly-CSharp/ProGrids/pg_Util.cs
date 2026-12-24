using System;
using System.Collections.Generic;
using System.Reflection;
using Cpp2IlInjected;
using UnityEngine;

namespace ProGrids
{
	public static class pg_Util
	{
		private abstract class SnapEnabledOverride
		{
			public abstract bool IsEnabled();
		}

		private class SnapIsEnabledOverride : SnapEnabledOverride
		{
			private bool m_SnapIsEnabled;

			public SnapIsEnabledOverride(bool snapIsEnabled)
			{
			}

			public override bool IsEnabled()
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2201403) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		private class ConditionalSnapOverride : SnapEnabledOverride
		{
			public Func<bool> m_IsEnabledDelegate;

			public ConditionalSnapOverride(Func<bool> d)
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2201295) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}

			public override bool IsEnabled()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2201418) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private const float EPSILON = 0.0001f;

		private static Dictionary<Transform, SnapEnabledOverride> m_SnapOverrideCache;

		private static Dictionary<Type, bool> m_NoSnapAttributeTypeCache;

		private static Dictionary<Type, MethodInfo> m_ConditionalSnapAttributeCache;

		public static Color ColorWithString(string value)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FEC0E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static Vector3 VectorToMask(Vector3 vec)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FEDDD) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}

		private static Axis MaskToAxis(Vector3 vec)
		{
			throw new AnalysisFailedException("An action of type NotEqualRegisterSetAction at (0x21FEDE8) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		private static Axis BestAxis(Vector3 vec)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21FEE49) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public static Axis CalcDragAxis(Vector3 movement, Camera cam)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FEE81) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float ValueFromMask(Vector3 val, Vector3 mask)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21FF463) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public static Vector3 SnapValue(Vector3 val, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x21FF6D3) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		private static Type GetType(string type, string assembly = null)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21FF8E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void SetUnityGridEnabled(bool isEnabled)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FFDCD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static bool GetUnityGridEnabled()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21FFF39) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static Vector3 SnapValue(Vector3 val, Vector3 mask, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22001C5) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public static Vector3 SnapToCeil(Vector3 val, Vector3 mask, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22004CB) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public static Vector3 SnapToFloor(Vector3 val, float snapValue)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2200690) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
		}

		public static Vector3 SnapToFloor(Vector3 val, Vector3 mask, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x220075B) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public static float Snap(float val, float round)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21FF7B6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float SnapToFloor(float val, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22006B0) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public static float SnapToCeil(float val, float snapValue)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22005D0) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public static Vector3 CeilFloor(Vector3 v)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22008B2) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public static void ClearSnapEnabledCache()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22008DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool SnapIsEnabled(Transform t)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2200ABF) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		static pg_Util()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2201322) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}
