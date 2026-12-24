using System;
using System.IO;
using System.Security.Cryptography;

public static class SimpleEncryptor
{
	private static readonly byte[] Key = new byte[32]
	{
		0xD9, 0x40, 0x84, 0x0D, 0x5A, 0xE7, 0xC7, 0x90,
		0x7B, 0x09, 0x24, 0x37, 0xBC, 0x0C, 0x5B, 0x44,
		0xAA, 0xF7, 0x0E, 0x27, 0x3E, 0x12, 0xD0, 0xFB,
		0x4D, 0xA2, 0xB8, 0xC7, 0x67, 0xCC, 0x91, 0x1D
	};

	private static readonly byte[] IV = new byte[16]
	{
		0x37, 0x86, 0x4E, 0xF1, 0x5C, 0x24, 0xBC, 0x0A,
		0xCB, 0xC6, 0x0E, 0x39, 0x78, 0xEF, 0x1F, 0x06
	};

	public static string Encrypt(string plainText)
	{
		using Aes aes = Aes.Create();
		aes.Key = Key;
		aes.IV = IV;
		using ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		using StreamWriter streamWriter = new StreamWriter(stream);
		streamWriter.Write(plainText);
		streamWriter.Flush();
		stream.FlushFinalBlock();
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public static string Decrypt(string encryptedText)
	{
		byte[] buffer = Convert.FromBase64String(encryptedText);
		using Aes aes = Aes.Create();
		aes.Key = Key;
		aes.IV = IV;
		using ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
		using MemoryStream stream = new MemoryStream(buffer);
		using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
		using StreamReader streamReader = new StreamReader(stream2);
		return streamReader.ReadToEnd();
	}
}
