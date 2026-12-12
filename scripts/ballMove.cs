using System.Runtime.CompilerServices;
using UnityEngine;

public class ballMove : MonoBehaviour
{
    private float moveX = 10f;
    private float moveY = 0f;
    private float moveZ = 0f;

    public GameObject boundX;
    public GameObject boundNX;
    public GameObject boundY;
    public GameObject boundNY;
    public GameObject boundZ;
    public GameObject boundNZ;

    //player squares
    public GameObject tlP;
    public GameObject tmP;
    public GameObject trP;
    public GameObject mlP;
    public GameObject mP;
    public GameObject mrP;
    public GameObject blP;
    public GameObject bmP;
    public GameObject brP;

    //bot squares
    public GameObject tlB;
    public GameObject tmB;
    public GameObject trB;
    public GameObject mlB;
    public GameObject mB;
    public GameObject mrB;
    public GameObject blB;
    public GameObject bmB;
    public GameObject brB;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveX = 10f;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == boundX)
        {
            moveX = -10f;
        }
        if (other.gameObject == boundNX)
        {
            moveX = 10f;
        }
        if (other.gameObject == boundY)
        {
            moveY = -10f;
        }
        if (other.gameObject == boundNY)
        {
            moveY = 10f;
        }
        if (other.gameObject == boundZ)
        {
            moveZ = -10f;
        }
        if (other.gameObject == boundNZ)
        {
            moveZ = 10f;
        }


        if (other.gameObject == tlP)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = 10f;
        }
        if (other.gameObject == tmP)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = 0f;
        }
        if (other.gameObject == trP)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == mlP)
        {
            moveX = -10f;
            moveY = 0f;
            moveZ = 10f;
        }
        if (other.gameObject == mP)
        {
            moveX = -10f;
            moveY = 0f;
            moveZ = 0f;
        }
        if (other.gameObject == mrP)
        {
            moveX = -10f;
            moveY = 0f;
            moveZ = -10f;
        }
        if (other.gameObject == blP)
        {
            moveX = -10f;
            moveY = -10f;
            moveZ = 10f;
        }
        if (other.gameObject == bmP)
        {
            moveX = -10f;
            moveY = -10f;
            moveZ = 0f;
        }
        if (other.gameObject == brP)
        {
            moveX = -10f;
            moveY = -10f;
            moveZ = 10f;
        }

        //bot ball code
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
        if (other.gameObject == tlB)
        {
            moveX = -10f;
            moveY = 10f;
            moveZ = -10f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(transform.right * moveX * Time.deltaTime);
        transform.Translate(transform.up * moveY * Time.deltaTime);
        transform.Translate(transform.forward * moveZ * Time.deltaTime);
    }
}
