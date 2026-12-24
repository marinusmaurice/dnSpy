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
using System.IO;
using dnlib.PE;
using dnSpy.Documents.Containers;

namespace dndbg.Engine {
	/// <summary>
	/// The assemblies in the process' exe if it's a .NET single-file app. The runtime loads them from memory. They get
	/// the same module id as when the exe is opened in dnSpy, so eg. breakpoints work in both.
	/// </summary>
	sealed class BundledModules {
		readonly Dictionary<string, string> filenames;
		readonly HashSet<string> used;

		BundledModules(Dictionary<string, string> filenames) {
			this.filenames = filenames;
			used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}

		public static BundledModules Create(string exeFilename) {
			var filenames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			try {
				if (File.Exists(exeFilename)) {
					using (var peImage = new PEImage(exeFilename)) {
						var entries = SingleFileBundle.TryRead(peImage.DataReaderFactory);
						if (entries is not null) {
							foreach (var entry in entries) {
								// Files in folders are satellite assemblies, they have no code
								if (entry.Type == BundleFileType.Assembly && entry.RelativePath.IndexOfAny(new[] { '/', '\\' }) < 0)
									filenames[entry.RelativePath] = exeFilename + Path.DirectorySeparatorChar + entry.RelativePath;
							}
						}
					}
				}
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is BadImageFormatException) {
			}
			return new BundledModules(filenames);
		}

		/// <summary>
		/// Gets the bundled module's filename (<c>exe\file in the exe</c>, same as dnSpy's documents) or null if it's some
		/// other module. A bundled assembly is only loaded once: another module with the same name is from somewhere else.
		/// </summary>
		public string? TryGetFilename(string moduleName) =>
			filenames.TryGetValue(moduleName, out var filename) && used.Add(moduleName) ? filename : null;
	}
}
