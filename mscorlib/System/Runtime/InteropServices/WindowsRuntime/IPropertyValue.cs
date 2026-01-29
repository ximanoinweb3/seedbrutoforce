using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009D7 RID: 2519
	[Guid("4bd682dd-7554-40e9-9a9b-82654ede7e62")]
	[ComImport]
	internal interface IPropertyValue
	{
		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600642A RID: 25642
		PropertyType Type { get; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x0600642B RID: 25643
		bool IsNumericScalar { get; }

		// Token: 0x0600642C RID: 25644
		byte GetUInt8();

		// Token: 0x0600642D RID: 25645
		short GetInt16();

		// Token: 0x0600642E RID: 25646
		ushort GetUInt16();

		// Token: 0x0600642F RID: 25647
		int GetInt32();

		// Token: 0x06006430 RID: 25648
		uint GetUInt32();

		// Token: 0x06006431 RID: 25649
		long GetInt64();

		// Token: 0x06006432 RID: 25650
		ulong GetUInt64();

		// Token: 0x06006433 RID: 25651
		float GetSingle();

		// Token: 0x06006434 RID: 25652
		double GetDouble();

		// Token: 0x06006435 RID: 25653
		char GetChar16();

		// Token: 0x06006436 RID: 25654
		bool GetBoolean();

		// Token: 0x06006437 RID: 25655
		string GetString();

		// Token: 0x06006438 RID: 25656
		Guid GetGuid();

		// Token: 0x06006439 RID: 25657
		DateTimeOffset GetDateTime();

		// Token: 0x0600643A RID: 25658
		TimeSpan GetTimeSpan();

		// Token: 0x0600643B RID: 25659
		Point GetPoint();

		// Token: 0x0600643C RID: 25660
		Size GetSize();

		// Token: 0x0600643D RID: 25661
		Rect GetRect();

		// Token: 0x0600643E RID: 25662
		byte[] GetUInt8Array();

		// Token: 0x0600643F RID: 25663
		short[] GetInt16Array();

		// Token: 0x06006440 RID: 25664
		ushort[] GetUInt16Array();

		// Token: 0x06006441 RID: 25665
		int[] GetInt32Array();

		// Token: 0x06006442 RID: 25666
		uint[] GetUInt32Array();

		// Token: 0x06006443 RID: 25667
		long[] GetInt64Array();

		// Token: 0x06006444 RID: 25668
		ulong[] GetUInt64Array();

		// Token: 0x06006445 RID: 25669
		float[] GetSingleArray();

		// Token: 0x06006446 RID: 25670
		double[] GetDoubleArray();

		// Token: 0x06006447 RID: 25671
		char[] GetChar16Array();

		// Token: 0x06006448 RID: 25672
		bool[] GetBooleanArray();

		// Token: 0x06006449 RID: 25673
		string[] GetStringArray();

		// Token: 0x0600644A RID: 25674
		object[] GetInspectableArray();

		// Token: 0x0600644B RID: 25675
		Guid[] GetGuidArray();

		// Token: 0x0600644C RID: 25676
		DateTimeOffset[] GetDateTimeArray();

		// Token: 0x0600644D RID: 25677
		TimeSpan[] GetTimeSpanArray();

		// Token: 0x0600644E RID: 25678
		Point[] GetPointArray();

		// Token: 0x0600644F RID: 25679
		Size[] GetSizeArray();

		// Token: 0x06006450 RID: 25680
		Rect[] GetRectArray();
	}
}
