using System;

namespace lesson10HWlib
{
    public interface ISmartDevice
    {
        string Name { get; }
        void ReactToEvent(HubEvent hubEvent);
    }
}