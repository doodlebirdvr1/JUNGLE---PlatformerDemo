using PlayerServices;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Maintenance
{
    public class VersionManager : MonoBehaviour
    {
        private const string VERSION_ID = "version";
        public delegate void StateChangeHandler(VersionState state, string message);

        public StateChangeHandler OnVersionConfirmed;
        public StateChangeHandler OnVersionDeclined;
        public string message { get; private set; } = string.Empty;
        public VersionState state { get; private set; } = VersionState.Pending;
        [Space(20)]
        [TextArea]
        [SerializeField]
        private string _networkIssueMessage = string.Empty;

        public void Start()
        {
            if (GameServiceManager.TryGetService(out PlayfabService service, OnServiceFound))
            {
                OnServiceFound(service);
            }
        }

        private void OnServiceFound(IService service)
        {
            if (service is PlayfabService playfabService)
            {
                playfabService.ClientGetTitleData<VersionData>(VERSION_ID, OnSuccess, OnFailure);
            }
        }

        private void OnSuccess(VersionData data)
        {
            if (data.versions.Contains(Application.version))
            {
                state = VersionState.Confirmed;
                OnVersionConfirmed?.Invoke(state, string.Empty);
            }
            else
            {
                Debug.Log($"failred with message: {data.maintenanceMessage}");
                message = data.maintenanceMessage;
                state = VersionState.Declined;
                OnVersionDeclined?.Invoke(state, data.maintenanceMessage);
            }

        }

        private void OnFailure(VersionData data)
        {
            state = VersionState.Unknown;
            message = _networkIssueMessage;
            OnVersionDeclined?.Invoke(state, data.maintenanceMessage);
        }
    }
}