using lesson10HWlib;

namespace lesson10_HW
{
    internal class Program
    {
        static void Main()
        {
            var hub = new SmartHomeHub();

            var lamp = new SmartLamp("Lamp", hub);
            var siren = new SecuritySiren("Siren", hub);
            var app = new SmartphoneApp("Phone", hub);

            hub.TriggerInformation();
            hub.TriggerMotion();
            hub.TriggerFireAlarm();
        }

    }
}
