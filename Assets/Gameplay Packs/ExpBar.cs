using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExpBar : MonoBehaviour
{

	public Slider slider;
	public Gradient gradient;
	public Image fill;


	//adjustment needed to be made
	public void SetExpThreshold(int expThreshold)
	{
		slider.maxValue = expThreshold;
		slider.value = 0;

	}

    public void SetExp(int expPoints)
	{
		slider.value = expPoints;
	}

}
