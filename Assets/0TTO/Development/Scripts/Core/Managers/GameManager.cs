using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Linq;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int Level { get; private set; } = 1;

    [field: SerializeField] public GameState State { get; private set; }
    [field: SerializeField] public int CurrentMoney { get; private set; } = 0;
    [field: SerializeField] public InGameEventChannel InGameEventChannel { get; private set; }
    public int MoneyEarnedInLevel = 0;
    public int Multiplier = 1;

    private IPausable[] m_Pausables;

    private void Start()
    {
        HandleSettings();
        HandleData();
        StartGame();

        Taptic.Heavy();

        StartCoroutine(GetPausables());
    }

    private void HandleData()
    {
        Level = JSONDataManager.Instance.Data.InGameLevel;
        CurrentMoney = JSONDataManager.Instance.Data.TotalMoney;
    }

    public void StartLevel()
    {
        ChangeState(GameState.Playing);
        InGameEventChannel.RaiseLevelStartedEvent();

        Taptic.Light();
    }

    private void StartGame()
    {
        InGameEventChannel.RaiseGameStartedEvent();
        ChangeState(GameState.Started);
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        JSONDataManager.Instance.Data.InGameLevel++;

        if (JSONDataManager.Instance.Data.InGameLevel >= SceneManager.sceneCountInBuildSettings - 1)
        {
            int selectedLevel = Random.Range(2, SceneManager.sceneCountInBuildSettings);
            JSONDataManager.Instance.Data.SceneIndex = selectedLevel;

            SceneManager.LoadScene(selectedLevel);
        }
        else
        {
            JSONDataManager.Instance.Data.SceneIndex++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        JSONDataManager.Instance.SaveData();
    }

    public void EndLevel(bool success = true)
    {
        if (State == GameState.Ended)
            return;

        ChangeState(GameState.Ended);

        if (success)
            InGameEventChannel.RaiseLevelAccomplishedEvent();
        else
            InGameEventChannel.RaiseLevelFailedEvent();
    }

    public void RestartLevel()
    {
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        if (State == GameState.Paused)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Resume();

            ChangeState(GameState.Playing);
        }
        else if (State == GameState.Playing || State == GameState.Started)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Pause();

            ChangeState(GameState.Paused);
        }
    }

    public void ChangeState(GameState state)
    {
        if (State == state) return;

        GameState previousState = State;
        State = state;
        InGameEventChannel.RaiseGameStateChangedEvent(previousState, State);
    }

    public void UpdateMoney(int amount)
    {
        CurrentMoney += amount;
        JSONDataManager.Instance.Data.TotalMoney = CurrentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            MoneyEarnedInLevel += amount;
        }

        InGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    private void OnDisable() => JSONDataManager.Instance.SaveData();

    private void HandleSettings()
    {
        //System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        DOTween.SetTweensCapacity(750, 125);
        Input.multiTouchEnabled = false;
    }

    private IEnumerator GetPausables()
    {
        yield return Utils.GetWaitForSeconds(.1f);

        m_Pausables = FindObjectsOfType<MonoBehaviour>(true).OfType<IPausable>().ToArray();
    }
}

public enum GameState
{
    None,
    Started,
    Playing,
    Paused,
    Ended,
}