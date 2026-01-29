using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B9 RID: 2233
	[ComVisible(false)]
	internal struct DependentHandle
	{
		// Token: 0x06005CCF RID: 23759 RVA: 0x00145A44 File Offset: 0x00143C44
		[SecurityCritical]
		public DependentHandle(object primary, object secondary)
		{
			IntPtr handle = (IntPtr)0;
			DependentHandle.nInitialize(primary, secondary, out handle);
			this._handle = handle;
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06005CD0 RID: 23760 RVA: 0x00145A68 File Offset: 0x00143C68
		public bool IsAllocated
		{
			get
			{
				return this._handle != (IntPtr)0;
			}
		}

		// Token: 0x06005CD1 RID: 23761 RVA: 0x00145A7C File Offset: 0x00143C7C
		[SecurityCritical]
		public object GetPrimary()
		{
			object result;
			DependentHandle.nGetPrimary(this._handle, out result);
			return result;
		}

		// Token: 0x06005CD2 RID: 23762 RVA: 0x00145A97 File Offset: 0x00143C97
		[SecurityCritical]
		public void GetPrimaryAndSecondary(out object primary, out object secondary)
		{
			DependentHandle.nGetPrimaryAndSecondary(this._handle, out primary, out secondary);
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x00145AA8 File Offset: 0x00143CA8
		[SecurityCritical]
		public void Free()
		{
			if (this._handle != (IntPtr)0)
			{
				IntPtr handle = this._handle;
				this._handle = (IntPtr)0;
				DependentHandle.nFree(handle);
			}
		}

		// Token: 0x06005CD4 RID: 23764
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void nInitialize(object primary, object secondary, out IntPtr dependentHandle);

		// Token: 0x06005CD5 RID: 23765
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void nGetPrimary(IntPtr dependentHandle, out object primary);

		// Token: 0x06005CD6 RID: 23766
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void nGetPrimaryAndSecondary(IntPtr dependentHandle, out object primary, out object secondary);

		// Token: 0x06005CD7 RID: 23767
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void nFree(IntPtr dependentHandle);

		// Token: 0x04002989 RID: 10633
		private IntPtr _handle;
	}
}
