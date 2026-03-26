using OTTO.UI.SelectionSystem;

public class AirDivisionUIManager : SelectionManagerBase<AirDivisionUI>
{
    private void Start()
    {
        SetSelectableCurrent(m_Selectables[0]);
    }

    protected override void OnSelectableSelected(AirDivisionUI airDivisionUI)
    {
        CameraManager.Instance.SetCurrent(airDivisionUI.AirDivisionSettings.CameraIndex);
        ObjectRotator.Instance.RotateToInitOrientation();

        GarageAirController.Instance.GetPart(airDivisionUI.AirDivisionSettings.Type).Enter();
    }

    protected override void OnUnselected(AirDivisionUI airDivisionUI)
    {
        if (CurrentSelected == null)
        {
            CameraManager.Instance.SetCurrent(0);
            ObjectRotator.Instance.RotateToInitOrientation();
        }

        GarageAirController.Instance.GetPart(airDivisionUI.AirDivisionSettings.Type).Exit();
    }

    public void MakeUnselect() => Unselect();
}
