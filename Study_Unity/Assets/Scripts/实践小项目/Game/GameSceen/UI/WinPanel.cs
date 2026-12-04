using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinPanel : BasePanel<WinPanel>
{
    public CustomGUIInput inputinfo;
    public CustomGUIButton btnSure;

    // Start is called before the first frame update
    void Start()
    {
        btnSure.clickEvent += () =>
        {
            //»°œ˚”Œœ∑‘›Õ£
            Time.timeScale = 1;

            GameDataMgr.Instance.AddRankInfo(inputinfo.content.text,
                GamePanel.Instance.nowScore,
                GamePanel.Instance.nowTime
                );
            SceneManager.LoadScene("BeginScenes");
        };

        HideMe();
    }

}
