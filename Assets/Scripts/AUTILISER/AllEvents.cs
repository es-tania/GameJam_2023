using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SDD.Events;

#region GameManager Events
public class GameMenuEvent : SDD.Events.Event
{
}
public class GamePlayEvent : SDD.Events.Event
{
}
public class GamePauseEvent : SDD.Events.Event
{
}
public class GameResumeEvent : SDD.Events.Event
{
}
public class GameOverEvent : SDD.Events.Event
{
}
public class GameVictoryEvent : SDD.Events.Event
{
}
public class GameStatisticsChangedEvent : SDD.Events.Event
{
	public float eBestScore { get; set; }
	public float eScore { get; set; }
	public int health { get; set; }
}

public class GameSpeedChanged : SDD.Events.Event
{
	public double speed { get; set; }
}
#endregion

#region MenuManager Events
public class EscapeButtonClickedEvent : SDD.Events.Event
{
}
public class PlayButtonClickedEvent : SDD.Events.Event
{
}
public class ResumeButtonClickedEvent : SDD.Events.Event
{
}
public class MainMenuButtonClickedEvent : SDD.Events.Event
{
}
public class NextLevelButtonClickedEvent : SDD.Events.Event
{
}
#endregion

#region Enemy Event
/*public class EnemyHasBeenDestroyedEvent : SDD.Events.Event
{
	public Enemy eEnemy;
	public bool eDestroyedByPlayer;
}
#endregion

#region Bomb Events
class BombHasBeenDestroyedEvent: SDD.Events.Event
{
	public Bomb eBomb;
	public bool eDestroyedByPlayer;
}
class AllBombsHaveBeenDestroyedEvent : SDD.Events.Event
{
}*/
#endregion

#region Score Event
public class ScoreItemEvent : SDD.Events.Event
{
	public int eScore;
}
#endregion

#region Game Manager Additional Event
public class AskToGoToNextLevelEvent : SDD.Events.Event
{
}
public class GoToNextLevelEvent : SDD.Events.Event
{
}
#endregion

#region Level Events
public class AllEnemiesOfLevelHaveBeenDestroyedEvent : SDD.Events.Event
{
}
public class BombPointsForPowerCoinsChangedEvent : SDD.Events.Event
{
	public float ePoints { get; set; }
}
#endregion

#region LevelsManager Events
/*public class LevelHasBeenInstantiatedEvent : SDD.Events.Event
{
	public Level eLevel;
}*/
#endregion

#region Player
public class PlayerHasBeenHitEvent : SDD.Events.Event
{
	public int life { get; set; }
}
#endregion
#region PowerCoin
public class PowerCoinHasBeenHitEvent : SDD.Events.Event
{
}
#endregion
