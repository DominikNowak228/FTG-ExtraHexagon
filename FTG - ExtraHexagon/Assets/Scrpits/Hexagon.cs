using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hexagon : MonoBehaviour
{
    [SerializeField] private float _scalingSpeed;
    private Transform _transform;
    private LineRenderer[] _lineRenderers;

    private void Awake()
    {
        _transform = transform;

        _lineRenderers = GetComponentsInChildren<LineRenderer>();
        foreach(var lineRenderer in _lineRenderers)
        {
            lineRenderer.startWidth = 0.5f;
            lineRenderer.endWidth = 0.5f;
        }

        _transform.Rotate(0.0f, 0.0f, Random.Range(0, 6) * 60.0f, Space.Self);
    }

    private void Update()
    {
        Shrink();
    }

    private void Shrink()
    {
        _scalingSpeed += Time.deltaTime;

        _transform.localScale = Vector3.Lerp(_transform.localScale, Vector3.zero, _scalingSpeed * Time.deltaTime);

        if (_transform.localScale.x <= 0.01f)
            Destroy(gameObject);
    }
}
