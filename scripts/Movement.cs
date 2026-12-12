using UnityEngine;

public class Movement : MonoBehaviour
{
    private float speed = 15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.W) && transform.position.y < 18f)
        {
            transform.Translate(transform.up * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S) && transform.position.y > -10.5f)
        {
            transform.Translate(-transform.up * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D) && transform.position.z < 17f)
        {
            transform.Translate(-transform.forward * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A) && transform.position.z > -10.7f)
        {
            transform.Translate(transform.forward * speed * Time.deltaTime);
        }
    }
}
