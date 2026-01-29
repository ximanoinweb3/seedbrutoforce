using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009F7 RID: 2551
	[Guid("0000000e-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IBindCtx
	{
		// Token: 0x060064E1 RID: 25825
		[__DynamicallyInvokable]
		void RegisterObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060064E2 RID: 25826
		[__DynamicallyInvokable]
		void RevokeObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060064E3 RID: 25827
		[__DynamicallyInvokable]
		void ReleaseBoundObjects();

		// Token: 0x060064E4 RID: 25828
		[__DynamicallyInvokable]
		void SetBindOptions([In] ref BIND_OPTS pbindopts);

		// Token: 0x060064E5 RID: 25829
		[__DynamicallyInvokable]
		void GetBindOptions(ref BIND_OPTS pbindopts);

		// Token: 0x060064E6 RID: 25830
		[__DynamicallyInvokable]
		void GetRunningObjectTable(out IRunningObjectTable pprot);

		// Token: 0x060064E7 RID: 25831
		[__DynamicallyInvokable]
		void RegisterObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060064E8 RID: 25832
		[__DynamicallyInvokable]
		void GetObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		// Token: 0x060064E9 RID: 25833
		[__DynamicallyInvokable]
		void EnumObjectParam(out IEnumString ppenum);

		// Token: 0x060064EA RID: 25834
		[__DynamicallyInvokable]
		[PreserveSig]
		int RevokeObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey);
	}
}
