using System;
using System.Collections.Generic;
using System.Threading;
#if WINDOWS_BLE
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Devices.Enumeration;
using Windows.Foundation;
using Windows.Storage.Streams;
#endif

namespace BattDockLogi
{
    // Only connected, paired peripherals. No pairing, radio changes or active discovery.
    static class BluetoothBattery
    {
        public static List<LogiDevice> Scan()
        {
#if WINDOWS_BLE
            try { return ReadConnected(); }
            catch (Exception ex) { Log.Write("Bluetooth LE: " + ex.GetBaseException().Message); }
#else
            Log.Write("Bluetooth LE: Windows metadata unavailable at build time");
#endif
            return new List<LogiDevice>();
        }

#if WINDOWS_BLE
        static readonly Guid ServiceId = new Guid("0000180f-0000-1000-8000-00805f9b34fb");
        static readonly Guid LevelId = new Guid("00002a19-0000-1000-8000-00805f9b34fb");

        // Runs on a separate MTA thread. Bound each OS call even if a peripheral stops responding.
        static T Wait<T>(IAsyncOperation<T> operation)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                while (operation.Status == AsyncStatus.Started)
                {
                    if (watch.ElapsedMilliseconds >= 5000)
                    {
                        operation.Cancel();
                        throw new TimeoutException();
                    }
                    Thread.Sleep(25);
                }
                return operation.GetResults();
            }
            finally { if (operation.Status != AsyncStatus.Started) operation.Close(); }
        }

        static List<LogiDevice> ReadConnected()
        {
            var devices = new List<LogiDevice>();
            string selector = BluetoothLEDevice.GetDeviceSelectorFromPairingState(true);
            foreach (var info in Wait(DeviceInformation.FindAllAsync(selector, new[] { "System.Devices.Aep.IsConnected" })))
            {
                object connected;
                if (!info.Properties.TryGetValue("System.Devices.Aep.IsConnected", out connected) ||
                    !true.Equals(connected)) continue;
                try
                {
                    using (var device = Wait(BluetoothLEDevice.FromIdAsync(info.Id)))
                    {
                        if (device == null || device.ConnectionStatus != BluetoothConnectionStatus.Connected) continue;
                        int level = ReadLevel(device);
                        if (level < 0) continue;
                        string name = string.IsNullOrWhiteSpace(info.Name) ? "Bluetooth LE" : info.Name;
                        devices.Add(new LogiDevice {
                            Id = "ble-" + device.BluetoothAddress.ToString("X12"),
                            Name = name, Connection = "Bluetooth LE", Connected = true, LastSeen = DateTime.UtcNow,
                            Battery = new BatteryReading { Percent = level }
                        });
                    }
                }
                catch (Exception ex) { Log.Write("Bluetooth LE read: " + ex.GetBaseException().Message); }
            }
            return devices;
        }

        static int ReadLevel(BluetoothLEDevice device)
        {
            var result = Wait(device.GetGattServicesForUuidAsync(ServiceId));
            if (result.Status != GattCommunicationStatus.Success) return -1;
            try
            {
                foreach (var service in result.Services)
                {
                    var levels = Wait(service.GetCharacteristicsForUuidAsync(LevelId));
                    if (levels.Status != GattCommunicationStatus.Success) continue;
                    foreach (var level in levels.Characteristics)
                    {
                        if ((level.CharacteristicProperties & GattCharacteristicProperties.Read) == 0) continue;
                        var read = Wait(level.ReadValueAsync(BluetoothCacheMode.Uncached));
                        if (read.Status != GattCommunicationStatus.Success || read.Value == null || read.Value.Length != 1) continue;
                        using (var reader = DataReader.FromBuffer(read.Value))
                        {
                            int percent = reader.ReadByte();
                            if (percent <= 100) return percent;
                        }
                    }
                }
            }
            finally { foreach (var service in result.Services) service.Dispose(); }
            return -1;
        }
#endif
    }
}
