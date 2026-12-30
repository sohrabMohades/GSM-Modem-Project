using System.Collections.Generic;

namespace GSM.Core.Source.DeviceManager
{
    public partial class DeviceManager
    {
        /// <summary>
        /// Gets the general reports of discovered and managed devices.
        /// </summary>
        public IReadOnlyList<DeviceReportModel> DeviceReportData => this._deviceReport.AsReadOnly();
        /// <summary>
        /// Gets the detailed reports of discovered and managed devices.
        /// </summary>
        public IReadOnlyList<DeviceDetailedReportModel> DeviceDetailedReportData => this._deviceDetailedReport.AsReadOnly();
        /// <summary>
        /// Gets the execution reports of discovered and managed devices.
        /// </summary>
        public IReadOnlyList<DeviceExecutionReportModel> DeviceExecutionReportData => this._deviceExecutionReport.AsReadOnly();
        /// <summary>
        /// Gets the summary report of the DeviceManager.
        /// </summary>
        public DeviceManagerReportModel DeviceManagerReportData => this._deviceManagerReport;
    }
}