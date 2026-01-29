using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x02000195 RID: 405
	[ComVisible(true)]
	[FileIOPermission(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[Serializable]
	public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
	{
		// Token: 0x060018B4 RID: 6324 RVA: 0x00050CA4 File Offset: 0x0004EEA4
		protected FileSystemInfo()
		{
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00050CC0 File Offset: 0x0004EEC0
		protected FileSystemInfo(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.FullPath = Path.GetFullPathInternal(info.GetString("FullPath"));
			this.OriginalPath = info.GetString("OriginalPath");
			this._dataInitialised = -1;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00050D21 File Offset: 0x0004EF21
		[SecurityCritical]
		internal void InitializeFrom(ref Win32Native.WIN32_FIND_DATA findData)
		{
			this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
			this._data.PopulateFrom(ref findData);
			this._dataInitialised = 0;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x00050D42 File Offset: 0x0004EF42
		public virtual string FullName
		{
			[SecuritySafeCritical]
			get
			{
				FileIOPermission.QuickDemand(FileIOPermissionAccess.PathDiscovery, this.FullPath, false, true);
				return this.FullPath;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00050D58 File Offset: 0x0004EF58
		internal virtual string UnsafeGetFullName
		{
			[SecurityCritical]
			get
			{
				FileIOPermission.QuickDemand(FileIOPermissionAccess.PathDiscovery, this.FullPath, false, true);
				return this.FullPath;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00050D70 File Offset: 0x0004EF70
		public string Extension
		{
			get
			{
				int length = this.FullPath.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = this.FullPath[num];
					if (c == '.')
					{
						return this.FullPath.Substring(num, length - num);
					}
					if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar || c == Path.VolumeSeparatorChar)
					{
						break;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060018BA RID: 6330
		public abstract string Name { get; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060018BB RID: 6331
		public abstract bool Exists { get; }

		// Token: 0x060018BC RID: 6332
		public abstract void Delete();

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x00050DD4 File Offset: 0x0004EFD4
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x00050DEF File Offset: 0x0004EFEF
		public DateTime CreationTime
		{
			get
			{
				return this.CreationTimeUtc.ToLocalTime();
			}
			set
			{
				this.CreationTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x00050E00 File Offset: 0x0004F000
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x00050E56 File Offset: 0x0004F056
		[ComVisible(false)]
		public DateTime CreationTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.ftCreationTime.ToTicks());
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetCreationTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetCreationTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x00050E84 File Offset: 0x0004F084
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x00050E9F File Offset: 0x0004F09F
		public DateTime LastAccessTime
		{
			get
			{
				return this.LastAccessTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastAccessTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x00050EB0 File Offset: 0x0004F0B0
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x00050F06 File Offset: 0x0004F106
		[ComVisible(false)]
		public DateTime LastAccessTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.ftLastAccessTime.ToTicks());
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastAccessTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastAccessTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x00050F34 File Offset: 0x0004F134
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x00050F4F File Offset: 0x0004F14F
		public DateTime LastWriteTime
		{
			get
			{
				return this.LastWriteTimeUtc.ToLocalTime();
			}
			set
			{
				this.LastWriteTimeUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x00050F60 File Offset: 0x0004F160
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x00050FB6 File Offset: 0x0004F1B6
		[ComVisible(false)]
		public DateTime LastWriteTimeUtc
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return DateTime.FromFileTimeUtc(this._data.ftLastWriteTime.ToTicks());
			}
			set
			{
				if (this is DirectoryInfo)
				{
					Directory.SetLastWriteTimeUtc(this.FullPath, value);
				}
				else
				{
					File.SetLastWriteTimeUtc(this.FullPath, value);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00050FE1 File Offset: 0x0004F1E1
		[SecuritySafeCritical]
		public void Refresh()
		{
			this._dataInitialised = File.FillAttributeInfo(this.FullPath, ref this._data, false, false);
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00050FFC File Offset: 0x0004F1FC
		// (set) Token: 0x060018CB RID: 6347 RVA: 0x00051048 File Offset: 0x0004F248
		public FileAttributes Attributes
		{
			[SecuritySafeCritical]
			get
			{
				if (this._dataInitialised == -1)
				{
					this._data = default(Win32Native.WIN32_FILE_ATTRIBUTE_DATA);
					this.Refresh();
				}
				if (this._dataInitialised != 0)
				{
					__Error.WinIOError(this._dataInitialised, this.DisplayPath);
				}
				return (FileAttributes)this._data.fileAttributes;
			}
			[SecuritySafeCritical]
			set
			{
				FileIOPermission.QuickDemand(FileIOPermissionAccess.Write, this.FullPath, false, true);
				if (!Win32Native.SetFileAttributes(this.FullPath, (int)value))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error == 87)
					{
						throw new ArgumentException(Environment.GetResourceString("Arg_InvalidFileAttrs"));
					}
					if (lastWin32Error == 5)
					{
						throw new ArgumentException(Environment.GetResourceString("UnauthorizedAccess_IODenied_NoPathName"));
					}
					__Error.WinIOError(lastWin32Error, this.DisplayPath);
				}
				this._dataInitialised = -1;
			}
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x000510B8 File Offset: 0x0004F2B8
		[SecurityCritical]
		[ComVisible(false)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			FileIOPermission.QuickDemand(FileIOPermissionAccess.PathDiscovery, this.FullPath, false, true);
			info.AddValue("OriginalPath", this.OriginalPath, typeof(string));
			info.AddValue("FullPath", this.FullPath, typeof(string));
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x00051109 File Offset: 0x0004F309
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x00051111 File Offset: 0x0004F311
		internal string DisplayPath
		{
			get
			{
				return this._displayPath;
			}
			set
			{
				this._displayPath = value;
			}
		}

		// Token: 0x0400089B RID: 2203
		[SecurityCritical]
		internal Win32Native.WIN32_FILE_ATTRIBUTE_DATA _data;

		// Token: 0x0400089C RID: 2204
		internal int _dataInitialised = -1;

		// Token: 0x0400089D RID: 2205
		private const int ERROR_INVALID_PARAMETER = 87;

		// Token: 0x0400089E RID: 2206
		internal const int ERROR_ACCESS_DENIED = 5;

		// Token: 0x0400089F RID: 2207
		protected string FullPath;

		// Token: 0x040008A0 RID: 2208
		protected string OriginalPath;

		// Token: 0x040008A1 RID: 2209
		private string _displayPath = "";
	}
}
