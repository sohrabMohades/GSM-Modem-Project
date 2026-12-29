using GSM.Core.Source.Common;
using System;
using System.Collections.Generic;
using GsmDevice = GSM.Core.Source.Device.Device;
using GsmFileManager = GSM.Core.Source.FileManager.FileManager;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        internal class Discovery
        {
            private readonly GsmFileManager _fileManager;
            private readonly GsmDevice _mainDevice;
            private readonly List<GsmDevice> _devices;
            private readonly List<DeviceDiscoveryItem> _discoveryItems;
            private readonly List<DeviceDiscoveryItem> _discoveryDuplicateItems;

            public Discovery(GsmFileManager FileManager, GsmDevice MainDevice, List<GsmDevice> Devices, List<DeviceDiscoveryItem> DiscoveryItems, List<DeviceDiscoveryItem> DiscoveryDuplicateItems) 
            { this._fileManager = FileManager; this._mainDevice = MainDevice; this._devices = Devices; this._discoveryItems = DiscoveryItems; this._discoveryDuplicateItems = DiscoveryDuplicateItems; }

            /// <summary>
            /// Removes all operational devices and releases their resources.
            /// </summary>
            internal bool DeviceListClear()
            {
                this._discoveryItems.Clear();
                this._discoveryDuplicateItems.Clear();
                while (this._devices.Count > 0) if (!this.DeviceRemove(this._devices[0])) return false;
                return true;
            }
            /// <summary>
            /// Removes a Device from the managed collection and releases its resources.
            /// </summary>
            private bool DeviceRemove(GsmDevice Device)
            {
                if (Device == null) return false;
                if (!this._devices.Remove(Device)) return false;
                Device.Dispose();
                return true;
            }

            /// <summary>
            /// Processes discovery results and creates operational Device instances.
            /// </summary>
            internal bool DeviceDiscoveryProcess()
            {
                bool result = false;
                // Discover connected modems.
                if (!this.DeviceDiscovery()) return false;
                // Remove modems with duplicated DeviceNumbers.
                this.DeviceDiscoveryDuplicateCheck();
                // Create an operational Device for each successfully identified modem.
                foreach (DeviceDiscoveryItem item in _discoveryItems) if (this.DeviceCreate(item)) result = true;
                return result;
            }
            /// <summary>
            /// Discovers connected modems and records their identification results.
            /// </summary>
            private bool DeviceDiscovery()
            {
                this._discoveryItems.Clear();
                // Calculate the supported DeviceIndex range.
                int deviceIndexMin = this._mainDevice.DeviceIndexMin, deviceIndexMax = this._mainDevice.DeviceIndexMax, deviceCount = 0, lastDeviceIndex = 0, deviceNumber;
                string imei;
                DEVICE_DETECTION_STATUS status;
                try
                {
                    // Get connected device count.
                    if (!this._mainDevice.DeviceCountGet(ref deviceCount)) return false;
                    if (deviceCount <= 0) return true;
                    lastDeviceIndex = Math.Min(deviceIndexMin + deviceCount - 1, deviceIndexMax);
                    // Identify each connected modem.
                    for (int deviceIndex = deviceIndexMin; deviceIndex <= lastDeviceIndex; deviceIndex++)
                    {
                        deviceNumber = -1;
                        imei = string.Empty;
                        bool result = this._mainDevice.DeviceIdentity(deviceIndex, ref deviceNumber, ref imei);
                        if (result) status = DEVICE_DETECTION_STATUS.OK;
                        else if (deviceNumber == CommonDefinitions.NUMBER_INVALID) status = DEVICE_DETECTION_STATUS.FAIL;
                        else status = DEVICE_DETECTION_STATUS.IMEI_FAIL;
                        this._discoveryItems.Add(new DeviceDiscoveryItem(deviceIndex, deviceNumber, imei, status));
                    }
                    return true;
                }
                finally { this._mainDevice.DeviceUnselect(); }
            }
            /// <summary>
            /// Removes all discovery items that have duplicated valid DeviceNumbers.
            /// </summary>
            private void DeviceDiscoveryDuplicateCheck()
            {
                Dictionary<int, int> deviceNumberCounts = new Dictionary<int, int>();
                // Count occurrences of each valid DeviceNumber.
                foreach (DeviceDiscoveryItem item in this._discoveryItems)
                {
                    if (item.DeviceNumber == CommonDefinitions.NUMBER_INVALID) continue;
                    if (deviceNumberCounts.ContainsKey(item.DeviceNumber)) deviceNumberCounts[item.DeviceNumber]++;
                    else deviceNumberCounts.Add(item.DeviceNumber, 1);
                }
                // Remove all items with duplicated DeviceNumbers.
                this._discoveryDuplicateItems.AddRange(this._discoveryItems.FindAll(item => item.DeviceNumber != CommonDefinitions.NUMBER_INVALID && deviceNumberCounts[item.DeviceNumber] > 1));
                this._discoveryItems.RemoveAll(item => item.DeviceNumber != CommonDefinitions.NUMBER_INVALID && deviceNumberCounts[item.DeviceNumber] > 1);
            }
            /// <summary>
            /// Creates and validates an operational Device from a discovery result.
            /// </summary>
            private bool DeviceCreate(DeviceDiscoveryItem discoveryItem)
            {
                int deviceNumber = CommonDefinitions.NUMBER_INVALID;
                string imei = CommonDefinitions.STRING_INVALID;
                if (discoveryItem.Status != DEVICE_DETECTION_STATUS.OK && discoveryItem.Status != DEVICE_DETECTION_STATUS.IMEI_FAIL) return false;
                // Create a new Device using a dedicated DLL copy.
                GsmDevice device = new GsmDevice(this._fileManager, GsmDevice.DEVICE_DLL_MODE.COPY);
                // Check Device constructor result.
                if (device.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) { device.Dispose(); return false; }
                // Verify the DeviceNumber.
                device.DeviceIdentity(discoveryItem.DeviceIndex, ref deviceNumber, ref imei);
                if (deviceNumber != discoveryItem.DeviceNumber || deviceNumber == CommonDefinitions.NUMBER_INVALID) { device.Dispose(); return false; }
                // Select the modem using its verified DeviceNumber.
                if (!device.DeviceSelect()) { device.Dispose(); return false; }
                // Add the validated Device to the managed collection.
                if (!this.DeviceAdd(device))
                { device.Dispose(); return false; }
                return true;
            }
            /// <summary>
            /// Adds a successfully initialized Device to the managed collection.
            /// </summary>
            private bool DeviceAdd(GsmDevice Device)
            {
                if (Device == null || Device.ErrorCode != GsmDevice.ERROR_CODE.NO_ERROR) return false;
                if (this._devices.Contains(Device)) return false;
                this._devices.Add(Device);
                return true;
            }
        }
    }
}
