using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GarageAirController : Singleton<GarageAirController>
{
    [SerializeField] private AirDivisionPartController[] m_AirDivisionPartControllers;

    public AirDivisionPartController GetPart(AirDivisionPartType type)
    {
        AirDivisionPartController airDivisionPartController = default;

        for (int i = 0; i < m_AirDivisionPartControllers.Length; i++)
        {
            if (m_AirDivisionPartControllers[i].Type.Equals(type))
            {
                airDivisionPartController = m_AirDivisionPartControllers[i];
                break;
            }
        }

        return airDivisionPartController;
    }
}
