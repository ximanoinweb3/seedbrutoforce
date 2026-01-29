using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x0200049B RID: 1179
	[Serializable]
	internal sealed class LongEnumEqualityComparer<T> : EqualityComparer<!0>, ISerializable where T : struct
	{
		// Token: 0x0600397A RID: 14714 RVA: 0x000DAC10 File Offset: 0x000D8E10
		public override bool Equals(T x, T y)
		{
			long num = JitHelpers.UnsafeEnumCastLong<T>(x);
			long num2 = JitHelpers.UnsafeEnumCastLong<T>(y);
			return num == num2;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x000DAC30 File Offset: 0x000D8E30
		public override int GetHashCode(T obj)
		{
			return JitHelpers.UnsafeEnumCastLong<T>(obj).GetHashCode();
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x000DAC4C File Offset: 0x000D8E4C
		public override bool Equals(object obj)
		{
			LongEnumEqualityComparer<T> longEnumEqualityComparer = obj as LongEnumEqualityComparer<!0>;
			return longEnumEqualityComparer != null;
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x000DAC64 File Offset: 0x000D8E64
		public override int GetHashCode()
		{
			return base.GetType().Name.GetHashCode();
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x000DAC76 File Offset: 0x000D8E76
		public LongEnumEqualityComparer()
		{
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x000DAC7E File Offset: 0x000D8E7E
		public LongEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06003980 RID: 14720 RVA: 0x000DAC86 File Offset: 0x000D8E86
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ObjectEqualityComparer<!0>));
		}
	}
}
