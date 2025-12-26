using System;
using System.Collections.Generic;
using System.IO;

namespace ExamSulemanov
{
    public static class Model
    {
        public static double SoilHumidity = 30.0;
        public static double Rash_vody = 0.0;
        public static string CurrentAction = "Ожидание";
        public static string LastDatabaseRecord = "Нет записей";
        public static bool IsPumpOn = false;
        public static bool IsValveOpen = false;
        public static bool Dozator_ud_2 = false;
        public static DateTime lastHumidityRecord = DateTime.MinValue;
        public static DateTime lastWateringStart = DateTime.MinValue;
        public static DateTime lastHourlyWatering = DateTime.MinValue;
        public static DateTime lastDailyWatering = DateTime.MinValue;
        public static DateTime lastFertilizerUsage = DateTime.MinValue;
        public static bool isWateringNow = false;
        public static double wateringDuration = 0;
        public static string wateringReason = "";
        public static List<string> databaseLog = new List<string>();
        public const double WATER_FLOW_RATE = 10.0;
        public static double FertilizerUsed = 0.0;
        public const double FERTILIZER_FLOW_RATE = 2.0;
        public const double HUMIDITY_INCREASE_PER_MINUTE = 1.5;
        public const double HUMIDITY_DECREASE_PER_MINUTE = 0.2;
        public const double MAX_HUMIDITY = 45.0;
        public const double MIN_HUMIDITY = 30.0;
        private static string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "log.txt");
        public static void LogToFile(string message)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));
                File.AppendAllText(logFilePath, $"{message}\n");
            }
            catch { }
        }
    }
}