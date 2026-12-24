using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TEAM_FROG{
    public class GameManager : MonoBehaviour
    {
        
        [SerializeField] private Transform bottomBunPrefab;
        [SerializeField] private Transform  meatPrefab;
        [SerializeField] private Transform cheesePrefab;
        [SerializeField] private Transform tomatoPrefab;
        [SerializeField] private Transform lettucePrefab;
        [SerializeField] private Transform topBunPrefab;
        [SerializeField] private GameObject plate;
        [SerializeField] private float toppingSpawnDelay = 0.4f; // Delay before spawning the next topping
        [SerializeField] private float toppingHeight = 5.21f; // Height at which the toppings should be placed on the plate
        [SerializeField] private Camera mainCamera;
        [SerializeField] private AudioClip missAudio;
        [SerializeField] private AudioClip landPlateAudio;
        [SerializeField] private AudioClip stackAudio;
        [SerializeField] private float easyToppingSpeed = 18f;
        [SerializeField] private float hardToppingSpeed = 21f;
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField, Range(0f,1f)] private float musicVolume = 0.4f;
        [SerializeField, Min(0f)] private float xlimit = 6.5f; // Set the limit for how far the topping can move left and right
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private float feedbackDuration = 0.8f;

        private Coroutine feedbackRoutine;
        private AudioSource musicSource;
        private IMinigamesManager minigames;
        private AudioSource audioSource;

        [SerializeField] private float servingDelay = 1f; // Delay before serving the burger
        private Rigidbody2D plateRB;
        private bool isServing = false;
        private readonly List<Transform> placedToppings = new List<Transform>();

        private int currentToppingIndex = 0;

        private Transform toppingPrefab;

        private Transform currentTopping = null;
        private Rigidbody2D currentToppingRB = null;
        private bool toppingPlaced = false;

        private Vector2 toppingSpawnPosition; // Set the spawn position to the top of the screen

        private float toppingSpeed = 18f; // Set the speed at which the topping moves
        private float rightMoveSpeed = 5f; // Set the speed at which the old plate moves to the right
        private float toppingMoveDirection = 1f; // Set the initial direction of movement to the right

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            toppingSpawnPosition = new Vector2(0, toppingHeight);
            plateRB = plate.GetComponent<Rigidbody2D>();
            SpawnTopping();

            StartCoroutine(ConnectServices());

            minigames = FindService<IMinigamesManager>();
            SetUpAudio(FindService<IMinigameAudioManager>());
            ApplyDifficulty();
        }

        private IEnumerator ConnectServices()
        {
            const float timeout = 2f;
            float deadline = Time.unscaledDeltaTime + timeout;
            IMinigameAudioManager audioManager = null;

            while(true)
            {
                minigames ??= FindService<IMinigamesManager>();
                audioManager ??= FindService<IMinigameAudioManager>();

                bool foundBoth = minigames != null && audioManager != null;
                if(foundBoth || Time.unscaledDeltaTime >= deadline) break;

                yield return null;
            }

            ApplyDifficulty();
            SetUpAudio(audioManager);
        }

        private T FindService<T>() where T : class
        {
            return FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                .OfType<T>()
                .FirstOrDefault();
        }

        private void SetUpAudio(IMinigameAudioManager audioManager)
        {
            if (audioManager == null) return;
            audioSource = audioManager.CreateAudioSource();
            musicSource = audioManager.CreateAudioSource();
            PlayMusic();
        }

        private void PlayMusic()
        {
            if(musicSource == null || backgroundMusic == null) return;
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();           
        }

        private void OnDestroy()
        {
            if (musicSource != null) musicSource.Stop();
        }

        private void PlaySound(AudioClip clip)
        {
            if (audioSource == null || clip == null) return;
            audioSource.PlayOneShot(clip);
        }

        private void ApplyDifficulty()
        {
            if (minigames == null) return;
            float difficulty = minigames.GetCurrentMinigameDifficulty();
            toppingSpeed = Mathf.Lerp(easyToppingSpeed, hardToppingSpeed, difficulty);
        }

        // Update is called once per frame
        void Update()
        {
            /*  Check if there is a current topping has been spawned and is active.
                If there is, move it left and right across the screen until the 
                player presses space to place it. */
            if (currentTopping)
            {

                float moveAmount = toppingSpeed * Time.deltaTime * toppingMoveDirection;
                currentTopping.position += moveAmount * Vector3.right;

                if (Mathf.Abs(currentTopping.position.x) >= xlimit)
                {
                    currentTopping.position = new Vector3(toppingMoveDirection * xlimit, currentTopping.position.y, 0);
                    toppingMoveDirection = -toppingMoveDirection; // Reverse the direction of movement
                }

                if (Input.GetKeyDown(KeyCode.S) && !toppingPlaced)
                {
                    Transform dropped = currentTopping;
                    currentTopping = null;
                    toppingPlaced = true;
                    currentToppingRB.simulated = true;
                    StartCoroutine(ResolveDrop(dropped));
                }
            }
        }

        void FixedUpdate()
        {
            if (!isServing) return;

            MovePlate();
            if (isPastRightEdge()) FinishMinigame();
        }

        private IEnumerator ServeBurger()
        {
            yield return new WaitForSeconds(servingDelay);
            AttachToppingsToPlate();
            isServing = true;
        }

        private void AttachToppingsToPlate()
        {
            foreach (Transform topping in placedToppings)
            {
                topping.GetComponent<Rigidbody2D>().simulated = false; // Disable physics simulation for the topping
                topping.SetParent(plate.transform);
            }
            placedToppings.Clear(); // Clear the list of placed toppings after attaching them to the plate
        }

        private void MovePlate()
        {
            Vector2 step = Vector2.right * rightMoveSpeed * Time.fixedDeltaTime;
            plateRB.MovePosition(plateRB.position + step);
        }

        private bool isPastRightEdge()
        {
            float screenRight = mainCamera.ScreenToWorldPoint(new Vector3(1f, 0.5f, 0)).x;

            bool isPastRight = true;

            foreach (SpriteRenderer part in plate.GetComponentsInChildren<SpriteRenderer>())
            {
                if(part.bounds.min.x <= screenRight)
                {
                    isPastRight = false;
                    break;
                }
            }

            return isPastRight;
        }

        private void FinishMinigame()
        {
            isServing = false;
            minigames?.EndCurrentMinigame(0.5f);
        }

        private IEnumerator ResolveDrop(Transform dropped)
        {
            Topping topping = dropped.GetComponent<Topping>();

            yield return new WaitUntil(() => topping.HasLanded || topping.HasMissed);

            if(!topping.HasMissed)
                yield return new WaitForSeconds(toppingSpawnDelay);

            if(topping.HasMissed)
            {
                PlaySound(missAudio);
                ShowFeedback("NAY!!");
                Destroy(dropped.gameObject);

                if(currentToppingIndex > 0)
                    --currentToppingIndex;
                else
                    currentToppingIndex = 0;
            }
            else
            {
                if(topping.HasHitStack)
                    PlaySound(stackAudio);
                else
                    PlaySound(landPlateAudio);

                ShowFeedback("YAY!!");

                placedToppings.Add(dropped);
            }

            SpawnTopping();
        }

        private void ShowFeedback(string message)
        {
            if(feedbackText == null) return;
            if(feedbackRoutine != null) StopCoroutine(feedbackRoutine);
            feedbackRoutine = StartCoroutine(FeedbackRoutine(message));
        }

        private IEnumerator FeedbackRoutine(string message)
        {
            feedbackText.text = message;
            yield return new WaitForSeconds(feedbackDuration);
            feedbackText.text = "";
        }

        void SpawnTopping()
        {
            switch (currentToppingIndex)
            {
                case 0:
                    toppingPrefab = bottomBunPrefab;
                    break;
                case 1:
                    toppingPrefab = meatPrefab;
                    break;
                case 2:
                    toppingPrefab = cheesePrefab;
                    break;
                case 3:
                    toppingPrefab = tomatoPrefab;
                    break;
                case 4:
                    toppingPrefab = lettucePrefab;
                    break;
                case 5:
                    toppingPrefab = topBunPrefab;
                    break;
                default:
                minigames?.DeclareCurrentMinigameWon();
                    currentToppingIndex = 0; // Reset the index to 0 to start over
                    StartCoroutine(ServeBurger()); // Start the coroutine to spawn the next topping after a delay
                    return; // Exit the method if all toppings have been placed
            }
            
            currentTopping = Instantiate(toppingPrefab, plate.transform.position, Quaternion.identity);
            currentTopping.position = toppingSpawnPosition;
            currentToppingRB = currentTopping.GetComponent<Rigidbody2D>();
            toppingPlaced = false;
            ++currentToppingIndex;
        }


    }

}