/*
    Copyright (C) 2026- marinusmaurice@outlook.com

    This file is part of dnSpy

    dnSpy is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    dnSpy is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with dnSpy.  If not, see <http://www.gnu.org/licenses/>.
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using dnSpy.Contracts.App;
using dnSpy.Debugger.DotNet.CorDebug.Utilities;

namespace dndbg.Engine {
	enum LibraryProviderIndexType {
		Unknown = 0,
		/// <summary>The timestamp and size are the requested library's</summary>
		Identity = 1,
		/// <summary>The timestamp and size are the runtime's (coreclr)</summary>
		Runtime = 2,
	}

	[ComImport, Guid("DE3AAB18-46A0-48B4-BF0D-2C336E69EA1B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	interface ICLRDebuggingLibraryProvider3 {
		[PreserveSig]
		int ProvideWindowsLibrary([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string? runtimeModule, LibraryProviderIndexType indexType, uint timestamp, uint sizeOfImage, out IntPtr resolvedModulePath);
		[PreserveSig]
		int ProvideUnixLibrary([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string? runtimeModule, LibraryProviderIndexType indexType, IntPtr buildId, int buildIdSize, out IntPtr resolvedModulePath);
	}

	/// <summary>
	/// Finds the runtime's debugger libraries (<c>mscordbi.dll</c>, <c>mscordaccore.dll</c>) if they're not next to the
	/// runtime. A self-contained single-file app has the runtime in its exe but not these files. They must be from the
	/// same build as the runtime: dbgshim gets their timestamp and size from the exe.
	/// </summary>
	sealed class CoreCLRLibraryProvider : ICLRDebuggingLibraryProvider3 {
		const int S_OK = 0;
		const int E_FAIL = unchecked((int)0x80004005);
		const int E_NOTIMPL = unchecked((int)0x80004001);
		const string symbolServer = "https://msdl.microsoft.com/download/symbols";

		/// <summary>
		/// Names of the files that weren't found
		/// </summary>
		public List<string> MissingFiles { get; } = new List<string>();

		int ICLRDebuggingLibraryProvider3.ProvideWindowsLibrary(string fileName, string? runtimeModule, LibraryProviderIndexType indexType, uint timestamp, uint sizeOfImage, out IntPtr resolvedModulePath) {
			resolvedModulePath = IntPtr.Zero;
			try {
				// It's used in file names and a URL
				if (indexType == LibraryProviderIndexType.Identity && Path.GetFileName(fileName) == fileName) {
					var path = Find(fileName, timestamp, sizeOfImage) ?? Download(fileName, timestamp, sizeOfImage);
					if (path is not null) {
						// dbgshim frees it
						resolvedModulePath = Marshal.StringToCoTaskMemUni(path);
						return S_OK;
					}
				}
			}
			catch (Exception ex) {
				Debug.WriteLine($"Couldn't get {fileName}: {ex}");
			}
			MissingFiles.Add(fileName);
			return E_FAIL;
		}

		int ICLRDebuggingLibraryProvider3.ProvideUnixLibrary(string fileName, string? runtimeModule, LibraryProviderIndexType indexType, IntPtr buildId, int buildIdSize, out IntPtr resolvedModulePath) {
			resolvedModulePath = IntPtr.Zero;
			return E_NOTIMPL;
		}

		static string GetKey(uint timestamp, uint sizeOfImage) => timestamp.ToString("X8") + sizeOfImage.ToString("x");

		static string GetCachedFilename(string fileName, uint timestamp, uint sizeOfImage) =>
			Path.Combine(AppDirectories.LocalDataDirectory, "DebuggerLibraries", fileName, GetKey(timestamp, sizeOfImage), fileName);

		static string? Find(string fileName, uint timestamp, uint sizeOfImage) {
			foreach (var path in GetCandidates(fileName, timestamp, sizeOfImage)) {
				if (IsMatch(path, timestamp, sizeOfImage) && IsSignedByMicrosoft(path))
					return path;
			}
			return null;
		}

		static IEnumerable<string> GetCandidates(string fileName, uint timestamp, uint sizeOfImage) {
			yield return GetCachedFilename(fileName, timestamp, sizeOfImage);

			// Installed runtimes
			foreach (var baseDir in DotNetHelpers.GetDotNetBaseDirCandidates()) {
				foreach (var dir in GetDirectories(baseDir.Trim(), Path.Combine("shared", "Microsoft.NETCore.App")))
					yield return Path.Combine(dir, fileName);
			}

			// The runtime packs the .NET SDK uses when it publishes self-contained apps
			var arch = IntPtr.Size == 4 ? "x86" : "x64";
			var packages = Environment.GetEnvironmentVariable("NUGET_PACKAGES");
			if (string2.IsNullOrEmpty(packages))
				packages = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
			foreach (var dir in GetDirectories(packages, "microsoft.netcore.app.runtime.win-" + arch))
				yield return Path.Combine(dir, "runtimes", "win-" + arch, "native", fileName);
		}

		static string[] GetDirectories(string baseDir, string name) {
			try {
				var dir = Path.Combine(baseDir, name);
				if (Path.IsPathRooted(dir) && Directory.Exists(dir))
					return Directory.GetDirectories(dir);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) {
			}
			return Array.Empty<string>();
		}

		static bool IsMatch(string path, uint timestamp, uint sizeOfImage) {
			try {
				if (!File.Exists(path))
					return false;
				using (var reader = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))) {
					reader.BaseStream.Position = 0x3C;
					uint peOffset = reader.ReadUInt32();
					reader.BaseStream.Position = peOffset;
					if (reader.ReadUInt32() != 0x4550)
						return false;
					reader.BaseStream.Position = peOffset + 8;
					if (reader.ReadUInt32() != timestamp)
						return false;
					// It's at the same offset in 32-bit and 64-bit files
					reader.BaseStream.Position = peOffset + 0x18 + 0x38;
					return reader.ReadUInt32() == sizeOfImage;
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) {
				return false;
			}
		}

		// Only the file's name, timestamp and size are sent
		static string? Download(string fileName, uint timestamp, uint sizeOfImage) {
			var url = $"{symbolServer}/{fileName}/{GetKey(timestamp, sizeOfImage)}/{fileName}";
			byte[] data;
			using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) }) {
				// Task.Run: this thread has a dispatcher
				data = Task.Run(() => client.GetByteArrayAsync(url)).GetAwaiter().GetResult();
			}

			var path = GetCachedFilename(fileName, timestamp, sizeOfImage);
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			var tempPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try {
				File.WriteAllBytes(tempPath, data);
				// It gets loaded into this process so it must be Microsoft's file
				if (!IsMatch(tempPath, timestamp, sizeOfImage) || !IsSignedByMicrosoft(tempPath))
					return null;
				File.Copy(tempPath, path, overwrite: true);
				return path;
			}
			finally {
				File.Delete(tempPath);
			}
		}

		static bool IsSignedByMicrosoft(string path) {
			if (!HasValidSignature(path))
				return false;
			try {
#pragma warning disable SYSLIB0057 // X509CertificateLoader can't get the certificate of a signed file
				using (var cert = new X509Certificate2(X509Certificate.CreateFromSignedFile(path))) {
#pragma warning restore SYSLIB0057
					foreach (var part in cert.SubjectName.Format(true).Split('\n')) {
						if (part.Trim() == "O=Microsoft Corporation")
							return true;
					}
				}
			}
			catch (System.Security.Cryptography.CryptographicException) {
			}
			return false;
		}

		static unsafe bool HasValidSignature(string path) {
			fixed (char* pPath = path) {
				var fileInfo = new WINTRUST_FILE_INFO {
					cbStruct = (uint)sizeof(WINTRUST_FILE_INFO),
					pcwszFilePath = pPath,
				};
				var data = new WINTRUST_DATA {
					cbStruct = (uint)sizeof(WINTRUST_DATA),
					dwUIChoice = 2,				// WTD_UI_NONE
					fdwRevocationChecks = 0,	// WTD_REVOKE_NONE
					dwUnionChoice = 1,			// WTD_CHOICE_FILE
					pFile = &fileInfo,
					dwStateAction = 0,			// WTD_STATEACTION_IGNORE
				};
				// WINTRUST_ACTION_GENERIC_VERIFY_V2
				var action = new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
				return WinVerifyTrust(new IntPtr(-1), ref action, &data) == 0;
			}
		}

		unsafe struct WINTRUST_FILE_INFO {
			public uint cbStruct;
			public char* pcwszFilePath;
			public IntPtr hFile;
			public IntPtr pgKnownSubject;
		}

		unsafe struct WINTRUST_DATA {
			public uint cbStruct;
			public IntPtr pPolicyCallbackData;
			public IntPtr pSIPClientData;
			public uint dwUIChoice;
			public uint fdwRevocationChecks;
			public uint dwUnionChoice;
			public WINTRUST_FILE_INFO* pFile;
			public uint dwStateAction;
			public IntPtr hWVTStateData;
			public IntPtr pwszURLReference;
			public uint dwProvFlags;
			public uint dwUIContext;
			public IntPtr pSignatureSettings;
		}

		[DllImport("wintrust.dll", ExactSpelling = true)]
		static extern unsafe int WinVerifyTrust(IntPtr hwnd, ref Guid pgActionID, WINTRUST_DATA* pWVTData);
	}
}
