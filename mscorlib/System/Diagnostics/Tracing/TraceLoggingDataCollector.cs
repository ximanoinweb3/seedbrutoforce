using System;
using System.Security;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000454 RID: 1108
	[SecuritySafeCritical]
	internal class TraceLoggingDataCollector
	{
		// Token: 0x060035EB RID: 13803 RVA: 0x000CFCAC File Offset: 0x000CDEAC
		private TraceLoggingDataCollector()
		{
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000CFCB4 File Offset: 0x000CDEB4
		public int BeginBufferedArray()
		{
			return DataCollector.ThreadInstance.BeginBufferedArray();
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000CFCC0 File Offset: 0x000CDEC0
		public void EndBufferedArray(int bookmark, int count)
		{
			DataCollector.ThreadInstance.EndBufferedArray(bookmark, count);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000CFCCE File Offset: 0x000CDECE
		public TraceLoggingDataCollector AddGroup()
		{
			return this;
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000CFCD1 File Offset: 0x000CDED1
		public unsafe void AddScalar(bool value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000CFCE1 File Offset: 0x000CDEE1
		public unsafe void AddScalar(sbyte value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000CFCF1 File Offset: 0x000CDEF1
		public unsafe void AddScalar(byte value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 1);
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000CFD01 File Offset: 0x000CDF01
		public unsafe void AddScalar(short value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x000CFD11 File Offset: 0x000CDF11
		public unsafe void AddScalar(ushort value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000CFD21 File Offset: 0x000CDF21
		public unsafe void AddScalar(int value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000CFD31 File Offset: 0x000CDF31
		public unsafe void AddScalar(uint value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x000CFD41 File Offset: 0x000CDF41
		public unsafe void AddScalar(long value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x000CFD51 File Offset: 0x000CDF51
		public unsafe void AddScalar(ulong value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x000CFD61 File Offset: 0x000CDF61
		public unsafe void AddScalar(IntPtr value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), IntPtr.Size);
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x000CFD75 File Offset: 0x000CDF75
		public unsafe void AddScalar(UIntPtr value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), UIntPtr.Size);
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000CFD89 File Offset: 0x000CDF89
		public unsafe void AddScalar(float value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 4);
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000CFD99 File Offset: 0x000CDF99
		public unsafe void AddScalar(double value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 8);
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x000CFDA9 File Offset: 0x000CDFA9
		public unsafe void AddScalar(char value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 2);
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000CFDB9 File Offset: 0x000CDFB9
		public unsafe void AddScalar(Guid value)
		{
			DataCollector.ThreadInstance.AddScalar((void*)(&value), 16);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000CFDCA File Offset: 0x000CDFCA
		public void AddBinary(string value)
		{
			DataCollector.ThreadInstance.AddBinary(value, (value == null) ? 0 : (value.Length * 2));
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000CFDE5 File Offset: 0x000CDFE5
		public void AddBinary(byte[] value)
		{
			DataCollector.ThreadInstance.AddBinary(value, (value == null) ? 0 : value.Length);
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000CFDFB File Offset: 0x000CDFFB
		public void AddArray(bool[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x000CFE12 File Offset: 0x000CE012
		public void AddArray(sbyte[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x000CFE29 File Offset: 0x000CE029
		public void AddArray(short[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x000CFE40 File Offset: 0x000CE040
		public void AddArray(ushort[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x000CFE57 File Offset: 0x000CE057
		public void AddArray(int[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x000CFE6E File Offset: 0x000CE06E
		public void AddArray(uint[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x000CFE85 File Offset: 0x000CE085
		public void AddArray(long[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000CFE9C File Offset: 0x000CE09C
		public void AddArray(ulong[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000CFEB3 File Offset: 0x000CE0B3
		public void AddArray(IntPtr[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, IntPtr.Size);
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000CFECE File Offset: 0x000CE0CE
		public void AddArray(UIntPtr[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, UIntPtr.Size);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000CFEE9 File Offset: 0x000CE0E9
		public void AddArray(float[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 4);
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000CFF00 File Offset: 0x000CE100
		public void AddArray(double[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 8);
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000CFF17 File Offset: 0x000CE117
		public void AddArray(char[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 2);
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000CFF2E File Offset: 0x000CE12E
		public void AddArray(Guid[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 16);
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000CFF46 File Offset: 0x000CE146
		public void AddCustom(byte[] value)
		{
			DataCollector.ThreadInstance.AddArray(value, (value == null) ? 0 : value.Length, 1);
		}

		// Token: 0x040017B2 RID: 6066
		internal static readonly TraceLoggingDataCollector Instance = new TraceLoggingDataCollector();
	}
}
