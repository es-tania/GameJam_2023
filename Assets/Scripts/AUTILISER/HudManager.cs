using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SDD.Events;

public class HudManager : Manager<HudManager> {

	[Header("HudManager")]
	#region Labels & Values
	[Header("Texts")]
	[SerializeField] private Text m_TxtBestScore;
	[SerializeField] private Text m_TxtScore;
    [SerializeField] public Slider slider;
    #endregion

    #region Manager implementation
    protected override IEnumerator InitCoroutine()
	{
		yield break;
	}
	#endregion

	#region Events subscription
	public override void SubscribeEvents()
	{
		base.SubscribeEvents();
        EventManager.Instance.AddListener<PlayerHasBeenHitEvent>(PlayerHit);
    }
	public override void UnsubscribeEvents()
	{
		base.UnsubscribeEvents();
        EventManager.Instance.RemoveListener<PlayerHasBeenHitEvent>(PlayerHit);
    }
	#endregion

	#region Callbacks to GameManager events
	protected override void GameStatisticsChanged(GameStatisticsChangedEvent e)
	{
		m_TxtBestScore.text = e.eBestScore.ToString();
		m_TxtScore.text = e.eScore.ToString();
	}

    protected void PlayerHit(PlayerHasBeenHitEvent e)
    {
        if (slider != null)
        {
            slider.value = e.life;
        }
    }
    #endregion
}
