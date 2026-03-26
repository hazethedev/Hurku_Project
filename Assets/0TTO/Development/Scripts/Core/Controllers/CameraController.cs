using System;
using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [Header("Setup")]
    [SerializeField] private Transform m_Target;
    [SerializeField] private Transform m_CameraParent;
    [SerializeField] private Transform m_CameraHolder;
    [SerializeField] private Camera m_Camera;

    public Camera Camera => m_Camera;

    [Header("Settings")]
    [SerializeField, Range(.0f, 100.0f)] private float m_Distance;
    [SerializeField, Range(1.0f, 20.0f)] private float m_LerpTime;
    [SerializeField, Range(1.0f, 20.0f)] private float m_CamHolderLerpTime;

    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    public bool Follow = true;

    private Vector3 _cameraHolderOffset;
    private Vector3 _targetPosition;
    private Vector3 _targetHolderPosition;

    private void Start()
    {
        BuildStruct();
        _cameraHolderOffset = m_CameraHolder.localPosition;
        _targetPosition = m_CameraParent.position;
    }

    //void LateUpdate()
    //{
    //    if (Follow)
    //    {
    //        _targetPosition = _target.position;

    //        _cameraParent.position = Vector3.Lerp(_cameraParent.position, _targetPosition, Time.deltaTime * _lerpTime);
    //        //_cameraHolder.localPosition = Vector3.Lerp(_cameraHolder.localPosition, _targetHolderPosition, Time.deltaTime * camHolderLerpTime);
    //    }
    //}

    public void ChangeCameraHolderPositionY(float height)
    {
        Vector3 holderPos = m_CameraHolder.localPosition;
        holderPos.y += height;
        _targetHolderPosition = holderPos;
    }

    public void ResetCameraHolderPosition()
    {
        _targetHolderPosition = _cameraHolderOffset;
    }

    private void BuildStruct()
    {
        m_Camera = m_Camera != null ? m_Camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        m_CameraHolder = m_CameraHolder == null ? m_Camera.transform.parent : m_CameraHolder;
        m_CameraParent = m_CameraParent == null ? m_CameraHolder.parent : m_CameraParent;
    }
}