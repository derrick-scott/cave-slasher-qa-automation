using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;


public class LevelManager : MonoBehaviour
{
	public string sceneToLoad = "Game";
	public string restartLevel = "Game";

	[SerializeField] private GameObject firstSelectedButton;
    
    void Start()
    {
        // Set the first button as selected when menu opens
        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }

	public void LoadGame ()
	{
		Time.timeScale = 1;
		SceneManager.LoadScene(sceneToLoad);
	}

	public void RestartGame ()
	{
		SceneManager.LoadScene(restartLevel);
		Time.timeScale = 1;
	}

	public void QuitGame()
    {
        Application.Quit(); // Quit the application
    }
}
