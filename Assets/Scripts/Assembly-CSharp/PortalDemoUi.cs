using Assets.Scripts.Utility;
using UnityEngine;

public class PortalDemoUi : MonoBehaviour
{
	public void Open()
	{
		MyTime.Pause();
		base.gameObject.SetActive(true);
	}

	private void OnDisable()
	{
		MyTime.Unpause();
	}
}
