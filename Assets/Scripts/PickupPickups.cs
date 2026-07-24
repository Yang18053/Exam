using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PickupPickups : MonoBehaviour
{
    public List<GameObject> candies;
    private GameObject _candy;
    public List<GameObject> inventory;
    public GameObject WonGame;
    public GameObject Panel;
    public GameObject Enemy;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    //add pickup to pickupable list if not on it
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pickup") && !candies.Contains(other.gameObject))
        {
            candies.Add(other.gameObject);
        }
    }

    //remove pickups from pickupable list if on it
    public void OnTriggerExit(Collider other)
    {
        if(candies.Contains(other.gameObject))
            candies.Remove(other.gameObject);
    }

    //pick up first thing from pickupable list
    public void Pickup(InputAction.CallbackContext context)
    {
        if (!context.started || candies.Count==0) return;
        inventory.Add(candies[0]);
        candies[0].SetActive(false);
        candies.Remove(candies[0]);
    }
    
    //drop first thing from pickupable list
    public void Drop(InputAction.CallbackContext context)
    {
        if (!context.started || inventory.Count==0) return;
        //drops all candies
        while(inventory.Count>0)
        {
            var candy = inventory[0];
            candy.transform.position = transform.position;
            candy.SetActive(true);
            inventory.Remove(inventory[0]);
        }
        if(GameObject.FindGameObjectsWithTag("Pickup").Length == 0)
        {
            WonGame.SetActive(true);
            Panel.SetActive(true);
            Enemy.SetActive(false);
        }
    }

}
