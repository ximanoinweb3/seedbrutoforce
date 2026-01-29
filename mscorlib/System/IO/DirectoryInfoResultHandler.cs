using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.IO
{
	// Token: 0x02000193 RID: 403
	internal class DirectoryInfoResultHandler : SearchResultHandler<DirectoryInfo>
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x00050BFF File Offset: 0x0004EDFF
		[SecurityCritical]
		internal override bool IsResultIncluded(ref Win32Native.WIN32_FIND_DATA findData)
		{
			return findData.IsNormalDirectory;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x00050C07 File Offset: 0x0004EE07
		[SecurityCritical]
		internal override DirectoryInfo CreateObject(Directory.SearchData searchData, ref Win32Native.WIN32_FIND_DATA findData)
		{
			return DirectoryInfoResultHandler.CreateDirectoryInfo(searchData, ref findData);
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00050C10 File Offset: 0x0004EE10
		[SecurityCritical]
		internal static DirectoryInfo CreateDirectoryInfo(Directory.SearchData searchData, ref Win32Native.WIN32_FIND_DATA findData)
		{
			string cFileName = findData.cFileName;
			string text = Path.CombineNoChecks(searchData.fullPath, cFileName);
			if (!CodeAccessSecurityEngine.QuickCheckForAllDemands())
			{
				new FileIOPermission(FileIOPermissionAccess.Read, new string[]
				{
					text + "\\."
				}, false, false).Demand();
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(text, cFileName);
			directoryInfo.InitializeFrom(ref findData);
			return directoryInfo;
		}
	}
}
