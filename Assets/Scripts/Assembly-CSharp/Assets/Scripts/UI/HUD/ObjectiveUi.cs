using System;
using System.Collections;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.UI.HUD
{
	public class ObjectiveUi : MonoBehaviour
	{
		public GameObject objectivePrefab;

		private ObjectivePrefabUi currentObjective;

		public AudioSource a_new;

		public AudioSource a_complete;

		public LocalizedString findBoss;

		public LocalizedString defeatBoss;

		public LocalizedString defeatBossFinal;

		public LocalizedString survive;

		public LocalizedString enterPortal;

		public LocalizedString graveyardCryptEscape;

		public LocalizedString graveyardCryptKeys;

		public LocalizedString graveyardFindCrypt;

		private void Awake()
		{
			InteractableBossSpawner.A_BossSpawned = (Action)Delegate.Combine(InteractableBossSpawner.A_BossSpawned, new Action(OnBossSpawned));
			InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Combine(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnBossDefeated));
			EnemyManager.A_StageBossDied = (Action)Delegate.Combine(EnemyManager.A_StageBossDied, new Action(OnStageBossDied));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
		}

		private void OnDestroy()
		{
			InteractableBossSpawner.A_BossSpawned = (Action)Delegate.Remove(InteractableBossSpawner.A_BossSpawned, new Action(OnBossSpawned));
			InteractableBossSpawner.A_BossDefeated = (Action<bool>)Delegate.Remove(InteractableBossSpawner.A_BossDefeated, new Action<bool>(OnBossDefeated));
			EnemyManager.A_StageBossDied = (Action)Delegate.Remove(EnemyManager.A_StageBossDied, new Action(OnStageBossDied));
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
		}

		private void Start()
		{
			if (MapController.IsFinalBossStage())
			{
				Invoke("FinalBossObjective", 0.5f);
			}
			else
			{
				Invoke("FirstObjective", 4f);
			}
		}

		private void FirstObjective()
		{
			if (MapController.currentMap.eMap == EMap.Graveyard)
			{
				AddObjective(graveyardCryptEscape, canComplete: true);
			}
			else
			{
				AddObjective(findBoss, canComplete: true);
			}
		}

		public void GraveyardKeys()
		{
			AddObjective(graveyardCryptKeys, canComplete: true, EObjective.CryptKeys);
		}

		private void FinalBossObjective()
		{
			AddObjective(defeatBossFinal, canComplete: true);
		}

		public void AddObjective(LocalizedString localizedString, bool canComplete, EObjective eObjective = EObjective.Generic)
		{
			CancelInvoke("FirstObjective");
			if (currentObjective != null)
			{
				currentObjective.Complete();
				a_complete.Play();
			}
			StartCoroutine(AnimateObjective(localizedString, canComplete, eObjective));
		}

		public void CompleteCurrentObjective()
		{
			if (currentObjective != null)
			{
				currentObjective.Complete();
				a_complete.Play();
				currentObjective = null;
			}
		}

		private IEnumerator AnimateObjective(LocalizedString objective, bool canComplete, EObjective eObjective)
		{
			yield return new WaitForSeconds(1f);
			currentObjective = Instantiate(objectivePrefab, objectivePrefab.transform.parent).GetComponent<ObjectivePrefabUi>();
			currentObjective.Set(objective, canComplete, eObjective);
			a_new.Play();
		}

		public void OnBossSpawned()
		{
			AddObjective(defeatBoss, canComplete: true);
		}

		private void OnBossDefeated(bool isOpeningPortal)
		{
			if (isOpeningPortal)
			{
				AddObjective(enterPortal, canComplete: true);
			}
			else
			{
				AddObjective(survive, canComplete: false);
			}
		}

		private void OnStageBossDied()
		{
			if (MapController.IsFinalBossStage())
			{
				CompleteCurrentObjective();
			}
		}

		private void OnItemAdded(EItem eItem)
		{
			if (eItem == EItem.CryptKey && MapController.currentMap.eMap == EMap.Graveyard && MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.CryptKey) == 4)
			{
				AddObjective(graveyardFindCrypt, canComplete: true);
			}
		}
	}
}
