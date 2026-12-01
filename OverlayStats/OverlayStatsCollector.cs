using LibreHardwareMonitor.Hardware;
using System;
using System.Collections.Generic;
using System.Text;

namespace OverlayStats
{
    internal class OverlayStatsCollector
    {
        private Computer _computer;

        public OverlayStatsCollector()
        {
            _computer = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true,
                IsControllerEnabled = true
                // Можно включить и другие компоненты: IsMemoryEnabled, IsMotherboardEnabled и т.д.
            };
            _computer.Open();
        }

        // Этот "посетитель" нужен для обновления данных с датчиков
        private class UpdateVisitor : IVisitor
        {
            public void VisitComputer(IComputer computer) => computer.Traverse(this);
            public void VisitHardware(IHardware hardware)
            {
                hardware.Update();
                foreach (IHardware subHardware in hardware.SubHardware) subHardware.Accept(this);
            }
            public void VisitSensor(ISensor sensor) { }
            public void VisitParameter(IParameter parameter) { }
        }

        public void Update()
        {
            _computer.Accept(new UpdateVisitor());
        }

        // Пример метода для получения температуры CPU
        public float? GetCpuTemperature()
        {
            return _computer.Hardware
                .Where(h => h.HardwareType == HardwareType.Cpu)
                .SelectMany(h => h.Sensors)
                .FirstOrDefault(s => s.SensorType == SensorType.Temperature)?.Value;
        }

        public float? GetGpuTemperature()
        {
            return _computer.Hardware
                .Where(h => h.HardwareType == HardwareType.GpuNvidia)
                .SelectMany(h => h.Sensors)
                .FirstOrDefault(s => s.SensorType == SensorType.Temperature)?.Value;
        }

        // Пример метода для получения температуры GPU (включая Hotspot)
        public float? GetHotspotTemperature(string sensorName = "GPU Hot Spot")
        {
            return _computer.Hardware
                .Where(h => h.HardwareType == HardwareType.GpuNvidia || h.HardwareType == HardwareType.GpuAmd)
                .SelectMany(h => h.Sensors)
                .FirstOrDefault(s => s.SensorType == SensorType.Temperature && s.Name.Equals(sensorName, System.StringComparison.OrdinalIgnoreCase))?.Value;
        }

        public void Close()
        {
            _computer.Close();
        }
    }
}
