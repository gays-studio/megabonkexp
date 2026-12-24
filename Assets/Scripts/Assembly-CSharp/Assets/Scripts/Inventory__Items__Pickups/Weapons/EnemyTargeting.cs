using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public static class EnemyTargeting
	{
		private static int currentBufferCount;

		private static Collider[] enemyBuffer;

		private static RaycastHit[] losBuf;

		private static EnemyScanContainer currentBufferContainer;

		private static readonly Dictionary<Type, Collider[]> buffers;

		private static readonly object nullType;

		private static readonly RaycastHit[] raycastBuffer;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226553C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226561C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void Reset()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22656BB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetEnemiesInRadiusSafe(object owner, Vector3 pos, float range, out Collider[] buffer)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2264506) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		public static Enemy GetEnemy(Vector3 position, float range, int projectileIndex, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2265ABE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Enemy GetRandomEnemyInRadius(Vector3 position, float range, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2266309) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		private static int GetEnemiesInRadius(Vector3 position, float range, out Collider[] enemies)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22657D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Enemy GetTargetedEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2265CDF) is corrupt (Local local5 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		private static Enemy GetSmartEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22663CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Enemy GetClosestEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2266A62) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Enemy GetRandomEnemy(Collider[] colliders, int count, Vector3 pos, bool useVision, GameObject exceptObject)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2265ED2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool ShouldPickRandom(int idx, float ratio)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2265C47) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static EnemyTargeting()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2266E9C) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}
