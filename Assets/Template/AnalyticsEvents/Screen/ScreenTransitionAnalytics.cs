using System;
using System.Collections.Generic;
using Nimlok.DataCapture;
using Nimlok.Screens;
using UnityEngine;
using Nimlok.Analytics;

namespace Nimlok.Template.Analytics
{
    [RequireComponent(typeof(TransitionableScreen))]
    public class ScreenTransitionAnalytics : MonoBehaviour
    {
        [SerializeField] private bool log;
        
        private TransitionableScreen transitionableScreen;
        private ScreenData screenData;

        private bool EventsAdded;
           
#if !UNITY_EDITOR
        private void OnEnable()
        {
            if (EventsAdded)
                return;

            EventsAdded = true;
            transitionableScreen = GetComponent<TransitionableScreen>();
            transitionableScreen.TransitionEvents.onTransitionInStarted.AddListener(StartTransition);
            transitionableScreen.TransitionEvents.onTransitionOutComplete.AddListener(OnExitTransition);
        }
        
        #endif

        private void StartTransition()
        {
            screenData = new ScreenData()
            {
                screenName = transitionableScreen.name,
                timeEntered = DateTime.UtcNow,
            };
        }

        private void OnExitTransition()
        {
            screenData.timeExited = DateTime.UtcNow;
            screenData.CalculateTimeOnScreen();

           List<int> userID = new List<int>();
           if (PlayerManager.instance.CurrentPlayers != null && PlayerManager.instance.CurrentPlayers.Count > 0)
           {
               foreach (var playerData in PlayerManager.instance.CurrentPlayers)
               { 
                   userID.Add(playerData.UserID);   
               }
           }

           if (userID.Count <= 0)
           {
               SendAnalytics(0);
               return;
           }
           
           foreach (var id in userID)
           {
               SendAnalytics(id);
           }
        }

        private void SendAnalytics(int userID)
        {
            var analyticsData = new AnalyticsData(AuthenticationManager.instance.ProjectID, userID,nameof(AnalyticsType.screen),  screenData);
            AnalyticsWebrequest.SendAnalytics(analyticsData, log);
        }
    }
}

