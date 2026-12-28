
using System;
using System.Threading.Tasks;
using GSM.Core.Source.DeviceManager;

DeviceManager deviceManager = new DeviceManager();

if (!deviceManager.IsReady)
{
    Console.WriteLine("DeviceManager initialization failed.");
    return;
}

if (!deviceManager.DeviceInitialize())
{
    Console.WriteLine("Device discovery or initialization failed.");
    return;
}
else
{
    foreach (var device in deviceManager.Devices)
    {
        Console.WriteLine($"Device Index = {device.DeviceIndex} - Device Number ={device.DeviceNumber}");
    }
}

if (!deviceManager.DeviceOperationsStart())
{
    Console.WriteLine("Device operation tasks could not be started.");
    return;
}

Console.WriteLine("Device operation tasks started.");
Console.WriteLine("Press ENTER to stop.");

try
{
    Console.ReadLine();
}
finally
{
    Console.WriteLine("Stopping device operation tasks...");
    await deviceManager.DeviceOperationsStopAsync();
    Console.WriteLine("Device operation tasks stopped.");
}
