using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexagonSpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> _hexagons;
    [SerializeField] private float _delayTime;
    [SerializeField] private float _spawnTime;
    private GameObject _gameContainer;


    private void Awake()
    {
        _gameContainer = GameObject.Find("Game Container");
    }

    private void OnEnable()
    {
        InvokeRepeating(nameof(SpawnHexagon), _delayTime, _spawnTime);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void SpawnHexagon()
    {
        Instantiate(_hexagons[UnityEngine.Random.RandomRange(0,_hexagons.Count)], Vector3.zero, Quaternion.identity, _gameContainer.transform);
    }
}
