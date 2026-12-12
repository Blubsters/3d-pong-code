using UnityEngine;

public class botMove : MonoBehaviour
{
    public GameObject ball;
    public GameObject paddle;
    private float speed = 10f;
    private float ballcoordZ;
    private float ballcoordY;
    private float coordZ;
    private float coordY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ballcoordZ = ball.transform.position.z;
        ballcoordY = ball.transform.position.y;

        coordZ = paddle.transform.position.z;
        coordY = paddle.transform.position.y;

        if (coordZ > ballcoordZ)
        {
            transform.Translate(transform.forward * speed * Time.deltaTime);
        }
        if (coordZ < ballcoordZ)
        {
            transform.Translate(-transform.forward * speed * Time.deltaTime);
        }
        if (coordY > ballcoordY)
        {
            transform.Translate(-transform.up * speed * Time.deltaTime);
        }
        if (coordY < ballcoordY)
        {
            transform.Translate(-transform.up * speed * Time.deltaTime);
        }
    }
}
