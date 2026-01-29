using System;
using System.Security;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x02000194 RID: 404
	internal class FileSystemInfoResultHandler : SearchResultHandler<FileSystemInfo>
	{
		// Token: 0x060018B1 RID: 6321 RVA: 0x00050C71 File Offset: 0x0004EE71
		[SecurityCritical]
		internal override bool IsResultIncluded(ref Win32Native.WIN32_FIND_DATA findData)
		{
			return findData.IsFile || findData.IsNormalDirectory;
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00050C83 File Offset: 0x0004EE83
		[SecurityCritical]
		internal override FileSystemInfo CreateObject(Directory.SearchData searchData, ref Win32Native.WIN32_FIND_DATA findData)
		{
			if (!findData.IsFile)
			{
				return DirectoryInfoResultHandler.CreateDirectoryInfo(searchData, ref findData);
			}
			return FileInfoResultHandler.CreateFileInfo(searchData, ref findData);
		}
	}
}
