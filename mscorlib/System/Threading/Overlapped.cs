using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004D9 RID: 1241
	[ComVisible(true)]
	public class Overlapped
	{
		// Token: 0x06003B71 RID: 15217 RVA: 0x000E009C File Offset: 0x000DE29C
		public Overlapped()
		{
			this.m_overlappedData = (OverlappedData)Overlapped.s_overlappedDataCache.Allocate();
			this.m_overlappedData.m_overlapped = this;
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000E00C8 File Offset: 0x000DE2C8
		public Overlapped(int offsetLo, int offsetHi, IntPtr hEvent, IAsyncResult ar)
		{
			this.m_overlappedData = (OverlappedData)Overlapped.s_overlappedDataCache.Allocate();
			this.m_overlappedData.m_overlapped = this;
			this.m_overlappedData.m_nativeOverlapped.OffsetLow = offsetLo;
			this.m_overlappedData.m_nativeOverlapped.OffsetHigh = offsetHi;
			this.m_overlappedData.UserHandle = hEvent;
			this.m_overlappedData.m_asyncResult = ar;
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x000E0137 File Offset: 0x000DE337
		[Obsolete("This constructor is not 64-bit compatible.  Use the constructor that takes an IntPtr for the event handle.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public Overlapped(int offsetLo, int offsetHi, int hEvent, IAsyncResult ar) : this(offsetLo, offsetHi, new IntPtr(hEvent), ar)
		{
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06003B74 RID: 15220 RVA: 0x000E0149 File Offset: 0x000DE349
		// (set) Token: 0x06003B75 RID: 15221 RVA: 0x000E0156 File Offset: 0x000DE356
		public IAsyncResult AsyncResult
		{
			get
			{
				return this.m_overlappedData.m_asyncResult;
			}
			set
			{
				this.m_overlappedData.m_asyncResult = value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06003B76 RID: 15222 RVA: 0x000E0164 File Offset: 0x000DE364
		// (set) Token: 0x06003B77 RID: 15223 RVA: 0x000E0176 File Offset: 0x000DE376
		public int OffsetLow
		{
			get
			{
				return this.m_overlappedData.m_nativeOverlapped.OffsetLow;
			}
			set
			{
				this.m_overlappedData.m_nativeOverlapped.OffsetLow = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x000E0189 File Offset: 0x000DE389
		// (set) Token: 0x06003B79 RID: 15225 RVA: 0x000E019B File Offset: 0x000DE39B
		public int OffsetHigh
		{
			get
			{
				return this.m_overlappedData.m_nativeOverlapped.OffsetHigh;
			}
			set
			{
				this.m_overlappedData.m_nativeOverlapped.OffsetHigh = value;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x000E01B0 File Offset: 0x000DE3B0
		// (set) Token: 0x06003B7B RID: 15227 RVA: 0x000E01D0 File Offset: 0x000DE3D0
		[Obsolete("This property is not 64-bit compatible.  Use EventHandleIntPtr instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public int EventHandle
		{
			get
			{
				return this.m_overlappedData.UserHandle.ToInt32();
			}
			set
			{
				this.m_overlappedData.UserHandle = new IntPtr(value);
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06003B7C RID: 15228 RVA: 0x000E01E3 File Offset: 0x000DE3E3
		// (set) Token: 0x06003B7D RID: 15229 RVA: 0x000E01F0 File Offset: 0x000DE3F0
		[ComVisible(false)]
		public IntPtr EventHandleIntPtr
		{
			get
			{
				return this.m_overlappedData.UserHandle;
			}
			set
			{
				this.m_overlappedData.UserHandle = value;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06003B7E RID: 15230 RVA: 0x000E01FE File Offset: 0x000DE3FE
		internal _IOCompletionCallback iocbHelper
		{
			get
			{
				return this.m_overlappedData.m_iocbHelper;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06003B7F RID: 15231 RVA: 0x000E020B File Offset: 0x000DE40B
		internal IOCompletionCallback UserCallback
		{
			[SecurityCritical]
			get
			{
				return this.m_overlappedData.m_iocb;
			}
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x000E0218 File Offset: 0x000DE418
		[SecurityCritical]
		[Obsolete("This method is not safe.  Use Pack (iocb, userData) instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		[CLSCompliant(false)]
		public unsafe NativeOverlapped* Pack(IOCompletionCallback iocb)
		{
			return this.Pack(iocb, null);
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x000E0222 File Offset: 0x000DE422
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe NativeOverlapped* Pack(IOCompletionCallback iocb, object userData)
		{
			return this.m_overlappedData.Pack(iocb, userData);
		}

		// Token: 0x06003B82 RID: 15234 RVA: 0x000E0231 File Offset: 0x000DE431
		[SecurityCritical]
		[Obsolete("This method is not safe.  Use UnsafePack (iocb, userData) instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		[CLSCompliant(false)]
		public unsafe NativeOverlapped* UnsafePack(IOCompletionCallback iocb)
		{
			return this.UnsafePack(iocb, null);
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x000E023B File Offset: 0x000DE43B
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe NativeOverlapped* UnsafePack(IOCompletionCallback iocb, object userData)
		{
			return this.m_overlappedData.UnsafePack(iocb, userData);
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x000E024C File Offset: 0x000DE44C
		[SecurityCritical]
		[CLSCompliant(false)]
		public unsafe static Overlapped Unpack(NativeOverlapped* nativeOverlappedPtr)
		{
			if (nativeOverlappedPtr == null)
			{
				throw new ArgumentNullException("nativeOverlappedPtr");
			}
			return OverlappedData.GetOverlappedFromNative(nativeOverlappedPtr).m_overlapped;
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x000E0278 File Offset: 0x000DE478
		[SecurityCritical]
		[CLSCompliant(false)]
		public unsafe static void Free(NativeOverlapped* nativeOverlappedPtr)
		{
			if (nativeOverlappedPtr == null)
			{
				throw new ArgumentNullException("nativeOverlappedPtr");
			}
			Overlapped overlapped = OverlappedData.GetOverlappedFromNative(nativeOverlappedPtr).m_overlapped;
			OverlappedData.FreeNativeOverlapped(nativeOverlappedPtr);
			OverlappedData overlappedData = overlapped.m_overlappedData;
			overlapped.m_overlappedData = null;
			overlappedData.ReInitialize();
			Overlapped.s_overlappedDataCache.Free(overlappedData);
		}

		// Token: 0x040018FF RID: 6399
		private OverlappedData m_overlappedData;

		// Token: 0x04001900 RID: 6400
		private static PinnableBufferCache s_overlappedDataCache = new PinnableBufferCache("System.Threading.OverlappedData", () => new OverlappedData());
	}
}
