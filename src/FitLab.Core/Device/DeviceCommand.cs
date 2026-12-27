namespace FitLab.Core.Device;

public enum DeviceCommand : byte
{
    Hello = 0x01,
    ReadSettings = 0x02,
    WriteSettings = 0x03,
}
