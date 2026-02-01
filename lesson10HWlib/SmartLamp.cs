using System;

namespace lesson10HWlib
{
    public class SmartLamp : ISmartDevice
    {
        public string Name { get; }

        public SmartLamp(string name, SmartHomeHub hub)
        {
            Name = name;
            hub.OnEvent += Hub_OnEvent;
        }

        private void Hub_OnEvent(object sender, HubEvent hubEvent)
        {
            ReactToEvent(hubEvent);
        }

        public void ReactToEvent(HubEvent hubEvent)
        {
            if (hubEvent.eventType == HubEvent.EventType.Warning)
            {
                Console.WriteLine($"[{Name}] Turn on the light [motion detected]");
            }
            else if (hubEvent.eventType == HubEvent.EventType.Alarm)
            {
                Console.WriteLine($"[{Name}] Turn on the light [ALARM]");
            }
        }
    }
}

