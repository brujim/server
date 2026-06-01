using LoginServer.Security;
using LoginServer.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace LoginServer.Network;

public class Message
{
    public const int MaxBufferSize = 16384;
    public const int StartPosition = 4;

    public byte[] Data { get; set; } = new byte[MaxBufferSize];
    public int Position { get; set; } = StartPosition;
    public int Length { get; set; }

    private bool CanWrite(int length)
    {
        return Position + length <= MaxBufferSize;
    }

    private bool CanRead(int length)
    {
        return Position + length + StartPosition <= Length;
    }

    private void AddPaddingBytes(int count)
    {
        if (!CanWrite(count))
            return;

		for (var i = 0; i < count; i++)
			AddByte(Randomizer.Next(0, byte.MaxValue));
	}

    public void AddBytes(byte[] bytes, int count)
    {
        if (!CanWrite(count))
            return;

        Buffer.BlockCopy(bytes, 0, Data, Position, count);
		Position += count;
		Length += count;
	}

	public void AddByte(int value)
    {
        if (!CanWrite(1))
            return;

        Data[Position++] = (byte)value;
        Length++;
    }

    public void AddShort(int value)
    {
        if (!CanWrite(2))
            return;

        Data[Position++] = (byte)(value);
        Data[Position++] = (byte)(value >> 8);
        Length += 2;
    }

    public void AddInt(int value)
    {
        if (!CanWrite(4))
            return;

        Data[Position++] = (byte)(value);
        Data[Position++] = (byte)(value >> 8);
        Data[Position++] = (byte)(value >> 16);
        Data[Position++] = (byte)(value >> 24);
        Length += 4;
    }

    public void AddString(ReadOnlySpan<char> value)
    {
		if (!CanWrite(value.Length + 2))
			return;

		AddShort((short)value.Length);
		Encoding.ASCII.GetBytes(value, Data.AsSpan(Position, value.Length));
        Length += value.Length;
        Position += value.Length;
	}

    public byte ReadByte()
    {
        if (!CanRead(1))
            return 0;

        return Data[Position++];
    }

    public short ReadShort()
    {
        if (!CanRead(2))
            return 0;

        short value = (short)(Data[Position] | (Data[Position + 1] << 8));
        Position += 2;
        return value;
    }

    public int ReadInt()
    {
        if (!CanRead(4))
            return 0;

        int value = Data[Position] | (Data[Position + 1] << 8) | (Data[Position + 2] << 16) | (Data[Position + 3] << 24);
        Position += 4;
        return value;
    }

    public string ReadString()
    {
        short length = ReadShort();
        if (!CanRead(length))
            return string.Empty;

        string value = Encoding.ASCII.GetString(Data, Position, length);
        Position += length;
        return value;
    }

    public bool RSADecrypt()
    {
        RSA.DecryptAndReplace(Data, Position, Length - Position);
        return ReadByte() == 0x00;
	}

    public void XTEAEncrypt(uint[] keys)
    {
        var paddingBytes = Length % 8;
        if (paddingBytes != 0)
			AddPaddingBytes(8 - paddingBytes);

		XTEA.EncryptAndReplace(Data, 2, Length, 32, keys);
	}
}

