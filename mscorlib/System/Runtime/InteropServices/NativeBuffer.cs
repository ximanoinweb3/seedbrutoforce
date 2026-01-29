using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092E RID: 2350
	internal class NativeBuffer : IDisposable
	{
		// Token: 0x060060DE RID: 24798 RVA: 0x0014AA47 File Offset: 0x00148C47
		[SecuritySafeCritical]
		static NativeBuffer()
		{
			NativeBuffer.s_handleCache = new SafeHeapHandleCache(64UL, 2048UL, 0);
		}

		// Token: 0x060060DF RID: 24799 RVA: 0x0014AA67 File Offset: 0x00148C67
		public NativeBuffer(ulong initialMinCapacity = 0UL)
		{
			this.EnsureByteCapacity(initialMinCapacity);
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060060E0 RID: 24800 RVA: 0x0014AA78 File Offset: 0x00148C78
		protected unsafe void* VoidPointer
		{
			[SecurityCritical]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				if (this._handle != null)
				{
					return this._handle.DangerousGetHandle().ToPointer();
				}
				return null;
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060060E1 RID: 24801 RVA: 0x0014AAA3 File Offset: 0x00148CA3
		protected unsafe byte* BytePointer
		{
			[SecurityCritical]
			get
			{
				return (byte*)this.VoidPointer;
			}
		}

		// Token: 0x060060E2 RID: 24802 RVA: 0x0014AAAB File Offset: 0x00148CAB
		[SecuritySafeCritical]
		public SafeHandle GetHandle()
		{
			return this._handle ?? NativeBuffer.s_emptyHandle;
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060060E3 RID: 24803 RVA: 0x0014AABC File Offset: 0x00148CBC
		public ulong ByteCapacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x060060E4 RID: 24804 RVA: 0x0014AAC4 File Offset: 0x00148CC4
		[SecuritySafeCritical]
		public void EnsureByteCapacity(ulong minCapacity)
		{
			if (this._capacity < minCapacity)
			{
				this.Resize(minCapacity);
				this._capacity = minCapacity;
			}
		}

		// Token: 0x170010F8 RID: 4344
		public unsafe byte this[ulong index]
		{
			[SecuritySafeCritical]
			get
			{
				if (index >= this._capacity)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.BytePointer[index];
			}
			[SecuritySafeCritical]
			set
			{
				if (index >= this._capacity)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.BytePointer[index] = value;
			}
		}

		// Token: 0x060060E7 RID: 24807 RVA: 0x0014AB14 File Offset: 0x00148D14
		[SecuritySafeCritical]
		private void Resize(ulong byteLength)
		{
			if (byteLength == 0UL)
			{
				this.ReleaseHandle();
				return;
			}
			if (this._handle == null)
			{
				this._handle = NativeBuffer.s_handleCache.Acquire(byteLength);
				return;
			}
			this._handle.Resize(byteLength);
		}

		// Token: 0x060060E8 RID: 24808 RVA: 0x0014AB46 File Offset: 0x00148D46
		[SecuritySafeCritical]
		private void ReleaseHandle()
		{
			if (this._handle != null)
			{
				NativeBuffer.s_handleCache.Release(this._handle);
				this._capacity = 0UL;
				this._handle = null;
			}
		}

		// Token: 0x060060E9 RID: 24809 RVA: 0x0014AB6F File Offset: 0x00148D6F
		[SecuritySafeCritical]
		public virtual void Free()
		{
			this.ReleaseHandle();
		}

		// Token: 0x060060EA RID: 24810 RVA: 0x0014AB77 File Offset: 0x00148D77
		[SecuritySafeCritical]
		public void Dispose()
		{
			this.Free();
		}

		// Token: 0x04002ACC RID: 10956
		private static readonly SafeHeapHandleCache s_handleCache;

		// Token: 0x04002ACD RID: 10957
		[SecurityCritical]
		private static readonly SafeHandle s_emptyHandle = new NativeBuffer.EmptySafeHandle();

		// Token: 0x04002ACE RID: 10958
		[SecurityCritical]
		private SafeHeapHandle _handle;

		// Token: 0x04002ACF RID: 10959
		private ulong _capacity;

		// Token: 0x02000C60 RID: 3168
		[SecurityCritical]
		private sealed class EmptySafeHandle : SafeHandle
		{
			// Token: 0x06006FDB RID: 28635 RVA: 0x00180712 File Offset: 0x0017E912
			public EmptySafeHandle() : base(IntPtr.Zero, true)
			{
			}

			// Token: 0x1700134A RID: 4938
			// (get) Token: 0x06006FDC RID: 28636 RVA: 0x00180720 File Offset: 0x0017E920
			public override bool IsInvalid
			{
				[SecurityCritical]
				get
				{
					return true;
				}
			}

			// Token: 0x06006FDD RID: 28637 RVA: 0x00180723 File Offset: 0x0017E923
			[SecurityCritical]
			protected override bool ReleaseHandle()
			{
				return true;
			}
		}
	}
}
