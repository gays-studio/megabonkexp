using System.Collections.Generic;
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
			pickupsList = new LinkedList<Pickup>();
			combineThreshold = 500;
			maxObjects = nMax;
			this.ePickup = ePickup;
		}

		public Pickup AddPickup(Vector3 pos)
		{
			if (pickupsList.Count >= maxObjects)
			{
				CombineOldestObjects();
			}
			Pickup component = PickupManager.Instance.GetNewPickup(ePickup, pos).GetComponent<Pickup>();
			LinkedListNode<Pickup> linkedListNode = pickupsList.AddLast(component);
			component.linkedListNode = linkedListNode;
			return component;
		}

		private void CombineOldestObjects()
		{
			LinkedListNode<Pickup> first = pickupsList.First;
			LinkedListNode<Pickup> next = first.Next;
			if (next != null)
			{
				next.Value.AddValue(first.Value);
				pickupsList.Remove(first);
				first.Value.linkedListNode = null;
				PickupManager.Instance.DespawnPickup(first.Value);
				if (next.Value.GetValue() >= combineThreshold)
				{
					pickupsList.Remove(next);
					pickupsList.AddLast(next);
				}
			}
		}

		public void RemovePickup(Pickup pickup)
		{
			pickupsList.Remove(pickup);
		}
	}
}
