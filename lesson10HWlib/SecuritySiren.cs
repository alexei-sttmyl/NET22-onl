using System;

namespace lesson10HWlib
{
    public class SecuritySiren : ISmartDevice
    {
        public string Name { get; }

        public SecuritySiren(string name, SmartHomeHub hub)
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
            if (hubEvent.eventPriority == HubEvent.Priority.High)
            {
                Console.WriteLine($"[{Name}] Siren on! {hubEvent}");
            }
        }
    }
}
