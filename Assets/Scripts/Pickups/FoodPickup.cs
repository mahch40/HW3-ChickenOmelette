using UnityEngine;

namespace ChickenOmelette.Core
{
    public class FoodPickup : FallingPickup
    {
        [SerializeField, Min(0)] private int points = 50;
        [Tooltip("How many food units this piece adds to the progress bar.")]
        [SerializeField, Min(0)] private int foodValue = 1;

        protected override void OnCollected(GameObject player)
        {
            GameEvents.RaisePointsAwarded(points);
            GameEvents.RaiseFoodCollected(foodValue);
        }
    }
}