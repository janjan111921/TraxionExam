using System;
using System.Configuration; // For ConfigurationManager
using System.IO;
using System.ServiceProcess;
using System.Timers; // Not used in this version, but kept for context if you add heartbeat
using log4net; // For rolling file logging
using log4net.Config; // For XML configuration
using System.Diagnostics; // Required for EventLog

// Configure log4net outside of the namespace to apply to the assembly
[assembly: XmlConfigurator(ConfigFile = "log4net.config")]

namespace FileMoverService
{
    public partial class FileMoverService : ServiceBase
    {
        private FileSystemWatcher _watcher;
        private readonly string _sourceDirectory;
        private readonly string _destinationDirectory;
        private readonly ILog _logger = LogManager.GetLogger(typeof(FileMoverService));
        private System.Diagnostics.EventLog _eventLog; 

        public FileMoverService()
        {
            InitializeComponent(); 

            string eventLogSource = "FileMoverServiceSource";
            _eventLog = new System.Diagnostics.EventLog();
            _eventLog.Source = eventLogSource;
            _eventLog.Log = "Application"; 

            _sourceDirectory = ConfigurationManager.AppSettings["SourceDirectory"];
            _destinationDirectory = ConfigurationManager.AppSettings["DestinationDirectory"];

            if (string.IsNullOrEmpty(_sourceDirectory) || string.IsNullOrEmpty(_destinationDirectory))
            {
                _eventLog.WriteEntry("Source or Destination directory is not configured in App.config. Service cannot start.", System.Diagnostics.EventLogEntryType.Error);
                throw new ConfigurationErrorsException("Source or Destination directory is not configured.");
            }

          
            try
            {
                if (!Directory.Exists(_sourceDirectory))
                {
                    Directory.CreateDirectory(_sourceDirectory);
                    _eventLog.WriteEntry($"Created Source Directory: {_sourceDirectory}", EventLogEntryType.Information);
                    _logger.Info($"Created Source Directory: {_sourceDirectory}");
                }
                if (!Directory.Exists(_destinationDirectory))
                {
                    Directory.CreateDirectory(_destinationDirectory);
                    _eventLog.WriteEntry($"Created Destination Directory: {_destinationDirectory}", EventLogEntryType.Information);
                    _logger.Info($"Created Destination Directory: {_destinationDirectory}");
                }
            }
            catch (UnauthorizedAccessException uaEx)
            {
                _eventLog.WriteEntry($"Permission error creating directories: {uaEx.Message}. Ensure 'Local Service' has write access to parent folders (e.g., C:\\).", EventLogEntryType.Error);
                _logger.Error($"Permission error creating directories: {uaEx.Message}", uaEx);
                throw new ConfigurationErrorsException($"Service lacks permissions to create required directories: {uaEx.Message}");
            }
            catch (Exception ex)
            {
                _eventLog.WriteEntry($"An error occurred ensuring directories exist: {ex.Message}", EventLogEntryType.Error);
                _logger.Error($"An error occurred ensuring directories exist: {ex.Message}", ex);
                throw new ConfigurationErrorsException($"Failed to ensure required directories exist: {ex.Message}");
            }
        }

        protected override void OnStart(string[] args)
        {
            _logger.Info("FileMoverService started.");
            _eventLog.WriteEntry("FileMoverService started.", EventLogEntryType.Information);

            try
            {
                _watcher = new FileSystemWatcher(_sourceDirectory);
                _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
                _watcher.Created += OnFileCreated;

                _watcher.EnableRaisingEvents = true; 
                _logger.Info($"Monitoring {_sourceDirectory} for new files.");
                _eventLog.WriteEntry($"Monitoring {_sourceDirectory} for new files.", EventLogEntryType.Information);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error starting FileSystemWatcher on '{_sourceDirectory}': {ex.Message}", ex);
                _eventLog.WriteEntry($"Error starting FileSystemWatcher on '{_sourceDirectory}': {ex.Message}", EventLogEntryType.Error);
            }
        }

        protected override void OnStop()
        {
            if (_watcher != null)
            {
                _watcher.EnableRaisingEvents = false;
                _watcher.Dispose();
            }
            _logger.Info("FileMoverService stopped.");
            _eventLog.WriteEntry("FileMoverService stopped.", EventLogEntryType.Information);
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            string sourceFilePath = e.FullPath;
            string fileName = Path.GetFileName(sourceFilePath);
            string destinationFilePath = Path.Combine(_destinationDirectory, fileName);

            _logger.Info($"Detected new file: {sourceFilePath}");
            _eventLog.WriteEntry($"Detected new file: {sourceFilePath}", EventLogEntryType.Information);

            try
            {
                System.Threading.Thread.Sleep(500); 

                if (File.Exists(sourceFilePath))
                {
                    File.Move(sourceFilePath, destinationFilePath);
                    _logger.Info($"Successfully moved '{fileName}' from '{_sourceDirectory}' to '{_destinationDirectory}'.");
                    _eventLog.WriteEntry($"Successfully moved '{fileName}' from '{_sourceDirectory}' to '{_destinationDirectory}'.", EventLogEntryType.Information);
                }
                else
                {
                    _logger.Warn($"File '{fileName}' was detected but disappeared before it could be moved. It might have been a temporary file.");
                    _eventLog.WriteEntry($"File '{fileName}' was detected but disappeared before it could be moved.", EventLogEntryType.Warning);
                }
            }
            catch (IOException ioEx)
            {
                _logger.Error($"IO Error moving file '{fileName}': {ioEx.Message}", ioEx);
                _eventLog.WriteEntry($"IO Error moving file '{fileName}': {ioEx.Message}. Check file permissions or if file is in use.", EventLogEntryType.Error);
            }
            catch (UnauthorizedAccessException uaEx)
            {
                _logger.Error($"Permission Error moving file '{fileName}': {uaEx.Message}", uaEx);
                _eventLog.WriteEntry($"Permission Error moving file '{fileName}': {uaEx.Message}. Ensure 'Local Service' account has write access to both C:\\Folder1, C:\\Folder2, and C:\\Logs (if applicable).", EventLogEntryType.Error);
            }
            catch (Exception ex)
            {
                _logger.Error($"An unexpected error occurred while moving file '{fileName}': {ex.Message}", ex);
                _eventLog.WriteEntry($"An unexpected error occurred while moving file '{fileName}': {ex.Message}", EventLogEntryType.Error);
            }
        }
    }
}