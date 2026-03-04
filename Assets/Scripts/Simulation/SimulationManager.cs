using UnityEngine;

namespace FactoryIdle.Simulation
{
    public class SimulationManager : MonoBehaviour
    {
        [SerializeField] private FactoryIdle.Runtime.FieldState fieldState;

        private static SimulationManager instance;

        public static SimulationManager Instance => instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            Simulate(deltaTime);
        }

        public void SetFieldState(FactoryIdle.Runtime.FieldState newFieldState)
        {
            fieldState = newFieldState;
        }

        private void Simulate(float deltaTime)
        {
            SimulateMining(deltaTime);
            SimulateSmelting(deltaTime);
            SimulateCrafting(deltaTime);
        }

        private void SimulateMining(float deltaTime)
        {
        }

        private void SimulateSmelting(float deltaTime)
        {
        }

        private void SimulateCrafting(float deltaTime)
        {
        }
    }
}
