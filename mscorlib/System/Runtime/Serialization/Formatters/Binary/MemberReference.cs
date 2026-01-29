using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000763 RID: 1891
	internal sealed class MemberReference : IStreamable
	{
		// Token: 0x060052F2 RID: 21234 RVA: 0x00123BC9 File Offset: 0x00121DC9
		internal MemberReference()
		{
		}

		// Token: 0x060052F3 RID: 21235 RVA: 0x00123BD1 File Offset: 0x00121DD1
		internal void Set(int idRef)
		{
			this.idRef = idRef;
		}

		// Token: 0x060052F4 RID: 21236 RVA: 0x00123BDA File Offset: 0x00121DDA
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(9);
			sout.WriteInt32(this.idRef);
		}

		// Token: 0x060052F5 RID: 21237 RVA: 0x00123BF0 File Offset: 0x00121DF0
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.idRef = input.ReadInt32();
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x00123BFE File Offset: 0x00121DFE
		public void Dump()
		{
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x00123C00 File Offset: 0x00121E00
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002546 RID: 9542
		internal int idRef;
	}
}
