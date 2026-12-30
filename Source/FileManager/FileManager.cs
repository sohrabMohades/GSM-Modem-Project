using System;
using System.IO;
using System.Globalization;

namespace GSM.Core.Source.FileManager
{
    /// <summary>
    /// Manages the creation and deletion of modem DLL copies.
    /// </summary>
    internal class FileManager
    {
        private const int _fileCount = 1000;

        /// <summary>
        /// Defines the operational status of the file manager.
        /// </summary>
        private enum STATUS
        {
            INVALID = 0,
            READY = 1
        }
        /// <summary>
        /// Defines the error codes reported by the file manager.
        /// </summary>
        internal enum ERROR_CODE
        {
            /// <summary>No error occurred.</summary>
            NO_ERROR = 0,
            /// <summary>The file manager initialization failed.</summary>
            CONSTRUCTOR_FAIL = 1,
            /// <summary>The file manager is not ready.</summary>
            STATUS_INVALID = 2,
            /// <summary>Creating a new DLL file failed.</summary>
            CREATE_FILE = 3,
            /// <summary>Deleting DLL copies failed.</summary>
            DELETE_ALL = 4,
            /// <summary>Deleting the specified DLL file failed.</summary>
            DELETE_FILE = 5,
            /// <summary>Main DLL file not Exist.</summary>
            MAIN_FILE = 6,
        }

        private readonly object _syncRoot = new object();

        private string _fileName = "DllManshoorGSM";
        private string _fileType = ".dll";
        private string _lastFileName = string.Empty;
        private string _filePath;
        private STATUS _status = STATUS.INVALID;
        private ERROR_CODE _errorCode;
        private string _errorMessage;

        /// <summary>
        /// Gets whether the file manager is ready for operations.
        /// </summary>
        internal bool IsReady { get => this._status == STATUS.READY; }
        /// <summary>
        /// Gets the last error code.
        /// </summary>
        internal ERROR_CODE ErrorCode { get { lock (this._syncRoot) return this._errorCode; } }
        /// <summary>
        /// Gets the last error message.
        /// </summary>
        internal string ErrorMessage { get { lock (this._syncRoot) return this._errorMessage; } }
        /// <summary>
        /// Gets the name of the last created DLL file, including its extension.
        /// </summary>
        internal string LastCreateFile { get { lock (this._syncRoot) return string.IsNullOrEmpty(this._lastFileName) ? string.Empty : this._lastFileName + this._fileType; } }

        /// <summary>
        /// Initializes the file manager and removes previously created DLL copies.
        /// </summary>
        internal FileManager()
        {
            bool result = false;
            try
            {
                this.ResetError();
                this._filePath = AppDomain.CurrentDomain.BaseDirectory;
                if (result = File.Exists(Path.Combine(this._filePath, this._fileName + this._fileType))) { this._status = STATUS.READY; this.DeleteAll(); }
                else FileManagerFail(this._filePath + this._fileName + this._fileType + " NOT Exist");
            }
            catch (Exception ex) { result = false; FileManagerFail(ex.Message); }
            finally { this._status = (result) ? STATUS.READY : STATUS.INVALID; }
        }
        private void FileManagerFail(string ErrorMessage)
        {
            this._fileName = string.Empty;
            this._fileType = string.Empty;
            this._filePath = string.Empty;
            this._lastFileName = string.Empty;
            this._status = STATUS.INVALID;
            this.SetError(ERROR_CODE.CONSTRUCTOR_FAIL, ErrorMessage);
        }
        
        ~FileManager() => this.DeleteAll();

        internal bool MainFileGet(out string FileName)
        {
            lock (this._syncRoot)
            {
                FileName = string.Empty;
                this.ResetError();
                if (!this.StatusCheck("Invalid status for Main File Get")) return false;
                try
                {
                    if (File.Exists(Path.Combine(this._filePath, this._fileName + this._fileType))) { FileName = this._fileName + this._fileType; return true; }
                    return this.SetError(ERROR_CODE.MAIN_FILE, "Main file not found.");
                }
                catch (Exception ex) { FileName = string.Empty; return this.SetError(ERROR_CODE.MAIN_FILE, ex.Message); }
            }
        }

