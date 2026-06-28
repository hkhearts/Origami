using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrap : MonoBehaviour
{
    // Update is called once per frame
    public void changeScene(){
        SceneManager.LoadScene(1);
    }
    public void quitScene(){
        Application.Quit();
    }
}
