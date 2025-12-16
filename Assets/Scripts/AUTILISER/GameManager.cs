using System.Collections;
using UnityEngine;
using SDD.Events;

public enum GameState { gameMenu, gamePlay,gameNextLevel,gamePause,gameOver,gameVictory}

public class GameManager : Manager<GameManager> {
    [SerializeField] int score;
    [SerializeField] double speed;

    #region Time
    void SetTimeScale(float newTimeScale)
	{
		Time.timeScale = newTimeScale;
	}
    #endregion

    private void FixedUpdate()
    {
        IncrementScore(Time.fixedDeltaTime * score);
    }

    #region Game State
    private GameState m_GameState;
	public bool IsPlaying { get { return m_GameState == GameState.gamePlay; } }
	#endregion

	//LIVES
	#region Lives
	[Header("GameManager")]
	#endregion

	#region Score
	private float m_Score;
	public float Score {
		get { return m_Score; }
		set
		{
			m_Score = value;
			BestScore = Mathf.Max(BestScore, value);
		}
	}

	public float BestScore
	{
		get
		{
			return PlayerPrefs.GetFloat("BEST_SCORE", 0);
		}
		set
		{
			PlayerPrefs.SetFloat("BEST_SCORE", value);
		}
	}

	void IncrementScore(float increment)
	{
		SetScore(m_Score + increment);
	}

	void SetScore(float score)
	{
		Score = score;
		EventManager.Instance.Raise(new GameStatisticsChangedEvent() { eBestScore = (int)BestScore,eScore =(int)m_Score });
        EventManager.Instance.Raise(new GameSpeedChanged() { speed = speed + (score * 0.01) });
    }
	#endregion

	#region Events' subscription
	public override void SubscribeEvents()
	{
		base.SubscribeEvents();

		//MainMenuManager
		EventManager.Instance.AddListener<PlayButtonClickedEvent>(PlayButtonClicked);
        EventManager.Instance.AddListener<EscapeButtonClickedEvent>(EscapeButtonClicked);
        EventManager.Instance.AddListener<ResumeButtonClickedEvent>(ResumeButtonClicked);
        EventManager.Instance.AddListener<MainMenuButtonClickedEvent>(MainMenuButtonClicked);
    }

	public override void UnsubscribeEvents()
	{
		base.UnsubscribeEvents();
        EventManager.Instance.RemoveListener<PlayButtonClickedEvent>(PlayButtonClicked);
        EventManager.Instance.RemoveListener<EscapeButtonClickedEvent>(EscapeButtonClicked);
        EventManager.Instance.RemoveListener<ResumeButtonClickedEvent>(ResumeButtonClicked);
        EventManager.Instance.RemoveListener<MainMenuButtonClickedEvent>(MainMenuButtonClicked);
    }
	#endregion

	#region Manager implementation
	protected override IEnumerator InitCoroutine()
	{
		Menu();
		EventManager.Instance.Raise(new GameStatisticsChangedEvent() { eBestScore = BestScore, eScore = 0});
		yield break;
	}
	#endregion

	#region Game flow & Gameplay
	//Game initialization
	void InitNewGame()
	{
		SetScore(0);
        SetTimeScale(1);
        m_GameState = GameState.gamePlay; // le game state sera set à play après que le level est instantié
		EventManager.Instance.Raise(new GoToNextLevelEvent());
	}
    #endregion

    #region Callbacks to events issued by LevelManager

        #region Callbacks to events issued by Score items
        private void ScoreHasBeenGained(ScoreItemEvent e)
        {
            IncrementScore(e.eScore);
        }
        #endregion

        #region Callbacks to Events issued by MenuManager
        private void MainMenuButtonClicked(MainMenuButtonClickedEvent e)
        {
            Menu();
        }

        private void PlayButtonClicked(PlayButtonClickedEvent e)
        {
            Play();
        }

        private void ResumeButtonClicked(ResumeButtonClickedEvent e)
        {
            Resume();
        }

        private void EscapeButtonClicked(EscapeButtonClickedEvent e)
        {
            if(IsPlaying)
                Pause();
        }
        #endregion

        #region GameState methods
        private void Menu()
        {
            SetTimeScale(0);
            m_GameState = GameState.gameMenu;
            MusicLoopsManager.Instance.PlayMusic(Constants.MENU_MUSIC);
            EventManager.Instance.Raise(new GameMenuEvent());
        }

        private void Play()
        {
            m_GameState = GameState.gamePlay;
            MusicLoopsManager.Instance.PlayMusic(Constants.GAMEPLAY_MUSIC);
            EventManager.Instance.Raise(new GamePlayEvent());
            InitNewGame();
        }

        private void Pause()
        {
            SetTimeScale(0.4f);
            m_GameState = GameState.gamePause;
            EventManager.Instance.Raise(new GamePauseEvent());
        }

        private void Resume()
        {
            SetTimeScale(1);
            m_GameState = GameState.gamePlay;
            EventManager.Instance.Raise(new GameResumeEvent());
        }

        private void Over()
        {
            SetTimeScale(0);
            m_GameState = GameState.gameOver;
            SfxManager.Instance.PlaySfx(Constants.GAMEOVER_SFX);
            EventManager.Instance.Raise(new GameOverEvent());
        }
    #endregion
    #endregion
}