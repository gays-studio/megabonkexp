using UnityEngine;
using UnityEngine.UI;

public class CreditsWindow : MonoBehaviour
{
	private float nextUpdateTime;

	private int holdingDir;

	private float cooldownTimer;

	public ScrollRect scrollRect;

	private float multiplier;

	private void Update()
	{
		if (Input.GetAxisRaw("Vertical") > 0.2f)
		{
			if (holdingDir != 1)
			{
				ResetCooldown();
			}
			holdingDir = 1;
		}
		else if (Input.GetAxisRaw("Vertical") < -0.2f)
		{
			if (holdingDir != -1)
			{
				ResetCooldown();
			}
			holdingDir = -1;
		}
		else
		{
			if (holdingDir != 0)
			{
				ResetCooldown();
			}
			holdingDir = 0;
		}
		if (!(nextUpdateTime > Time.time))
		{
			nextUpdateTime = Time.time + cooldownTimer;
			cooldownTimer *= 0.6f;
			multiplier *= 1.015f;
			cooldownTimer = Mathf.Clamp(cooldownTimer, 0.01f, 0.35f);
			if (holdingDir != 0)
			{
				scrollRect.verticalNormalizedPosition += (float)holdingDir * 0.01f * multiplier;
			}
		}
	}

	private void ResetCooldown()
	{
		multiplier = 1f;
		cooldownTimer = 0.3f;
		nextUpdateTime = Time.time;
	}
}
