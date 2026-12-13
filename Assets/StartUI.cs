using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StartUI : MonoBehaviour
{
    //This is for the main menu
    public void SetScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }
    
    //This is for the menu in game
    //All the menu in game is actually routed through FinishUI instead of the root canvas
    //This is a bad design choice, never ever do this
    [SerializeField] bool IsEndUI;
    private GameObject OutGood;
    public GameObject PauseMenu, GameMenu;

    public void SetCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void ActivateFinish() {
        //hide all other uis
        PauseMenu.SetActive(false);
        GameMenu.SetActive(false);
        //show finish ui
        OutGood.SetActive(true);
        gameObject.GetComponent<AudioSource>().enabled = true;
        Cursor.lockState = CursorLockMode.None;
        GameObject.Find("Main Camera").GetComponent<Movement>().enabled = false;
    }

    public void ActivatePause() {
        GameMenu.SetActive(false);
        PauseMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        GameObject.Find("Main Camera").GetComponent<Movement>().enabled = false;
    }
    void Start()
    {
        if (IsEndUI) {
        OutGood = transform.Find("OutcomeGood").gameObject;
        PauseMenu = GameObject.Find("PauseMenu");
        GameMenu = GameObject.Find("GameMenu");
        OutGood.SetActive(false);
        GameMenu.SetActive(true);
        PauseMenu.SetActive(false);
        }
    }

    void Update()
    {
        //pausing the game, the End UI also handles the pause ui
        if (IsEndUI && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q)))
        {
            ActivatePause();
        }
    }
}
