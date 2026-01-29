using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000706 RID: 1798
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface IFormatterConverter
	{
		// Token: 0x06005086 RID: 20614
		object Convert(object value, Type type);

		// Token: 0x06005087 RID: 20615
		object Convert(object value, TypeCode typeCode);

		// Token: 0x06005088 RID: 20616
		bool ToBoolean(object value);

		// Token: 0x06005089 RID: 20617
		char ToChar(object value);

		// Token: 0x0600508A RID: 20618
		sbyte ToSByte(object value);

		// Token: 0x0600508B RID: 20619
		byte ToByte(object value);

		// Token: 0x0600508C RID: 20620
		short ToInt16(object value);

		// Token: 0x0600508D RID: 20621
		ushort ToUInt16(object value);

		// Token: 0x0600508E RID: 20622
		int ToInt32(object value);

		// Token: 0x0600508F RID: 20623
		uint ToUInt32(object value);

		// Token: 0x06005090 RID: 20624
		long ToInt64(object value);

		// Token: 0x06005091 RID: 20625
		ulong ToUInt64(object value);

		// Token: 0x06005092 RID: 20626
		float ToSingle(object value);

		// Token: 0x06005093 RID: 20627
		double ToDouble(object value);

		// Token: 0x06005094 RID: 20628
		decimal ToDecimal(object value);

		// Token: 0x06005095 RID: 20629
		DateTime ToDateTime(object value);

		// Token: 0x06005096 RID: 20630
		string ToString(object value);
	}
}
