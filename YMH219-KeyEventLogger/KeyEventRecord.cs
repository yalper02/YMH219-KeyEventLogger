using System;

namespace YMH219_KeyEventLogger
{
    public class KeyEventRecord
    {
        public DateTime Timestamp { get; set; }
        public string EventType { get; set; }
        public string KeyCode { get; set; }
        public int KeyValue { get; set; }
        public string KeyChar { get; set; }

        public KeyEventRecord(string eventType, string keyCode, int keyValue, string keyChar)
        {
            Timestamp = DateTime.Now;
            EventType = eventType;
            KeyCode = keyCode;
            KeyValue = keyValue;
            KeyChar = keyChar;
        }

        public override string ToString()
        {
            string charPart = string.IsNullOrWhiteSpace(KeyChar) ? "-" : $"'{KeyChar}'";
            return $"[{Timestamp:HH:mm:ss.fff}] {EventType,-8} | Key: {KeyCode,-14} | Code: {KeyValue,-3} | Char: {charPart}";
        }
    }
}