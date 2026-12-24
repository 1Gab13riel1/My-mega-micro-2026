using UnityEngine;

namespace TEAM_FROG{
    public class Topping : MonoBehaviour
    {
        public bool HasLanded { get; private set; }
        public bool HasMissed { get; private set; }
        public bool HasHitStack { get; private set; }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            bool hitPlate = collision.gameObject.CompareTag("Plate");
            bool hitStack = collision.collider.TryGetComponent(out Topping other) && other.HasLanded;

            HasHitStack = hitStack;

            if (hitPlate || hitStack) HasLanded = true;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("MissZone"))
            {
                HasMissed = true;
            }
        }
    }
}