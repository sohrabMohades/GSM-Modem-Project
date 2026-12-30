using System.Threading.Tasks;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        //======================= Device Initialize ===================================
        /// <summary>
        /// Initializes operational devices by discovering and identifying connected modems.
        /// </summary>
        public bool DeviceInitialize()
        {
            if (!IsReady) return false;
            if (this._operations.IsRunning) return false;
            // Clear all existing operational devices.
            if (!this._discovery.DeviceListClear()) return false;
            // Remove any remaining DLL copies.
            if (!this._fileManager.DeleteAll()) return false;
            // Discover connected modems and create operational Device instances.
            return this._discovery.DeviceDiscoveryProcess();
        }


        //======================= Device Report ===================================
        /// <summary>
        /// Generates general reports for all discovered and managed devices.
        /// </summary>
        public bool DeviceReport()
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceReportGet();
            return true;
        }
        /// <summary>
        /// Generates a general report for the specified logical device number.
        /// </summary>
        /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
        public bool DeviceReport(int DeviceNumber)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceReportDeviceNumberGet(DeviceNumber);
            return true;
        }
        /// <summary>
        /// Generates a general report for the specified USB device index.
        /// </summary>
        /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
        public bool DeviceReportDeviceIndex(int DeviceIndex)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceReportDeviceIndexGet(DeviceIndex);
            return true;
        }
        /// <summary>
        /// Generates detailed reports for all discovered and managed devices.
        /// </summary>
        public bool DeviceDetailedReport()
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceDetailedReportGet();
            return true;
        }
        /// <summary>
        /// Generates a detailed report for the specified logical device number.
        /// </summary>
        /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
        public bool DeviceDetailedReport(int DeviceNumber)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceDetailedReportDeviceNumberGet(DeviceNumber);
            return true;
        }
        /// <summary>
        /// Generates a detailed report for the specified USB device index.
        /// </summary>
        /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
        public bool DeviceDetailedReportByDeviceIndex(int DeviceIndex)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceDetailedReportDeviceIndexGet(DeviceIndex);
            return true;
        }
        /// <summary>
        /// Generates execution reports for all discovered and managed devices.
        /// </summary>
        public bool DeviceExecutionReport()
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceExecutionReportGet();
            return true;
        }
        /// <summary>
        /// Generates an execution report for the specified logical device number.
        /// </summary>
        /// <param name="DeviceNumber">The logical device number used to filter the report.</param>
        public bool DeviceExecutionReport(int DeviceNumber)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceExecutionReportDeviceNumberGet(DeviceNumber);
            return true;
        }
        /// <summary>
        /// Generates an execution report for the specified USB device index.
        /// </summary>
        /// <param name="DeviceIndex">The USB device index used to filter the report.</param>
        public bool DeviceExecutionReportByDeviceIndex(int DeviceIndex)
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceExecutionReportDeviceIndexGet(DeviceIndex);
            return true;
        }
        /// <summary>
        /// Generates summary statistics for the current DeviceManager state.
        /// </summary>
        public bool DeviceManagerReport()
        {
            if (!this.IsReady) return false;
            this._reporting.DeviceManagerReportGet();
            return true;
        }

        //======================= Device Operations ===================================
        public bool OperationsStart()
        {
            if (!IsReady) return false;
            return this._operations.DeviceOperationsStart();
        }

        public async Task<bool> OperationsStopAsync()
        {
            if (!IsReady) return false;
            return await this._operations.DeviceOperationsStopAsync();
        }
    }
}
