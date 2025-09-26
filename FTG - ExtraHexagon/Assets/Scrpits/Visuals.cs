using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visuals : MonoBehaviour
{
    [SerializeField] private List<Color> _bgColors;
    private Camera _camera;
    private Color _targetColor;
    private GameObject _gameConatiner;
    private GameObject _centerPoint;
    private AudioManager _audioManager;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _targetColor = _camera.backgroundColor;
        _gameConatiner = GameObject.Find("Game Container");
        _audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        _centerPoint = GameObject.Find("Center Point");
    }

    private void Update()
    {
        ChangeBackgroundColor();
        RotateGameContainer();
        PulsateCenterPoint();
    }

    private void ChangeBackgroundColor()
    {
        if(_camera.backgroundColor == _targetColor)
        {
            _targetColor = _bgColors[0];
            _bgColors.Remove(_targetColor);
            _bgColors.Add(_targetColor);
        }

        _camera.backgroundColor = Color.Lerp(_camera.backgroundColor, _targetColor, Time.deltaTime * 2);
    }

    private void RotateGameContainer()
    {
        _gameConatiner.transform.RotateAround(Vector3.zero, Vector3.forward, Time.deltaTime * 50f);
    }

    private void PulsateCenterPoint()
    {
        float currentValume = _audioManager.GetVolume() * 10;

        _centerPoint.transform.localScale = new Vector3(5+currentValume, 5+currentValume, 1);
    }
}
