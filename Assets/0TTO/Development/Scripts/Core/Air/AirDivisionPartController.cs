using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirDivisionPartController : MonoBehaviour
{
    public AirDivisionPartType Type;
    public AirDivisionPartModelController CurrentModel;

    public void Enter()
    {
        if (TryGetComponent(out Outline outline)) outline.enabled = true;
    }

    public void Exit()
    {
        if (TryGetComponent(out Outline outline)) outline.enabled = false;
    }
}
