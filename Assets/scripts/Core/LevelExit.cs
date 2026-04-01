using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextLevelName = "level1 2";
    [SerializeField] private float delay = 1f; // seconds before loading

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadWithDelay());
        }
    }

    private IEnumerator LoadWithDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(nextLevelName);
    }
}