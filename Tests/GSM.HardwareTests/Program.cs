
using GSM.Core.Source.DeviceManager;
using System.Diagnostics;

bool result = false;
DeviceManager deviceManager = new DeviceManager();
Stopwatch timeoutTimer = new Stopwatch();

if (!deviceManager.IsReady)
{
    Console.WriteLine("DeviceManager initialization failed.");
    return;
}

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("Device Initialize Starting ....");
timeoutTimer.Restart();
result = deviceManager.DeviceInitialize();
timeoutTimer.Stop();
Console.WriteLine($"Device Initialize End in : {timeoutTimer.ElapsedMilliseconds} ms");

if (!result)
{
    Console.WriteLine("Device discovery or initialization failed.");
    return;
}
else
{
    // Discovery summary
    Console.WriteLine();
    Console.WriteLine("========== DISCOVERY SUMMARY ==========");
    Console.WriteLine($"Connected Device Count : {deviceManager.DeviceCount}");
    Console.WriteLine($"Discovery Items Count  : {deviceManager.DiscoveryItems.Count}");
    Console.WriteLine($"Duplicate Items Count  : {deviceManager.DiscoveryDuplicateItems.Count}");
    Console.WriteLine($"Created Devices Count  : {deviceManager.Devices.Count}");
    // Discovery items
    Console.WriteLine();
    Console.WriteLine("========== DISCOVERY ITEMS ==========");
    foreach (var item in deviceManager.DiscoveryItems) Console.WriteLine($"Index={item.DeviceIndex} | Number={item.DeviceNumber} | IMEI={item.IMEI} | Status={item.Status}");
    // Duplicate discovery items
    Console.WriteLine();
    Console.WriteLine("========== DUPLICATE DISCOVERY ITEMS ==========");
    foreach (var item in deviceManager.DiscoveryDuplicateItems) Console.WriteLine($"Index={item.DeviceIndex} | Number={item.DeviceNumber} | IMEI={item.IMEI} | Status={item.Status}");
    // Created operational devices
    Console.WriteLine();
    Console.WriteLine("========== CREATED DEVICES ==========");
    foreach (var device in deviceManager.Devices)Console.WriteLine($"Index={device.DeviceIndex} | Number={device.DeviceNumber} | Status={device.Status} | ErrorCode={device.ErrorCode}");
}

//if (!deviceManager.DeviceOperationsStart())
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
    //await deviceManager.DeviceOperationsStopAsync();
    Console.WriteLine("Device operation tasks stopped.");
}
