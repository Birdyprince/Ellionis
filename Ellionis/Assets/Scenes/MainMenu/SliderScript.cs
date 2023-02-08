using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Scenes.MainMenu
{
    public class SliderScript : MonoBehaviour
    {
        public Slider slider;

        public void ChangeVolume()
        {
            AudioListener.volume = slider.value;
        }
    }
}
