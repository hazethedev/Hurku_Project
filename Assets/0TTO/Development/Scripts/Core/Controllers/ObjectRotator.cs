using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ObjectRotator : Singleton<ObjectRotator>
{
    public float rotationSpeed = 50f;
    public bool IsActive = true;
    private Quaternion m_DefaultOrientation;

    private void Start()
    {
        m_DefaultOrientation = transform.rotation;
    }

    private void Update()
    {
        if (IsActive)
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                float touchDeltaX = touch.deltaPosition.x;
                transform.Rotate(0f, -touchDeltaX * rotationSpeed * Time.deltaTime, 0);
            }
        }
    }

    public void RotateToInitOrientation()
    {
        IsActive = false;

        transform.DORotateQuaternion(m_DefaultOrientation, .25f)
            .OnKill(() => IsActive = true);
    }
}
