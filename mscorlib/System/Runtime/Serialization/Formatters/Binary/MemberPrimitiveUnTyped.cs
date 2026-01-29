using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000762 RID: 1890
	internal sealed class MemberPrimitiveUnTyped : IStreamable
	{
		// Token: 0x060052EB RID: 21227 RVA: 0x00123B57 File Offset: 0x00121D57
		internal MemberPrimitiveUnTyped()
		{
		}

		// Token: 0x060052EC RID: 21228 RVA: 0x00123B5F File Offset: 0x00121D5F
		internal void Set(InternalPrimitiveTypeE typeInformation, object value)
		{
			this.typeInformation = typeInformation;
			this.value = value;
		}

		// Token: 0x060052ED RID: 21229 RVA: 0x00123B6F File Offset: 0x00121D6F
		internal void Set(InternalPrimitiveTypeE typeInformation)
		{
			this.typeInformation = typeInformation;
		}

		// Token: 0x060052EE RID: 21230 RVA: 0x00123B78 File Offset: 0x00121D78
		public void Write(__BinaryWriter sout)
		{
			sout.WriteValue(this.typeInformation, this.value);
		}

		// Token: 0x060052EF RID: 21231 RVA: 0x00123B8C File Offset: 0x00121D8C
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.value = input.ReadValue(this.typeInformation);
		}

		// Token: 0x060052F0 RID: 21232 RVA: 0x00123BA0 File Offset: 0x00121DA0
		public void Dump()
		{
		}

		// Token: 0x060052F1 RID: 21233 RVA: 0x00123BA4 File Offset: 0x00121DA4
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY"))
			{
				string text = Converter.ToComType(this.typeInformation);
			}
		}

		// Token: 0x04002544 RID: 9540
		internal InternalPrimitiveTypeE typeInformation;

		// Token: 0x04002545 RID: 9541
		internal object value;
	}
}
