using UnityEngine;

public class CarManager : MonoBehaviour
{

    [SerializeField] private GameObject car;

    [SerializeField] private int spawnTime;
    [SerializeField] private Vector3 spawnPoint;


    private void Start()
    {

    }

    private void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Car"))
        {
            //Instantiate(car, spawnPoint, car.transform.rotation);
        }
    }
}
