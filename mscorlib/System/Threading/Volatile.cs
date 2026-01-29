using System;
using System.Runtime.ConstrainedExecution;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000505 RID: 1285
	[__DynamicallyInvokable]
	public static class Volatile
	{
		// Token: 0x06003D3B RID: 15675 RVA: 0x000E3F54 File Offset: 0x000E2154
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static bool Read(ref bool location)
		{
			bool result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x000E3F6C File Offset: 0x000E216C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static sbyte Read(ref sbyte location)
		{
			sbyte result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x000E3F84 File Offset: 0x000E2184
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static byte Read(ref byte location)
		{
			byte result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x000E3F9C File Offset: 0x000E219C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static short Read(ref short location)
		{
			short result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000E3FB4 File Offset: 0x000E21B4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static ushort Read(ref ushort location)
		{
			ushort result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000E3FCC File Offset: 0x000E21CC
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static int Read(ref int location)
		{
			int result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000E3FE4 File Offset: 0x000E21E4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static uint Read(ref uint location)
		{
			uint result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000E3FFA File Offset: 0x000E21FA
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static long Read(ref long location)
		{
			return Interlocked.CompareExchange(ref location, 0L, 0L);
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000E4008 File Offset: 0x000E2208
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public unsafe static ulong Read(ref ulong location)
		{
			fixed (ulong* ptr = &location)
			{
				ulong* location2 = ptr;
				return (ulong)Interlocked.CompareExchange(ref *(long*)location2, 0L, 0L);
			}
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000E4024 File Offset: 0x000E2224
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static IntPtr Read(ref IntPtr location)
		{
			IntPtr result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000E403C File Offset: 0x000E223C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		public static UIntPtr Read(ref UIntPtr location)
		{
			UIntPtr result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000E4054 File Offset: 0x000E2254
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static float Read(ref float location)
		{
			float result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000E406A File Offset: 0x000E226A
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static double Read(ref double location)
		{
			return Interlocked.CompareExchange(ref location, 0.0, 0.0);
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000E4084 File Offset: 0x000E2284
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public static T Read<T>(ref T location) where T : class
		{
			T result = location;
			Thread.MemoryBarrier();
			return result;
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000E409E File Offset: 0x000E229E
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref bool location, bool value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000E40A8 File Offset: 0x000E22A8
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static void Write(ref sbyte location, sbyte value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x000E40B2 File Offset: 0x000E22B2
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref byte location, byte value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000E40BC File Offset: 0x000E22BC
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref short location, short value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x000E40C6 File Offset: 0x000E22C6
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static void Write(ref ushort location, ushort value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x000E40D0 File Offset: 0x000E22D0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref int location, int value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000E40DA File Offset: 0x000E22DA
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[__DynamicallyInvokable]
		public static void Write(ref uint location, uint value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000E40E4 File Offset: 0x000E22E4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref long location, long value)
		{
			Interlocked.Exchange(ref location, value);
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000E40F0 File Offset: 0x000E22F0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public unsafe static void Write(ref ulong location, ulong value)
		{
			fixed (ulong* ptr = &location)
			{
				ulong* location2 = ptr;
				Interlocked.Exchange(ref *(long*)location2, (long)value);
			}
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x000E410D File Offset: 0x000E230D
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static void Write(ref IntPtr location, IntPtr value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x000E4117 File Offset: 0x000E2317
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[CLSCompliant(false)]
		public static void Write(ref UIntPtr location, UIntPtr value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x000E4121 File Offset: 0x000E2321
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref float location, float value)
		{
			Thread.MemoryBarrier();
			location = value;
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000E412B File Offset: 0x000E232B
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[__DynamicallyInvokable]
		public static void Write(ref double location, double value)
		{
			Interlocked.Exchange(ref location, value);
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x000E4135 File Offset: 0x000E2335
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public static void Write<T>(ref T location, T value) where T : class
		{
			Thread.MemoryBarrier();
			location = value;
		}
	}
}
