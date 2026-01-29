using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004DA RID: 1242
	public sealed class PreAllocatedOverlapped : IDisposable, IDeferredDisposable
	{
		// Token: 0x06003B87 RID: 15239 RVA: 0x000E02E7 File Offset: 0x000DE4E7
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		public PreAllocatedOverlapped(IOCompletionCallback callback, object state, object pinData)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this._overlapped = new ThreadPoolBoundHandleOverlapped(callback, state, pinData, this);
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x000E030C File Offset: 0x000DE50C
		internal bool AddRef()
		{
			return this._lifetime.AddRef(this);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000E031A File Offset: 0x000DE51A
		[SecurityCritical]
		internal void Release()
		{
			this._lifetime.Release(this);
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x000E0328 File Offset: 0x000DE528
		public void Dispose()
		{
			this._lifetime.Dispose(this);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x000E033C File Offset: 0x000DE53C
		~PreAllocatedOverlapped()
		{
			if (!Environment.HasShutdownStarted)
			{
				this.Dispose();
			}
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x000E0370 File Offset: 0x000DE570
		[SecurityCritical]
		unsafe void IDeferredDisposable.OnFinalRelease(bool disposed)
		{
			if (this._overlapped != null)
			{
				if (disposed)
				{
					Overlapped.Free(this._overlapped._nativeOverlapped);
					return;
				}
				this._overlapped._boundHandle = null;
				this._overlapped._completed = false;
				*this._overlapped._nativeOverlapped = default(NativeOverlapped);
			}
		}

		// Token: 0x04001901 RID: 6401
		[SecurityCritical]
		internal readonly ThreadPoolBoundHandleOverlapped _overlapped;

		// Token: 0x04001902 RID: 6402
		private DeferredDisposableLifetime<PreAllocatedOverlapped> _lifetime;
	}
}
