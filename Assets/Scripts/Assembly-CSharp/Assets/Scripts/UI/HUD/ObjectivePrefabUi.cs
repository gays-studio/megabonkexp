using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

namespace Assets.Scripts.UI.HUD
{
	public class ObjectivePrefabUi : MonoBehaviour
	{
		public GameObject checkBox;

		public GameObject checkMark;

		public TextMeshProUGUI t_objective;

		public LayoutGroup content;

		public TextSizer textSizer;

		private EObjective eObjective;

		private LocalizedString localizedObjective;

		public RawImage overlay;

		private float padding;

		private int paddingWidth;

		private float slideTime;

		private float timer;

		private bool completed;

		private Color completedColor;

		private void Awake()
		{
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
		}

		private void OnDestroy()
		{
			ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
		}

		private void OnItemAdded(EItem eItem)
		{
			if (eItem == EItem.CryptKey && eObjective == EObjective.CryptKeys)
			{
				RefreshText();
			}
		}

		private void RefreshText()
		{
			if (eObjective == EObjective.CryptKeys)
			{
				int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.CryptKey);
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"current",
						amount.ToString()
					},
					{
						"target",
						4.ToString()
					}
				};
				t_objective.text = localizedObjective.GetLocalizedString(dictionary);
			}
			else if (eObjective == EObjective.Generic)
			{
				t_objective.text = localizedObjective.GetLocalizedString();
			}
			Invoke("PadAndRebuild", 0.5f);
		}

		public void Set(LocalizedString localizedObjective, bool showCheckmark, EObjective eObjective = EObjective.Generic)
		{
			this.eObjective = eObjective;
			base.gameObject.SetActive(value: true);
			checkBox.SetActive(showCheckmark);
			this.localizedObjective = localizedObjective;
			RefreshText();
		}

		private void Update()
		{
			if (timer < 1f)
			{
				if (completed)
				{
					timer = Mathf.Clamp01(timer + MyTime.deltaTime * 2f);
					overlay.color = Color.Lerp(Color.green, completedColor, Easing.InQuad(timer));
					content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Easing.OutCirc(timer));
					return;
				}
				timer = Mathf.Clamp01(timer + MyTime.deltaTime / slideTime);
				content.padding.left = (int)Mathf.Lerp(paddingWidth, 0f, Easing.OutCubic(timer));
				float num = Mathf.PingPong(timer * 4f, 0.95f);
				overlay.color = new Color(num, num, num, 1f);
				content.transform.localScale = Vector3.Lerp(Vector3.one * 1.5f, Vector3.one, Easing.OutCirc(timer));
				content.SetLayoutHorizontal();
				content.SetLayoutVertical();
				if (timer >= 1f)
				{
					overlay.color = Color.black;
					content.transform.localScale = Vector3.one;
					content.padding.left = 0;
				}
			}
			else if (content.padding.left != 0)
			{
				content.padding.left = 0;
			}
		}

		private void PadAndRebuild()
		{
			Rebuild();
			Canvas.ForceUpdateCanvases();
			paddingWidth = (int)(0f - (content.GetComponent<RectTransform>().rect.width + padding * 2f));
			content.padding.left = paddingWidth;
		}

		private void Rebuild()
		{
			textSizer.Refresh();
			textSizer.Recalculate();
			LayoutRebuilder.ForceRebuildLayoutImmediate(textSizer.transform as RectTransform);
			LayoutGroup[] componentsInChildren = base.transform.GetComponentsInChildren<LayoutGroup>();
			for (int num = componentsInChildren.Length - 1; num >= 0; num--)
			{
				componentsInChildren[num].CalculateLayoutInputHorizontal();
				componentsInChildren[num].CalculateLayoutInputVertical();
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[num].transform as RectTransform);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}

		public void Complete()
		{
			checkMark.SetActive(value: true);
			overlay.color = Color.green;
			timer = 0f;
			content.padding.left = 0;
			completed = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		}

		public ObjectivePrefabUi()
		{
			padding = 20f;
			slideTime = 1f;
			completedColor = Color.Lerp(Color.green, Color.black, 0.8f);
		}
	}
}
