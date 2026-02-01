using System;

namespace lesson10HWlib
{
    public class SmartHomeHub
    {
        public event EventHandler<HubEvent> OnEvent;

        protected void RaiseEvent(HubEvent hubEvent)
        {
            OnEvent?.Invoke(this, hubEvent);
        }

        public void TriggerMotion()
        {
            var hubEvent = new HubEvent(
                HubEvent.EventType.Warning,
                HubEvent.Priority.Medium);
            Console.WriteLine("Event triggered: [Warning]");
            RaiseEvent(hubEvent);
        }

        public void TriggerFireAlarm()
        {
            var hubEvent = new HubEvent(
                HubEvent.EventType.Alarm,
                HubEvent.Priority.High);
            Console.WriteLine("Event triggered: [Alarm]");
            RaiseEvent(hubEvent);
        }

        public void TriggerInformation()
        {
            var hubEvent = new HubEvent(
                HubEvent.EventType.Information,
                HubEvent.Priority.Low);
            Console.WriteLine("Event triggered: [Info]");
            RaiseEvent(hubEvent);
        }
    }
}