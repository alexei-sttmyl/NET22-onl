using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lesson10HWlib
{
    public class HubEvent
    {
        public enum EventType
        {
            Information,
            Warning,
            Alarm
        }

        public EventType eventType { get; }
        
        public enum Priority
        {
            Low,
            Medium,
            High
        }

        public Priority eventPriority { get; }
        
        public DateTime eventTime { get; }

        public HubEvent(EventType eventType, Priority eventPriority)
        {
            eventTime = DateTime.Now;
            this.eventType = eventType;
            this.eventPriority = eventPriority;
        }
       
        public override string ToString()
        {
            return $"\nTime&Date: [{eventTime.ToString()}]\tType: {eventType}\tPriority: {eventPriority}\n";
        }
    }
}