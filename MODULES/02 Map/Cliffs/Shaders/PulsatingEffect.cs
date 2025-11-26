using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace NW_GlobalMap
{
	public class PulsatingEffect : MonoBehaviour
	{
        public Material pulsatingMaterial;
        public float pulseDuration = 2.0f;  // Время для появления и затухания (по 2 секунды)

        void Start()
        {
            return;
            // Устанавливаем скорость пульсации
            pulsatingMaterial.SetFloat("_PulseSpeed", 1 / pulseDuration);  // 1 / 2 = 0.5
        }
    }
}