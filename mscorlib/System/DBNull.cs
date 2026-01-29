using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x020000D2 RID: 210
	[ComVisible(true)]
	[Serializable]
	public sealed class DBNull : ISerializable, IConvertible
	{
		// Token: 0x06000CF9 RID: 3321 RVA: 0x00027AAC File Offset: 0x00025CAC
		private DBNull()
		{
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00027AB4 File Offset: 0x00025CB4
		private DBNull(SerializationInfo info, StreamingContext context)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DBNullSerial"));
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00027ACB File Offset: 0x00025CCB
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			UnitySerializationHolder.GetUnitySerializationInfo(info, 2, null, null);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00027AD6 File Offset: 0x00025CD6
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x00027ADD File Offset: 0x00025CDD
		public string ToString(IFormatProvider provider)
		{
			return string.Empty;
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00027AE4 File Offset: 0x00025CE4
		public TypeCode GetTypeCode()
		{
			return TypeCode.DBNull;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00027AE7 File Offset: 0x00025CE7
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x00027AF8 File Offset: 0x00025CF8
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00027B09 File Offset: 0x00025D09
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00027B1A File Offset: 0x00025D1A
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00027B2B File Offset: 0x00025D2B
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00027B3C File Offset: 0x00025D3C
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00027B4D File Offset: 0x00025D4D
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00027B5E File Offset: 0x00025D5E
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00027B6F File Offset: 0x00025D6F
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00027B80 File Offset: 0x00025D80
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00027B91 File Offset: 0x00025D91
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00027BA2 File Offset: 0x00025DA2
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00027BB3 File Offset: 0x00025DB3
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00027BC4 File Offset: 0x00025DC4
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("InvalidCast_FromDBNull"));
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00027BD5 File Offset: 0x00025DD5
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x0400054A RID: 1354
		public static readonly DBNull Value = new DBNull();
	}
}
