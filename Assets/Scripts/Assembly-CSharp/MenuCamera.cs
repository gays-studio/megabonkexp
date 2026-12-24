using UnityEngine;

public class MenuCamera : MonoBehaviour
{
	public Transform defaultTransform;

	public Transform characterSelectionTransform;

	private Transform currentTransform;

	public Camera camera;

	private void Start()
	{
		camera.useOcclusionCulling = false;
		currentTransform = defaultTransform;
	}

	public void GoToCharacters()
	{
		currentTransform = characterSelectionTransform;
	}

	public void GoToMain()
	{
		currentTransform = defaultTransform;
	}

	private void Update()
	{
		base.transform.position = Vector3.Lerp(base.transform.position, currentTransform.position, Time.deltaTime * 1.5f);
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, currentTransform.rotation, Time.deltaTime * 1.5f);
	}
}
