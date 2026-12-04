using System;
public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        bool signedType = false;
        int numOfBytes;
        byte[] bytes;
        byte[] convertedBytes = new byte[9];
        if(reading < int.MinValue)
        {
            bytes = BitConverter.GetBytes(reading);
            signedType = true;
            numOfBytes = 8;
        }
        else if(reading < short.MinValue)
        {
            bytes = BitConverter.GetBytes((int)reading);
            signedType = true;
            numOfBytes = 4;
        }
        else if(reading < ushort.MinValue)
        {
            bytes = BitConverter.GetBytes((short)reading);
            signedType = true;
            numOfBytes = 2;
        }
        else if(reading <= ushort.MaxValue)
        {
            bytes = BitConverter.GetBytes((ushort)reading);
            signedType = false;
            numOfBytes = 2;
        }
        else if(reading <= int.MaxValue)
        {
            bytes = BitConverter.GetBytes((int)reading);
            signedType = true;
            numOfBytes = 4;
        }
        else if(reading <= uint.MaxValue)
        {
            bytes = BitConverter.GetBytes((uint)reading);
            signedType = false;
            numOfBytes = 4;
        }
        else
        {
            bytes = BitConverter.GetBytes(reading);
            signedType = true;
            numOfBytes = 8;
        }
        if(signedType)
        {
            convertedBytes[0] = (byte)((int)256 - numOfBytes);
        }
        else
        {
            convertedBytes[0] = (byte)numOfBytes;     
        }
    
        for(int i = 1; i <= numOfBytes; i++)
        {
            convertedBytes[i] = bytes[i - 1];
        }
        
        return convertedBytes;
    }
    public static long FromBuffer(byte[] buffer)
    {
        if(buffer[0] < 1 || buffer[0] > 8 && buffer[0] < 248)
            return 0;
        
        bool signedType = buffer[0] >= 248 && buffer[0] <= 256;
        int numOfBytes;
        
        if(signedType)
            numOfBytes = 256 - buffer[0];
        else
            numOfBytes = buffer[0];
        byte[] newArray = new byte[numOfBytes];
        Array.Copy(buffer, 1, newArray, 0, numOfBytes);
        if(signedType && numOfBytes == 2)
            return BitConverter.ToInt16(newArray);
        if(signedType && numOfBytes == 4)
            return BitConverter.ToInt32(newArray);
        if(signedType && numOfBytes == 8)
            return BitConverter.ToInt64(newArray);
        if(!signedType && numOfBytes == 2)
            return BitConverter.ToUInt16(newArray);
        if(!signedType && numOfBytes == 4)
            return BitConverter.ToUInt32(newArray);
        if(!signedType && numOfBytes == 8)
            return BitConverter.ToInt64(newArray);
            
        return 0;
    }
}
