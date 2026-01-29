using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A04 RID: 2564
	[Guid("0000000f-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IMoniker
	{
		// Token: 0x0600650E RID: 25870
		[__DynamicallyInvokable]
		void GetClassID(out Guid pClassID);

		// Token: 0x0600650F RID: 25871
		[__DynamicallyInvokable]
		[PreserveSig]
		int IsDirty();

		// Token: 0x06006510 RID: 25872
		[__DynamicallyInvokable]
		void Load(IStream pStm);

		// Token: 0x06006511 RID: 25873
		[__DynamicallyInvokable]
		void Save(IStream pStm, [MarshalAs(UnmanagedType.Bool)] bool fClearDirty);

		// Token: 0x06006512 RID: 25874
		[__DynamicallyInvokable]
		void GetSizeMax(out long pcbSize);

		// Token: 0x06006513 RID: 25875
		[__DynamicallyInvokable]
		void BindToObject(IBindCtx pbc, IMoniker pmkToLeft, [In] ref Guid riidResult, [MarshalAs(UnmanagedType.Interface)] out object ppvResult);

		// Token: 0x06006514 RID: 25876
		[__DynamicallyInvokable]
		void BindToStorage(IBindCtx pbc, IMoniker pmkToLeft, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppvObj);

		// Token: 0x06006515 RID: 25877
		[__DynamicallyInvokable]
		void Reduce(IBindCtx pbc, int dwReduceHowFar, ref IMoniker ppmkToLeft, out IMoniker ppmkReduced);

		// Token: 0x06006516 RID: 25878
		[__DynamicallyInvokable]
		void ComposeWith(IMoniker pmkRight, [MarshalAs(UnmanagedType.Bool)] bool fOnlyIfNotGeneric, out IMoniker ppmkComposite);

		// Token: 0x06006517 RID: 25879
		[__DynamicallyInvokable]
		void Enum([MarshalAs(UnmanagedType.Bool)] bool fForward, out IEnumMoniker ppenumMoniker);

		// Token: 0x06006518 RID: 25880
		[__DynamicallyInvokable]
		[PreserveSig]
		int IsEqual(IMoniker pmkOtherMoniker);

		// Token: 0x06006519 RID: 25881
		[__DynamicallyInvokable]
		void Hash(out int pdwHash);

		// Token: 0x0600651A RID: 25882
		[__DynamicallyInvokable]
		[PreserveSig]
		int IsRunning(IBindCtx pbc, IMoniker pmkToLeft, IMoniker pmkNewlyRunning);

		// Token: 0x0600651B RID: 25883
		[__DynamicallyInvokable]
		void GetTimeOfLastChange(IBindCtx pbc, IMoniker pmkToLeft, out FILETIME pFileTime);

		// Token: 0x0600651C RID: 25884
		[__DynamicallyInvokable]
		void Inverse(out IMoniker ppmk);

		// Token: 0x0600651D RID: 25885
		[__DynamicallyInvokable]
		void CommonPrefixWith(IMoniker pmkOther, out IMoniker ppmkPrefix);

		// Token: 0x0600651E RID: 25886
		[__DynamicallyInvokable]
		void RelativePathTo(IMoniker pmkOther, out IMoniker ppmkRelPath);

		// Token: 0x0600651F RID: 25887
		[__DynamicallyInvokable]
		void GetDisplayName(IBindCtx pbc, IMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplayName);

		// Token: 0x06006520 RID: 25888
		[__DynamicallyInvokable]
		void ParseDisplayName(IBindCtx pbc, IMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] string pszDisplayName, out int pchEaten, out IMoniker ppmkOut);

		// Token: 0x06006521 RID: 25889
		[__DynamicallyInvokable]
		[PreserveSig]
		int IsSystemMoniker(out int pdwMksys);
	}
}
