using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Pickups
{
	public class PickupStackableList
	{
		private int maxObjects;

		private EPickup ePickup;

		public LinkedList<Pickup> pickupsList;

		private int combineThreshold;

		public PickupStackableList(int nMax, EPickup ePickup)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x227D507) is corrupt (Local local3 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		public Pickup AddPickup(Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227D5EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CombineOldestObjects()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227D73B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void RemovePickup(Pickup pickup)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227D8A3) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}
	}
}
