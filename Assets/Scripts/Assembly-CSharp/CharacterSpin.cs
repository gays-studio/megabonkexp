using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterSpin : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	private float totalSpin;

	private Vector2 lastPosition;

	private bool mouseSpinning;

	public Transform playerRenderer;

	private float maxSpin = 600f;

	private float controllerSpin = 4f;

	private void OnEnable()
	{
		mouseSpinning = false;
	}

	private void Update()
	{
		if (mouseSpinning)
		{
			float num = Input.mousePosition.x - lastPosition.x;
			AddSpin(0f - num);
			lastPosition = Input.mousePosition;
		}
		if (MyInputManager.GetButton(MyInputManager.UIShoulderLeft))
		{
			AddSpin(controllerSpin);
		}
		else if (MyInputManager.GetButton(MyInputManager.UIShoulderRight))
		{
			AddSpin(0f - controllerSpin);
		}
		if (totalSpin != 0f)
		{
			float num2 = totalSpin * 4f;
			float num3 = Mathf.Sign(num2);
			num2 = Mathf.Clamp(Mathf.Abs(num2), 40f, 1500f) * num3;
			float num4 = num2 * Time.deltaTime;
			totalSpin -= num4;
			playerRenderer.Rotate(Vector3.up * num4, Space.World);
			if (Mathf.Abs(totalSpin) <= 0.1f)
			{
				totalSpin = 0f;
			}
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		mouseSpinning = true;
		lastPosition = eventData.position;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		mouseSpinning = false;
	}

	private void AddSpin(float spin)
	{
		totalSpin += spin;
		totalSpin = Mathf.Clamp(totalSpin, 0f - maxSpin, maxSpin);
	}
}
