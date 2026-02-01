using System;

namespace lesson10HWlib
{
    public class SmartphoneApp : ISmartDevice
    {
        public string Name { get; }

        public SmartphoneApp(string name, SmartHomeHub hub)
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
            if (hubEvent.eventPriority != HubEvent.Priority.Low)
            {
                Console.WriteLine($"[{Name}]  Notification: {hubEvent}");
            }
        }
    }
}
