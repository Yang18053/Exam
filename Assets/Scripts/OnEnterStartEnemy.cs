using System;
using Unity.AI.Navigation;
using UnityEngine;

public class OnEnterStartEnemy : MonoBehaviour
{
    public GameObject coffin;
    public ParticleSystem ps;
    public GameObject enemy;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        coffin.SetActive(false);
        ps.Play();
        enemy.SetActive(true);
        GetComponent<Collider>().enabled = false;
    }
}
