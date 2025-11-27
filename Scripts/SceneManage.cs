using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManage : MonoBehaviour
{
    [SerializeField] private GameObject panelInfo;
    public void SwitchScene(int num)
    {
        SceneManager.LoadScene(num);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void OpenPanel()
    {
        panelInfo.SetActive(true);
    }
    public void ClosePanel()
    {
        panelInfo.SetActive(false);
    }
}
