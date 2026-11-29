namespace GalaxyGauntlet.Common
{
    public static class GGLogger
    {
        private const string LogDirectory = "./logs";

        private const string LogFileExtension = "log";

        private static bool IsInitialized = false;

        private static DateTime DebugModeStart = DateTime.MinValue;

        private const int DebugModeDurationMinutes = 5;


        public static bool IsInDebugMode
        {
            get
            {
                return (DateTime.Now - DebugModeStart).TotalMinutes < DebugModeDurationMinutes;
            }
        }


        #region Initialization Methods

        public static void Initialize()
        {
            try
            {
                if(IsInitialized)
                {
                    return;
                }

                string logFolder = CreateLogDirectory();
                DeleteOldLogFiles(logFolder, 5);
                IsInitialized = true;
                DebugLogToFile($"Successfully initialized {nameof(GGLogger)}.");
            }
            catch(Exception e)
            {
                ForceLogToFile($"Error initializing {nameof(GGLogger)}: {e.Message}");
                ForceLogToFile(e.StackTrace);
            }
        }


        /// <summary>
        /// Creates the output log directory, if it does not already exist.
        /// </summary>
        private static string CreateLogDirectory()
        {
            string result = Path.GetFullPath(LogDirectory);
            if (false == Directory.Exists(result))
            {
                Directory.CreateDirectory(result);
                ForceLogToFile($"Log directory {result} created");
            }
            return result;
        }


        /// <summary>
        /// Examines all log files in the specified folder, deleting
        /// any that are older than the specified maximum of days.
        /// </summary>
        private static void DeleteOldLogFiles(string logFolder, int maximumAgeDays)
        {
            ForceLogToFile("Deleting old log files...");
            DateTime now = DateTime.Now;
            string[] files = Directory.GetFiles(logFolder, $"*.{LogFileExtension}");
            if(files.Length == 0)
            {
                ForceLogToFile("No log files found in directory.");
                return;
            }

            int filesDeleted = 0;
            foreach (string file in files)
            {
                FileInfo fileInfo = new(file);
                var timeSinceLastWrite = (now - fileInfo.LastWriteTime);
                if (timeSinceLastWrite.Days > maximumAgeDays)
                {
                    File.Delete(file);
                    ForceLogToFile($"Log {file} deleted");
                    filesDeleted++;
                }
            }
            ForceLogToFile($"Successfully deleted {filesDeleted} old file(s).");
        }

        #endregion


        public static void EnableDebugLogging()
        {
            LogToFile($"Debug logging enabled for the next {DebugModeDurationMinutes} minutes");
            DebugModeStart = DateTime.Now;
        }


        public static void DisableDebugLogging()
        {
            if(false == IsInDebugMode)
            {
                return;
            }

            LogToFile("Debug logging cancelled.");
            DebugModeStart = DateTime.MinValue;
        }


        public static void ToggleDebugLogging()
        {
            if(IsInDebugMode)
            {
                DisableDebugLogging();
            }
            else
            {
                EnableDebugLogging();
            }
        }


        #region Logging Methods


        public static void LogToAll(object? message)
        {
            CheckIfInitialized();
            WriteToFile(message);
            WriteToConsole(message);
        }


        public static void LogToFile(object? message)
        {
            CheckIfInitialized();
            WriteToFile(message);
        }


        public static void LogException(string message, Exception exception)
        {
            CheckIfInitialized();
            string errorMessage = $"{message}: {exception.Message}";
            LogToAll(errorMessage);
            WriteToFile(exception.StackTrace);
        }


        public static void LogToConsole(object? message)
        {
            CheckIfInitialized();
            WriteToConsole(message);
        }


        private static void WriteToFile(object? message)
        {
            DateTime timeStamp = DateTime.Now;
            string logMessage = $"[{timeStamp:MM/dd HH:mm:ss.fff}] - {message}";
            string filePath = $"{LogDirectory}/{timeStamp:yyyy-MM-dd}.{LogFileExtension}";
            File.AppendAllLines(filePath, [logMessage]);
        }


        private static void WriteToConsole(object? message)
        {
            Console.WriteLine(message);
        }

        #endregion


        #region Debug Logging Methods

        public static void DebugLogToAll(object? message)
        {
            if (false == IsInDebugMode)
            {
                return;
            }

            LogToAll(message);
        }


        public static void DebugLogToConsole(object message)
        {
            if(false == IsInDebugMode)
            {
                return;
            }

            LogToConsole(message);
        }


        public static void DebugLogToFile(object message)
        {
            if(false == IsInDebugMode)
            {
                return;
            }

            LogToFile(message);
        }

        #endregion


        #region Helper Methods

        private static void CheckIfInitialized()
        {
            if(IsInitialized)
            {
                return;
            }

            Initialize();
        }


        /// <summary>
        /// Writes a message to the log file without checking if the logger is initialized.
        /// </summary>
        private static void ForceLogToFile(object? message)
        {
            CreateLogDirectory();
            DateTime timeStamp = DateTime.Now;
            string logMessage = $"[{timeStamp:MM/dd HH:mm:ss.fff}] - {message}";
            string filePath = $"{LogDirectory}/{timeStamp:yyyy-MM-dd}.log";
            File.AppendAllLines(filePath, [logMessage]);
        }

        #endregion
    }
}
