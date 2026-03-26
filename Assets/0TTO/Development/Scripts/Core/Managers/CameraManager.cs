using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraManager : Singleton<CameraManager>
{
    [SerializeField] private CinemachineVirtualCamera[] m_Cameras;

    private CinemachineVirtualCamera m_Current;

    private void Start()
    {
        SetCurrent(0);
    }

    public void SetCurrent(int index)
    {
        if (m_Current) m_Current.gameObject.SetActive(false);

        m_Current = m_Cameras[index];
        m_Current.gameObject.SetActive(true);
    }
}
