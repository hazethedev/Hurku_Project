using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "AirDivisionSettings")]
public class AirDivisionSettings : ScriptableObject
{
    public AirDivisionPartType Type;

    [field: SerializeField]
    public string DivisionName { get; private set; }

    [field: SerializeField]
    public int CameraIndex { get; private set; }

    [field: SerializeField]
    public AirDivisionPart[] AirDivisionParts { get; private set; }

    public AirDivisionPart GetAirDivisionPart(int level)
    {
        AirDivisionPart part = default;

        for (int i = 0; i < AirDivisionParts.Length; i++)
        {
            if (AirDivisionParts[i].Level.Equals(level))
            {
                part = AirDivisionParts[i];
                break;
            }
        }

        return part;
    }
}

[System.Serializable]
public class AirDivisionPart
{
    public string Name;
    public int Level;
    public string Tag;
    public AirValueChanger Speed;
    public AirValueChanger Range;
    public float Weight;

}

[System.Serializable]
public class AirValueChanger
{
    public ValueChangePolicy ChangePolicy;
    public float Value;
}

public enum ValueChangePolicy
{
    Assign,
    Add,
    Factor
}
