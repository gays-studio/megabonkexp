using UnityEngine;

public class FlipAnimationFox : MonoBehaviour
{
	public Animator animator;

	private bool isJumping;

	public Transform flipTransform;

	private float lastAnimationTime;

	private int jumpCount;

	public GameObject[] defaultHandhelds;

	public GameObject[] flippedHandhelds;

	private void Update()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("Jump"))
		{
			float normalizedTime = currentAnimatorStateInfo.normalizedTime;
			if (!isJumping)
			{
				isJumping = true;
				OnJumpAnimationStart();
			}
			else if (normalizedTime < lastAnimationTime)
			{
				OnJumpAnimationFinishOrInterrupted();
				OnJumpAnimationStart();
			}
			lastAnimationTime = normalizedTime;
		}
		else if (isJumping)
		{
			isJumping = false;
			OnJumpAnimationFinishOrInterrupted();
		}
	}

	private void OnJumpAnimationStart()
	{
		jumpCount++;
		if (jumpCount % 2 == 0)
		{
			flipTransform.localScale = new Vector3(-1f, 1f, 1f);
			FlipHandhelds(flip: true);
		}
		else
		{
			flipTransform.localScale = Vector3.one;
			FlipHandhelds(flip: false);
		}
	}

	private void OnJumpAnimationFinishOrInterrupted()
	{
		flipTransform.localScale = Vector3.one;
		FlipHandhelds(flip: false);
	}

	private void FlipHandhelds(bool flip)
	{
		GameObject[] array = defaultHandhelds;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(!flip);
		}
		array = flippedHandhelds;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(flip);
		}
	}
}
