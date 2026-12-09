using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    GameObject player;

    void Start()
    {
        // 名稱要和 Hierarchy 裡的角色物件名稱一致
        this.player = GameObject.Find("duck_duckling");
    }

    void Update()
    {
        // 只讓相機的 y 跟隨角色，x、z 保持不變
        Vector3 playerPos = this.player.transform.position;
        transform.position = new Vector3(
            transform.position.x, playerPos.y, transform.position.z);
    }
}
