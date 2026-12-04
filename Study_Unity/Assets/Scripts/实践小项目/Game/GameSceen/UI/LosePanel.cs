using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class LosePanel : BasePanel<LosePanel>
{
    public CustomGUIButton BtnOne;
    public CustomGUIButton BtnGoOn;

    // Start is called before the first frame update
    void Start()
    {
        BtnOne.clickEvent += () =>
        {
            Time.timeScale = 1;

            SceneManager.LoadScene("GameScene");
        };

        BtnGoOn.clickEvent += () =>
        {
            Time.timeScale = 1;

            SceneManager.LoadScene("BeginScenes");
        };

        HideMe();

    }
}
