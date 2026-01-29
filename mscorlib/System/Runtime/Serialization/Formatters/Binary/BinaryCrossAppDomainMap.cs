using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200075D RID: 1885
	internal sealed class BinaryCrossAppDomainMap : IStreamable
	{
		// Token: 0x060052CF RID: 21199 RVA: 0x001232CF File Offset: 0x001214CF
		internal BinaryCrossAppDomainMap()
		{
		}

		// Token: 0x060052D0 RID: 21200 RVA: 0x001232D7 File Offset: 0x001214D7
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(18);
			sout.WriteInt32(this.crossAppDomainArrayIndex);
		}

		// Token: 0x060052D1 RID: 21201 RVA: 0x001232ED File Offset: 0x001214ED
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.crossAppDomainArrayIndex = input.ReadInt32();
		}

		// Token: 0x060052D2 RID: 21202 RVA: 0x001232FB File Offset: 0x001214FB
		public void Dump()
		{
		}

		// Token: 0x060052D3 RID: 21203 RVA: 0x001232FD File Offset: 0x001214FD
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002529 RID: 9513
		internal int crossAppDomainArrayIndex;
	}
}
