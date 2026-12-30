
using GSM.Core.Source.DeviceManager;
using System.Diagnostics;
using System.Linq;

bool result = false;
DeviceManager deviceManager = new DeviceManager();
Stopwatch timeoutTimer = new Stopwatch();

if (!deviceManager.IsReady) { Console.WriteLine("DeviceManager initialization failed."); return; }

Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("Device Initialize Starting ....");
timeoutTimer.Restart();
result = deviceManager.DeviceInitialize();
timeoutTimer.Stop();
Console.WriteLine($"Device Initialize End in : {(int)(timeoutTimer.ElapsedMilliseconds / 1000)} seconds");

if (!result) { Console.WriteLine("Device discovery or initialization failed."); return; }

// Generate reports.
deviceManager.DeviceManagerReport();
deviceManager.DeviceReport();
deviceManager.DeviceDetailedReport();
deviceManager.DeviceExecutionReport();

// Discovery summary
Console.WriteLine();
Console.WriteLine("=============================== Devices SUMMARY ===============================");
Console.WriteLine("-------------------------------------------------------------------------------");
Console.WriteLine("{0,-13} | {1,-13} | {2,-13} | {3,-13}", "Connected", "Discovered", "Duplicate", "Created");
Console.WriteLine("{0,-13} | {1,-13} | {2,-13} | {3,-13}", deviceManager.DeviceManagerReportData.DeviceCount, deviceManager.DeviceManagerReportData.DiscoveryCount, deviceManager.DeviceManagerReportData.DiscoveryDuplicateCount, deviceManager.DeviceManagerReportData.DeviceListCount);
Console.WriteLine("-------------------------------------------------------------------------------");
