using UnityEngine;

public class CarBehaviour : MonoBehaviour
{

    [Header("Car settings")]
    [SerializeField] private float moveSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Translate(this.transform.forward * moveSpeed * Time.deltaTime, Space.World);    
    }

    private void OnTriggerEnter()
    {
        
    }
}