        /// <summary>
        /// Deletes all DLL copies while preserving the main DLL file.
        /// </summary>
        /// <returns>True if the operation succeeds; otherwise, false.</returns>
        internal bool DeleteAll()
        {
            lock (this._syncRoot)
            {
                this.ResetError();
                bool result = this.StatusCheck("Invalid status for deleting all files");
                result = (result) ? this.DeleteAllProcess() : result;
                return result;
            }
        }
        private bool DeleteAllProcess()
        {
            try
            {
                string[] files;
                string mainFile;
                files = Directory.GetFiles(this._filePath, this._fileName + "*" + this._fileType);
                mainFile = Path.Combine(this._filePath, this._fileName + this._fileType);
                foreach (string file in files) if (!string.Equals(file, mainFile, StringComparison.OrdinalIgnoreCase)) File.Delete(file);
                return true;
            }
            catch (Exception ex) { return this.SetError(ERROR_CODE.DELETE_ALL, ex.Message); }
        }

        /// <summary>
        /// Creates a new DLL copy using an available file name.
        /// </summary>
        /// <param name="FileName">
        /// Returns the complete name of the created DLL file, including its extension.
        /// </param>
        /// <returns>True if the file is created successfully; otherwise, false.</returns>
        internal bool CreateNewFile(out string FileName)
        {
            lock (this._syncRoot)
            {
                FileName = string.Empty;
                this.ResetError();
                bool result = this.StatusCheck("Invalid status for creating new file");
                result = (result) ? this.CreateNewFileProcess(out FileName) : result;
                this._lastFileName = (result) ? FileName : string.Empty;
                FileName = (result) ? FileName + this._fileType : string.Empty;
                return result;
            }
        }
        private bool CreateNewFileProcess(out string FileName)
        {
            FileName = string.Empty;
            bool fileFind = true;
            int fileNumber = 0;
            string sourceFile, destFile;
            try
            {
                sourceFile = Path.Combine(this._filePath, this._fileName + this._fileType);
                while (fileFind && fileNumber < _fileCount)
                {
                    destFile = Path.Combine(this._filePath, this._fileName + fileNumber.ToString() + this._fileType);
                    fileFind = File.Exists(destFile);
                    if (!fileFind) { File.Copy(sourceFile, destFile, true); FileName = this._fileName + fileNumber.ToString(); }
                    fileNumber++;
                }
                if(fileFind) this.SetError(ERROR_CODE.CREATE_FILE, "Failed to create new file.");
                return !fileFind;
            }
            catch (Exception ex) { FileName = string.Empty; return this.SetError(ERROR_CODE.CREATE_FILE, ex.Message); }
        }

        /// <summary>
        /// Deletes the specified DLL copy from the configured directory.
        /// </summary>
        /// <param name="FileName">
        /// The complete file name, including its extension.
        /// </param>
        /// <returns>True if the file is deleted or does not exist; otherwise, false.</returns>
        internal bool DeleteFile(string FileName)
        {
            lock (this._syncRoot)
            {
                this.ResetError();
                bool result = this.StatusCheck("Invalid status for deleting file");
                result = (result) ? this.DeleteFileProcess(FileName) : result;
                return result;
            }
        }
        private bool DeleteFileProcess(string FileName)
        {
            //int fileNumber;
            string prefix = this._fileName, extension = this._fileType, filePath;//,fileNumberText ;
            try
            {
                // Reject empty file names and paths.
                if (string.IsNullOrWhiteSpace(FileName) || !string.Equals(FileName, Path.GetFileName(FileName), StringComparison.Ordinal)) return this.SetError(ERROR_CODE.DELETE_FILE, "Invalid file name.");
                // Only allow files matching DllManshoorGSM*.dll.
                if (!FileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !FileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase) || FileName.Length <= prefix.Length + extension.Length)
                    return this.SetError(ERROR_CODE.DELETE_FILE, "File name is not allowed.");

                //fileNumberText = FileName.Substring(prefix.Length, FileName.Length - prefix.Length - extension.Length);
                //if (!int.TryParse(fileNumberText, NumberStyles.None, CultureInfo.InvariantCulture, out fileNumber) || fileNumber < 0 || fileNumber >= _fileCount || !string.Equals(fileNumberText, fileNumber.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
                //    return this.SetError(ERROR_CODE.DELETE_FILE, "File name is not allowed.");

                filePath = Path.Combine(this._filePath, FileName);
                // Delete only files in the configured directory.
                if (!File.Exists(filePath)) return true;
                File.Delete(filePath); return true;
            }
            catch (Exception ex) { return this.SetError(ERROR_CODE.DELETE_FILE, ex.Message); }
        }

        private bool StatusCheck(string ErrorMessage) { if (this._status == STATUS.READY) return true; return this.SetError(ERROR_CODE.STATUS_INVALID, ErrorMessage); }
        private void ResetError() { this._errorCode = ERROR_CODE.NO_ERROR; this._errorMessage = string.Empty; }
        private bool SetError(ERROR_CODE ErrorCode, string ErrorMessage) { this._errorCode = ErrorCode; this._errorMessage = ErrorMessage; return false; }
    }
}
