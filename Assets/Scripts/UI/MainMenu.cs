using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject creditsUI;
    [SerializeField] private GameObject menuButtons;
    [SerializeField] private GameObject textTransform;
    [SerializeField] private int boundary;
    [SerializeField] private float speed;
    [SerializeField] private PostWwiseEvent postWwiseEvent;
    
    private void Update()
    {
        if (creditsUI.activeInHierarchy)
        {
            if (textTransform.transform.localPosition.y < boundary)
            {
                textTransform.transform.Translate(Vector3.up * (Time.deltaTime * speed), Space.World);
            }
            else
            {
                creditsUI.SetActive(false);
                menuButtons.SetActive(true);
            }
        }
            
    }

    public void StartGame()
    {
        SceneManager.LoadScene("IslandTest");
        postWwiseEvent.PlayOverride("Play_countdown");
    }
    

    public void ExitGame()
    {
        Application.Quit();
    }
    
    public void Credits()
    {
        menuButtons.SetActive(false);
        creditsUI.SetActive(true);
        textTransform.transform.localPosition = new Vector3(0, -450, 0);
    }
    
}