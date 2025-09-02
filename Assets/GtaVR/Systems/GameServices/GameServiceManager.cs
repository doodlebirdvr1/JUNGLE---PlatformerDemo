using System;
using System.Collections.Generic;
using UnityEngine;

public class GameServiceManager
{
    [SerializeField]
    private static Dictionary<Type, IService> _services = new();
    private static Dictionary<Type, ServiceRegistrationHandler> _callbackHandler = new Dictionary<Type, ServiceRegistrationHandler>();

    public delegate void ServiceRegistrationHandler(IService service);
    public static GameServiceState gameServiceState = new GameServiceState();

    public static void RegisterService<T>(T service) where T : IService
    {
        Type type = typeof(T);

        if (service == null)
        {
            Debug.LogError($"Attempted to register null service of type {type.Name}");
            return;
        }

        _services[type] = service;
        
        Debug.Log($"Registered service: {type.Name}");

        if (_callbackHandler.TryGetValue(type, out ServiceRegistrationHandler callback))
        {
            callback?.Invoke(service);
            callback = null;
            _callbackHandler.Remove(type);
        }

    }

    public static void UnregisterService<T>(T service) where T : IService
    {
        _services.Remove(typeof(T));
    }

    public static bool TryGetService<T>(out T service, ServiceRegistrationHandler callback = null)
    {
        Type type = typeof(T);

        if (_services.TryGetValue(type, out IService result))
        {
            service = (T)result;
            return true;
        }

        //register for late notification
        if (_callbackHandler.ContainsKey(type))
        {
            _callbackHandler[type] += callback;
        }
        else
        {
            _callbackHandler.Add(type, callback);
        }

        service = default(T);
        return false;
    }
}
