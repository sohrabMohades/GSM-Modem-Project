using System;
using System.IO;

namespace GSM.Core.Source.FileManager
{
    public class FileManager
    {
        private const int _fileCount = 1000;

        private enum STATUS
        {
            INVALID = 0,
            READY = 1
        }
        public enum ERROR_CODE
        {
            NO_ERROR = 0,
            CONSTRUCTOR_FAIL = 1,
            STATUS_INVALID = 2,
            CREATE_FILE = 3,
            DELETE_ALL = 4,
            DELETE_FILE = 5,
            EXIST_FILE = 6
        }

        private string _fileName = "DllManshoorGSM";
        private string _fileType = ".dll";
        private string _lastFileName = string.Empty;
        private string _filePath;
        private STATUS _status = STATUS.INVALID;
        private ERROR_CODE _errorCode;
        private string _errorMessage;

        public bool IsReady { get => this._status == STATUS.READY ? true : false; }
        public ERROR_CODE ErrorCode { get => this._errorCode; }
        public string ErrorMessage { get => this._errorMessage; }
        public string MainFile { get => this._fileName + this._fileType; }
        public string LastCreateFile { get => this._lastFileName + this._fileType;}

        public FileManager()
        {
            bool result = false;
            try
            {
                this.ResetError();
                this._filePath = AppDomain.CurrentDomain.BaseDirectory;
                if (result = this.CheckFileExist(this._filePath , this._fileName , this._fileType)) this.DeleteAll(); 
                else FileManagerFail(this._filePath + this._fileName + this._fileType + " NOT Exist");
            }
            catch (Exception ex) { result = false; FileManagerFail(ex.Message); }
            finally { this._status = (result) ? STATUS.READY : STATUS.INVALID; }
        }
        private bool CheckFileExist(string FilePath, string FileName, string FileType)
        {
            try { return System.IO.File.Exists(Path.Combine(FilePath, FileName + FileType)); }
            catch (Exception ex) { return this.SetError(ERROR_CODE.EXIST_FILE, ex.Message);}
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

        public bool DeleteAll()
        {
            this.ResetError();
            bool result = this.StatusCheck("Invalid status for deleting all files");
            result = (result) ? this.DeleteAllProcess() : result;
            return result;
        }
        private bool DeleteAllProcess()
        {
            try
            {
                string[] files;
                string mainFile;
                files = Directory.GetFiles(this._filePath, this._fileName + "*" + this._fileType);
                mainFile = Path.Combine(this._filePath, this._fileName + this._fileType);
                foreach (string file in files) if (file != mainFile) System.IO.File.Delete(file);
                return true;
            }
            catch (Exception ex) { return this.SetError(ERROR_CODE.DELETE_ALL, ex.Message); }
        }

        public bool CreateNewFile(out string FileName)
        {
            FileName = string.Empty;
            this.ResetError();
            bool result = this.StatusCheck("Invalid status for creating new file");
            result = (result) ? this.CreateNewFileProcess(out FileName) : result;
            this._lastFileName = (result) ? FileName : string.Empty;
            return result;
        }
        private bool CreateNewFileProcess(out string FileName)
        {
            try
            {
                FileName = string.Empty;
                bool fileFind = true;
                int fileNumber = 0;
                string sourceFile, destFile;
                sourceFile = Path.Combine(this._filePath, this._fileName + this._fileType);
                while (fileFind && fileNumber < _fileCount)
                {
                    destFile = Path.Combine(this._filePath, this._fileName + fileNumber.ToString() + this._fileType);
                    fileFind = System.IO.File.Exists(destFile);
                    if (!fileFind) { System.IO.File.Copy(sourceFile, destFile, true); FileName = this._fileName + fileNumber.ToString(); }
                    fileNumber++;
                }
                if(!fileFind) this.SetError(ERROR_CODE.CREATE_FILE, "Failed to create new file.");
                return !fileFind;
            }
            catch (Exception ex) { FileName = string.Empty; return this.SetError(ERROR_CODE.CREATE_FILE, ex.Message); }
        }

        public bool DeleteFile(string FileName)
        {
            this.ResetError();
            bool result = this.StatusCheck("Invalid status for deleting file");
            result = (result) ? this.DeleteFileProcess(FileName) : result;
            return result;
        }
        private bool DeleteFileProcess(string FileName)
        {
            // Reject empty file names and paths.
            if (string.IsNullOrWhiteSpace(FileName) || !string.Equals(FileName, Path.GetFileName(FileName), StringComparison.Ordinal)) return this.SetError(ERROR_CODE.DELETE_FILE, "Invalid file name.");
            // Only allow files matching DllManshoorGSM*.dll.
            string prefix = this._fileName;
            string extension = this._fileType;
            if (!FileName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !FileName.EndsWith(extension, StringComparison.OrdinalIgnoreCase) || FileName.Length <= prefix.Length + extension.Length)
                return this.SetError(ERROR_CODE.DELETE_FILE, "File name is not allowed.");
            string filePath = Path.Combine(this._filePath, FileName);
            // Delete only files in the configured directory.
            if (!System.IO.File.Exists(filePath)) return true;
            System.IO.File.Delete(filePath);
            return true;
        }

        private bool StatusCheck(string ErrorMessage) { if (this._status == STATUS.READY) return true; return this.SetError(ERROR_CODE.STATUS_INVALID, ErrorMessage); }
        private void ResetError() { this._errorCode = ERROR_CODE.NO_ERROR; this._errorMessage = string.Empty; }
        private bool SetError(ERROR_CODE ErrorCode, string ErrorMessage) { this._errorCode = ErrorCode; this._errorMessage = ErrorMessage; return false; }
    }
}
