using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094E RID: 2382
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IBindCtx instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("0000000e-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIBindCtx
	{
		// Token: 0x0600614E RID: 24910
		void RegisterObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x0600614F RID: 24911
		void RevokeObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x06006150 RID: 24912
		void ReleaseBoundObjects();

		// Token: 0x06006151 RID: 24913
		void SetBindOptions([In] ref BIND_OPTS pbindopts);

		// Token: 0x06006152 RID: 24914
		void GetBindOptions(ref BIND_OPTS pbindopts);

		// Token: 0x06006153 RID: 24915
		void GetRunningObjectTable(out UCOMIRunningObjectTable pprot);

		// Token: 0x06006154 RID: 24916
		void RegisterObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x06006155 RID: 24917
		void GetObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		// Token: 0x06006156 RID: 24918
		void EnumObjectParam(out UCOMIEnumString ppenum);

		// Token: 0x06006157 RID: 24919
		void RevokeObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey);
	}
}
