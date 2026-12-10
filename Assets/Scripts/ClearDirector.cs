//clearScene

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; //LoadScene()

public class ClearDirector : MonoBehaviour
{
    void Update()
    {
        // 點一下畫面（滑鼠左鍵 / 手機觸控）就回到遊戲場景
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
