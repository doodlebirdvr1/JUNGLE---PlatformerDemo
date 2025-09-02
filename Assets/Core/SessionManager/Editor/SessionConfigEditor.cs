using Core.Networking;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Tools.SessionManagement
{
    [CustomEditor(typeof(SessionConfig))]
    public class SessionConfigEditor : Editor
    {
        public const string SESSION_MANUEL = "MANUEL";
        public const string SESSION_ANTHONY = "ANTHONY";
        public const string SESSION_TEVFIK = "TEVFIK";
        public const string SESSION_YOUHANNA = "YOUHANNA";
        public const string SESSION_STEPHAN = "STEPHAN";
        public const string SESSION_JAVIRA = "JAVIRA";

        private const string SESSION_SELECTION_TEXT = "set session to ";
        private const string START_SESSION_TEXT = "Start Session";
        private const string DEVELOPER_ADD_VERSION = "DEV_NO_PLAYER";
     
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            SessionConfig sessionConfig = (SessionConfig)target;

            List<string> devSessions = new List<string>();
            devSessions.Add(SESSION_MANUEL);
            devSessions.Add(SESSION_ANTHONY);
            devSessions.Add(SESSION_TEVFIK);
            devSessions.Add(SESSION_YOUHANNA);
            devSessions.Add(SESSION_STEPHAN);
            devSessions.Add(SESSION_JAVIRA);

            foreach (string sessionName in devSessions)
            {
                if (GUILayout.Button(SESSION_SELECTION_TEXT + sessionName))
                {
                    sessionConfig.isRandomSessionSwitchActive = false;
                    sessionConfig.sessionName = sessionName;
                    sessionConfig.appSettings.AppSettings.AppVersion = DEVELOPER_ADD_VERSION;
                }
            }

            GUILayout.Space(25);

            if (GUILayout.Button(START_SESSION_TEXT))
            {
                if (string.IsNullOrEmpty(sessionConfig.sceneName))
                {
                    EditorSceneManager.OpenScene(EditorSceneManager.GetActiveScene().path);
                }

                EditorApplication.EnterPlaymode();
                FindObjectOfType<BasicConnection>().currSessionName = sessionConfig.sessionName;
            }

        }
    }
}