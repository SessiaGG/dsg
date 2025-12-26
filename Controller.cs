using System;
using System.Collections.Generic;
using System.IO;

namespace ExamSulemanov
{
    public static class Controller
    {
        public static void Update(DateTime currentTime)
        {
            RecordHumidityToDatabase(currentTime);
            CheckAndControlWatering(currentTime);
            UpdateHumidity(currentTime);
            UpdateWatering(currentTime); 
        }
        private static void RecordHumidityToDatabase(DateTime currentTime)
        {
            if (currentTime - Model.lastHumidityRecord >= TimeSpan.FromMinutes(10))
            {
                Model.lastHumidityRecord = currentTime;
                string record = $"{currentTime:HH:mm:ss} - Влажность почвы: {Math.Round(Model.SoilHumidity, 2)}%";
                Model.databaseLog.Add(record);
                Model.LastDatabaseRecord = record;
                Model.LogToFile(record);
            }
        }
        private static void CheckAndControlWatering(DateTime currentTime)
        {
            if (Model.SoilHumidity > Model.MAX_HUMIDITY && Model.isWateringNow)
            {
                StopWatering(currentTime, "Превышена максимальная влажность (45%)");
                return;
            }
            if (Model.isWateringNow)
            {
                DateTime wateringEnd = Model.lastWateringStart.AddMinutes(Model.wateringDuration);
                if (currentTime >= wateringEnd)
                {
                    StopWatering(currentTime, $"Завершение полива ({Model.wateringReason})");
                }
                return;
            }
            bool shouldWater = false;
            string reason = "";

            if (Model.SoilHumidity < Model.MIN_HUMIDITY)
            {
                shouldWater = true;
                reason = "Низкая влажность почвы";
            }
            if (IsHourlyWateringTime(currentTime))
            {
                shouldWater = true;
                reason = "Ежечасный полив";
            }
            if (IsDailyWateringTime(currentTime))
            {
                shouldWater = true;
                reason = "Ежедневный полив в 6:00";
            }
            if (shouldWater)
            {
                StartWatering(currentTime, reason);
            }
        }
        private static bool IsHourlyWateringTime(DateTime currentTime)
        {
            if (currentTime.Hour >= 6 && currentTime.Hour <= 20)
            {
                if (currentTime.Minute == 0)
                {
                    if (Model.lastHourlyWatering == DateTime.MinValue ||
                        currentTime - Model.lastHourlyWatering >= TimeSpan.FromHours(1))
                    {
                        Model.lastHourlyWatering = currentTime;
                        return true;
                    }
                }
            }
            return false;
        }
        private static bool IsDailyWateringTime(DateTime currentTime)
        {
            if (currentTime.Hour == 6 && currentTime.Minute == 0)
            {
                if (Model.lastDailyWatering == DateTime.MinValue ||
                    currentTime.Date > Model.lastDailyWatering.Date)
                {
                    Model.lastDailyWatering = currentTime;
                    return true;
                }
            }
            return false;
        }
        private static void StartWatering(DateTime currentTime, string reason)
        {
            Model.isWateringNow = true;
            Model.lastWateringStart = currentTime;
            Model.wateringReason = reason;

            if (reason == "Ежедневный полив в 6:00")
            {
                Model.wateringDuration = 7.0;
            }
            else if (reason == "Ежечасный полив")
            {
                Model.wateringDuration = 10.0;
            }
            else
            {
                Model.wateringDuration = 5.0;
            }
            Model.IsPumpOn = true;
            Model.IsValveOpen = true;
            bool isOddDay = currentTime.Day % 2 == 1;
            bool isSevenAM = currentTime.Hour == 7 && currentTime.Minute == 0;
            if (isOddDay && isSevenAM)
            {
                Model.Dozator_ud_2 = true;
            }
            else
            {
                Model.Dozator_ud_2 = false;
            }
            Model.CurrentAction = $"Полив: {reason} ({Model.wateringDuration} мин)";
        }
        private static void StopWatering(DateTime currentTime, string reason)
        {
            Model.isWateringNow = false;
            Model.IsPumpOn = false;
            Model.IsValveOpen = false;
            Model.Dozator_ud_2 = false;

            Model.CurrentAction = "Ожидание";
        }
        private static void UpdateHumidity(DateTime currentTime)
        {
            if (!Model.isWateringNow)
            {
                Model.SoilHumidity -= Model.HUMIDITY_DECREASE_PER_MINUTE;
                if (Model.SoilHumidity < 0) Model.SoilHumidity = 0;
            }
        }
        private static void UpdateWatering(DateTime currentTime)
        {
            if (Model.isWateringNow)
            {
                Model.SoilHumidity += Model.HUMIDITY_INCREASE_PER_MINUTE;
                Model.Rash_vody += Model.WATER_FLOW_RATE / 60.0;

                if (Model.Dozator_ud_2)
                {
                    Model.FertilizerUsed += Model.FERTILIZER_FLOW_RATE / 60.0;
                }

                if (Model.SoilHumidity > Model.MAX_HUMIDITY)
                {
                    Model.SoilHumidity = Model.MAX_HUMIDITY;
                }
            }
        }
        public static string GetNextWateringInfo(DateTime currentTime)
        {
            if (Model.SoilHumidity < Model.MIN_HUMIDITY)
            {
                return "Немедленно (низкая влажность)";
            }
            DateTime nextHour = currentTime.AddHours(1);
            nextHour = new DateTime(nextHour.Year, nextHour.Month, nextHour.Day, nextHour.Hour, 0, 0);
            if (nextHour.Hour >= 6 && nextHour.Hour <= 20)
            {
                TimeSpan timeToNext = nextHour - currentTime;
                int minutes = (int)timeToNext.TotalMinutes;
                return $"Через {minutes} мин (ежечасный)";
            }
            DateTime nextSixAM = currentTime.Date.AddDays(1).AddHours(6);
            TimeSpan timeToSixAM = nextSixAM - currentTime;
            int minutesToSix = (int)timeToSixAM.TotalMinutes;
            return $"Через {minutesToSix} мин (утренний)";
        }
    }
}