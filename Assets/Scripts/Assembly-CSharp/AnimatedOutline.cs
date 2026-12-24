using UnityEngine;
using UnityEngine.UI;

public class AnimatedOutline : MonoBehaviour
{
	private void Start()
	{
		Image component = GetComponent<Image>();
		Material material = component.material;
		RectTransform rectTransform = component.rectTransform;
		material.SetVector("_RectSize", new Vector4(rectTransform.rect.width, rectTransform.rect.height, 0f, 0f));
	}

	private void Update()
	{
	}
}
