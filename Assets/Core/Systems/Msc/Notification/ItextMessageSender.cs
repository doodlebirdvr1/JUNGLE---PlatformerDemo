using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Notification
{
    public interface ItextMessageSender
    {
        //To be replaced later with a class of data
        public delegate void MessageHandler(string message);
        public event MessageHandler OnMessageSent;
    }
}