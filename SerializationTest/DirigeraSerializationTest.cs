using Newtonsoft.Json;
using NUnit.Framework;
using Tomidix.NetStandard.Dirigera.Devices;
using Tomidix.NetStandard.Dirigera.Model.Events;

namespace SerializationTest;

/// <summary>
/// Reads hub payloads the way the controllers do: devices through ApiLibs' MakeRequest,
/// websocket events with JsonConvert.
/// </summary>
public class DirigeraSerializationTest
{
    private static T Device<T>(string json) => FakeService.Read<T>(json).GetAwaiter().GetResult();

    private static DirigeraEvent Event(string json) => JsonConvert.DeserializeObject<DirigeraEvent>(json)!;

    [Test]
    public void AnEnvironmentSensorWithFractionalReadingsIsRead()
    {
        var devices = Device<List<DirigeraDevice>>("""
            [{ "id": "env-1", "deviceType": "environmentSensor", "attributes": { "customName": "Living room", "currentTemperature": 20.139999389648438, "currentRH": 48, "currentPM25": 3, "vocIndex": 101 } }]
            """);

        var sensor = (EnvironmentSensor)devices[0];
        Assert.That(sensor.Attributes.CurrentTemperature, Is.EqualTo(20.139999389648438));
        Assert.That(sensor.Attributes.CurrentRH, Is.EqualTo(48));
    }

    [Test]
    public void AnEnvironmentEventWithFractionalReadingsIsRead()
    {
        var e = (DirigeraStateChangedEvent)Event("""
            { "id": "evt-3", "type": "deviceStateChanged", "data": { "id": "env-1", "deviceType": "environmentSensor", "attributes": { "currentTemperature": 20.139999389648438 } } }
            """);

        var attributes = (EnvironmentSensorEventAttributes)e.Data.Attributes;
        Assert.That(attributes.CurrentTemperature, Is.EqualTo(20.139999389648438));
        Assert.That(attributes.CurrentRH, Is.Null);
    }
}
