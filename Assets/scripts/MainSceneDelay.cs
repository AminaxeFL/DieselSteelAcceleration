using UnityEngine;
using System.Collections;
using System;
public class MainSceneDelay : MonoBehaviour
{
    private float _posX = 20f;
    private float _posY = 52f;
    private GameObject _player;
    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _player.transform.position = new Vector2(_posX, _posY);
    }
}
