using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class CameraNoise : MonoBehaviour
{
    private NoiseBox boxX, boxY, boxZ;
    [SerializeField] float intensityMultiplier = 1f;
    [SerializeField] float frequencyMultiplier = 1f;

    private void Start()
    {
        boxX = CreateBox();
        boxY = CreateBox();
        boxZ = CreateBox();
    }

    private NoiseBox CreateBox() {

        NoiseBox box = new NoiseBox();
        box.AddModule(new NoiseModule(1, 10f));
        box.AddModule(new NoiseModule(3, 5f));
        box.AddModule(new NoiseModule(5, 2.5f));

        return box;
    }

    private void Update()
    {
        float t = Time.time * frequencyMultiplier;
        transform.localRotation = Quaternion.Euler(new Vector3(boxX.GetValue(t), boxY.GetValue(t), boxZ.GetValue(t)) * intensityMultiplier);
    }

    private class NoiseBox
    {
        private List<NoiseModule> modules = new List<NoiseModule>();

        public void AddModule(NoiseModule module)
        {
            modules.Add(module);
        }

        public float GetValue(float time)
        {
            float r = 1;
            foreach (NoiseModule mod in modules)
            {
                r *= mod.GetValue(time);
            }

            return r;
        }
    }

    private class NoiseModule
    {
        private float phase;
        private float frequency, amplitude;

        public NoiseModule(float frequency, float amplitude)
        {
            phase = Random.Range(0, 100f);
            this.frequency = frequency;
            this.amplitude = amplitude;
        }

        public float GetValue(float time)
        {
            return (Mathf.PerlinNoise1D(frequency * (time + phase)) - 0.5f) * 2 * amplitude;
        }
    }
}
