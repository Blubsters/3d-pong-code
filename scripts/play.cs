using UnityEngine;
using UnityEngine.SceneManagement;

public class play : MonoBehaviour
{
    public void MyOtherMethod()
    {
        SceneManager.LoadScene("gameScene");
    }
}
