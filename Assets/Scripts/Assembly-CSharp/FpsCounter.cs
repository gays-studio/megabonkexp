using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
	public TextMeshProUGUI text;

	private List<float> samples;

	private void Awake()
	{
		samples = new List<float>();
		InvokeRepeating("UpdateFps", 0.5f, 0.5f);
	}

	private void UpdateFps()
	{
		float num = Mathf.RoundToInt(samples.Average());
		text.text = num.ToString();
		samples = new List<float>();
	}

	private void Update()
	{
		samples.Add(Mathf.RoundToInt(1f / Time.smoothDeltaTime));
	}
}
