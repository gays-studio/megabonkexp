using Cpp2IlInjected;

public static class SimpleEncryptor
{
	private static readonly byte[] Key;

	private static readonly byte[] IV;

	public static string Encrypt(string plainText)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B9A9F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static string Decrypt(string encryptedText)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BA3F2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	static SimpleEncryptor()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21BAC44) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}
