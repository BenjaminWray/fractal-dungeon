using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    void OnAnyKey(InputValue inputValue)
    {
        SceneManager.LoadScene("Game");
    }
}
