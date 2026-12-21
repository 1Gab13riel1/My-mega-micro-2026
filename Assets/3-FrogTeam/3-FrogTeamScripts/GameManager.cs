using System;
using System.Collections;
using System.Collections.Generic;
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
        [SerializeField] private Transform plate;
        [SerializeField] private float toppingSpawnDelay = 0.4f; // Delay before spawning the next topping

        private int currentToppingIndex = 0;

        private Transform toppingPrefab;

        private Transform currentTopping = null;
        private Rigidbody2D currentToppingRB = null;
        private bool toppingPlaced = false;

        private Vector2 toppingSpawnPosition = new Vector2(0, 4); // Set the spawn position to the top of the screen

        private float toppingSpeed = 5f; // Set the speed at which the topping moves
        private float toppingMoveDirection = 1f; // Set the initial direction of movement to the right
        private float xlimit = 3f; // Set the limit for how far the topping can move left and right

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SpawnTopping();
        }

        // Update is called once per frame
        void Update()
        {
            /*  Check if there is a current topping has been spawned and is active.
                If there is, move it left and right across the screen until the 
                player presses space to place it. */
            if (currentTopping)
            {
                Debug.Log("New topping spawned");

                float moveAmount = toppingSpeed * Time.deltaTime * toppingMoveDirection;
                currentTopping.position += new Vector3(moveAmount, 0, 0);

                if (Mathf.Abs(currentTopping.position.x) >= xlimit)
                {
                    currentTopping.position = new Vector3(toppingMoveDirection * xlimit, currentTopping.position.y, 0);
                    toppingMoveDirection = -toppingMoveDirection; // Reverse the direction of movement
                }

                if (Input.GetKeyDown(KeyCode.Space) && !toppingPlaced)
                {
                    currentTopping = null;
                    toppingPlaced = true;
                    currentToppingRB.simulated = true;
                    StartCoroutine(DelayedSpawn());
                }
            }
        }

        private IEnumerator DelayedSpawn()
        {
            yield return new WaitForSeconds(toppingSpawnDelay);
            SpawnTopping();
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
                    Debug.Log("All toppings have been placed.");
                    currentToppingIndex = 0; // Reset the index
                    toppingPrefab = bottomBunPrefab; // No more toppings to spawn
                    break;
                    //return; // Exit the method if all toppings have been placed
            }
            
            currentTopping = Instantiate(toppingPrefab, plate.position, Quaternion.identity);
            currentTopping.position = toppingSpawnPosition;
            currentToppingRB = currentTopping.GetComponent<Rigidbody2D>();
            toppingPlaced = false;
            ++currentToppingIndex;
        }
    }
}