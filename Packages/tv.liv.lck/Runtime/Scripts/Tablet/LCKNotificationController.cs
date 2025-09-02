using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Liv.Lck.Recorder;
using Liv.Lck.Settings;
using UnityEngine;

namespace Liv.Lck.Tablet
{
    public class LCKNotificationController : MonoBehaviour
    {
        [SerializeField]
        private GameObject _notification;

        [SerializeField]
        private GameObject _questMessage;

        [SerializeField]
        private GameObject _pcMessage;

        [SerializeField]
        private float _notificationShowDuration = 4f;

        private LckService _lckService;

        [SerializeField]
        private List<GameObject> _hiddenDuringNotification = new List<GameObject>();
        private bool _hiddenObjectsState = true;

        private void Start()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            _questMessage.SetActive(true);
            _pcMessage.SetActive(false);
#else
            _questMessage.SetActive(false);
            _pcMessage.SetActive(true);
#endif
        }

        private void OnEnable()
        {
            _notification.SetActive(false);

            var getService = LckService.GetService();

            if (!getService.Success)
            {
                Debug.LogWarning("Could not get LCK Service" + getService.Error);
                return;
            }

            _lckService = LckService.GetService().Result;

            _lckService.OnRecordingStarted += OnRecordingStarted;
            _lckService.OnRecordingSaved += OnRecordingSaved;
        }

        private void OnDisable()
        {
            _lckService.OnRecordingStarted -= OnRecordingStarted;
            _lckService.OnRecordingSaved -= OnRecordingSaved;
            
            // Hide notification and re-show hidden objects if disabled mid-notification
            if (_hiddenObjectsState == false)
            {
                _notification.SetActive(false);
                SetHiddenObjectsState(true);
            }
        }

        private void OnRecordingStarted(LckResult result)
        {
            _notification.SetActive(false);
            StopAllCoroutines();
            if (_hiddenObjectsState == false)
            {
                SetHiddenObjectsState(true);
            }
        }

        private void OnRecordingSaved(LckResult<RecordingData> result)
        {
            if (!result.Success)
            {
                Debug.LogWarning(
                    "Failed to create notification. Error: "
                        + result.Error
                        + " Message: "
                        + result.Message
                );
                return;
            }

            StartCoroutine(NotificationTimer());
        }    

        private IEnumerator NotificationTimer()
        {
            SetHiddenObjectsState(false);
            _notification.SetActive(true);
            yield return new WaitForSeconds(_notificationShowDuration);
            _notification.SetActive(false);
            SetHiddenObjectsState(true);
        }

        private void SetHiddenObjectsState(bool state)
        {
            _hiddenObjectsState = state;

            foreach (GameObject gameObj in _hiddenDuringNotification)
            {
                gameObj.SetActive(state);
            }
        }

        // Working implementation for opening the PC videos folder if ever needed
        //public void OpenPCVideosFolder()
        //{
        //#if UNITY_ANDROID && !UNITY_EDITOR
        //    return;
        //#endif
        //    Application.OpenURL(
        //        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
        //        LckSettings.Instance.RecordingAlbumName));
        //}
    }
}
