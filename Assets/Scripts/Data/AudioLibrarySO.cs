using UnityEngine;

namespace ChickenOmelette.Data
{
    /// <summary>
    /// Every one-shot sound in the game, in one asset (Resources/AudioLibrary).
    /// SfxDirector reads it; nothing else references clips directly.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Chicken Omelette/Audio Library")]
    public class AudioLibrarySO : ScriptableObject
    {
        [Header("Weapons")]
        [SerializeField] private AudioClip shot;
        [SerializeField] private AudioClip missileLaunch;
        [SerializeField] private AudioClip missileBlast;

        [Header("Enemies")]
        [SerializeField] private AudioClip eggDrop;
        [SerializeField] private AudioClip chickenHit;
        [SerializeField] private AudioClip chickenDeath;
        [SerializeField] private AudioClip asteroidBreak;

        [Header("Player")]
        [SerializeField] private AudioClip playerHit;

        [Header("Pickups")]
        [SerializeField] private AudioClip pickupFood;
        [SerializeField] private AudioClip pickupGift;

        [Header("Boss and flow")]
        [SerializeField] private AudioClip bossAppear;
        [SerializeField] private AudioClip roundStart;
        [SerializeField] private AudioClip gameOver;
        [SerializeField] private AudioClip victory;

        [Header("UI")]
        [SerializeField] private AudioClip uiClick;

        public AudioClip Shot => shot;
        public AudioClip MissileLaunch => missileLaunch;
        public AudioClip MissileBlast => missileBlast;
        public AudioClip EggDrop => eggDrop;
        public AudioClip ChickenHit => chickenHit;
        public AudioClip ChickenDeath => chickenDeath;
        public AudioClip AsteroidBreak => asteroidBreak;
        public AudioClip PlayerHit => playerHit;
        public AudioClip PickupFood => pickupFood;
        public AudioClip PickupGift => pickupGift;
        public AudioClip BossAppear => bossAppear;
        public AudioClip RoundStart => roundStart;
        public AudioClip GameOver => gameOver;
        public AudioClip Victory => victory;
        public AudioClip UiClick => uiClick;
    }
}
