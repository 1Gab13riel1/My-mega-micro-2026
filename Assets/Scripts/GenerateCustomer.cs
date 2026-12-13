using System.Collections.Generic;
using UnityEngine;

public class GenerateCustomer : MonoBehaviour
{
    private static GenerateCustomer _instance;
    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else
        {
            Destroy(gameObject);
        }
    }

    private readonly Queue<Customer> _customers = new();

    //customization
    [Header("Character Creation Settings")]
    [SerializeField] private List<Sprite> bodySprites;
    [SerializeField] private List<Sprite> faceSprites;
    [SerializeField] private GameObject foodPrefab;
        
    private Customer GenerateOneCustomer(int numberFoodRequested)
    {
            
        var foodList = new List<GameObject>();
        for (var i = 0; i < numberFoodRequested; i++)
        {
            var newFood = Instantiate(foodPrefab);
            foodList.Add(newFood);
            // do something with the food idk man
        }
            
        var customer = new Customer
        {
            BodySprite = bodySprites[Random.Range(0, bodySprites.Count)],
            FaceSprite = faceSprites[Random.Range(0, faceSprites.Count)],
            FoodList = foodList,
        };
        _customers.Enqueue(customer);
        return customer;
    }


}