using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Rewired.Utils.Libraries.CLZF2;
using UnityEngine;

namespace Rewired.Data
{
	public class UserDataStore_File : UserDataStore_KeyValue
	{
		private sealed class DataStore : IDataStore
		{
			private Dictionary<string, object> _data;

			private readonly string _absFilePath;

			private IDataHandler _dataHandler;

			public DataStore(string fileName, string absDirectory, IDataHandler dataHandler)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C76B3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
			}

			public bool TryGetValue(string key, out object value)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7B1F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}

			public bool SetValue(string key, object value)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7BA4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}

			public bool Save()
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7C15) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public bool Load()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C78F6) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public bool Clear()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C7D97) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		private sealed class LocalFileDataHandler : IDataHandler
		{
			private readonly Func<DataFormat> _dataFormatDelegate;

			private readonly Codec _codec;

			public LocalFileDataHandler(Func<DataFormat> dataFormatDelegate, Codec codec)
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C7487) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			public bool Load(string absoluteFilePath, out string data)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7F39) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}

			public bool Save(string absoluteFilePath, string data)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C8184) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}

			public bool Clear(string absoluteFilePath)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C83BF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
			}
		}

		private abstract class Codec
		{
			public abstract byte[] Encode(string @string);

			public abstract string Decode(byte[] data);
		}

		private sealed class UTF8Text : Codec
		{
			public override byte[] Encode(string @string)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C84C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public override string Decode(byte[] data)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C84F6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		private sealed class CLZF2 : Codec
		{
			private readonly Rewired.Utils.Libraries.CLZF2.CLZF2 _cLZF2;

			public CLZF2()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21C7417) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}

			public override byte[] Encode(string @string)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C852D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}

			public override string Decode(byte[] data)
			{
				throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C857D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
			}
		}

		public interface IDataHandler
		{
			bool Load(string absoluteFilePath, out string data);

			bool Save(string absoluteFilePath, string data);

			bool Clear(string absoluteFilePath);
		}

		public enum DataFormat
		{
			Text = 0,
			Binary = 1
		}

		private static readonly string thisScriptName;

		private const string logPrefix = "Rewired: ";

		private const string defaultExtensionText = ".json";

		private const string defaultExtensionBinary = ".bin";

		private const string defaultFileName = "RewiredSaveData.json";

		[Tooltip("The data file name. Changing this will make saved data already stored with the old file name no longer accessible.")]
		[SerializeField]
		private string _fileName;

		[Tooltip("Determines if the file should be stored as binary or text. Changing this will make saved data already stored no longer accessible.")]
		[SerializeField]
		private DataFormat _dataFormat;

		[NonSerialized]
		private string __directory;

		[NonSerialized]
		private DataStore _dataStore;

		[NonSerialized]
		private IDataHandler __dataHandler;

		[NonSerialized]
		private bool _initialized;

		public string directory
		{
			get
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C1CE7) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C1C44) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public string fileName
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C7294) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C1C74) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public DataFormat dataFormat
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C72A3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21C1CAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
		}

		protected IDataHandler dataHandler
		{
			get
			{
				throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21C7303) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}
			set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21C7524) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		protected override IDataStore dataStore
		{
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21C7554) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		protected virtual void SetInitialValues()
		{
		}

		protected override void OnInitialize()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C7584) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void OnDataSourceChanged()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C71BA) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public UserDataStore_File()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21C1E35) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static UserDataStore_File()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21C7834) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}
	}
}
