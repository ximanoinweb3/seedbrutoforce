using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200075E RID: 1886
	internal sealed class MemberPrimitiveTyped : IStreamable
	{
		// Token: 0x060052D4 RID: 21204 RVA: 0x0012330A File Offset: 0x0012150A
		internal MemberPrimitiveTyped()
		{
		}

		// Token: 0x060052D5 RID: 21205 RVA: 0x00123312 File Offset: 0x00121512
		internal void Set(InternalPrimitiveTypeE primitiveTypeEnum, object value)
		{
			this.primitiveTypeEnum = primitiveTypeEnum;
			this.value = value;
		}

		// Token: 0x060052D6 RID: 21206 RVA: 0x00123322 File Offset: 0x00121522
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(8);
			sout.WriteByte((byte)this.primitiveTypeEnum);
			sout.WriteValue(this.primitiveTypeEnum, this.value);
		}

		// Token: 0x060052D7 RID: 21207 RVA: 0x0012334A File Offset: 0x0012154A
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.primitiveTypeEnum = (InternalPrimitiveTypeE)input.ReadByte();
			this.value = input.ReadValue(this.primitiveTypeEnum);
		}

		// Token: 0x060052D8 RID: 21208 RVA: 0x0012336A File Offset: 0x0012156A
		public void Dump()
		{
		}

		// Token: 0x060052D9 RID: 21209 RVA: 0x0012336C File Offset: 0x0012156C
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400252A RID: 9514
		internal InternalPrimitiveTypeE primitiveTypeEnum;

		// Token: 0x0400252B RID: 9515
		internal object value;
	}
}
