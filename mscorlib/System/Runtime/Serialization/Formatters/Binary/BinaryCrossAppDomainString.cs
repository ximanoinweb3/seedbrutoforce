using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200075C RID: 1884
	internal sealed class BinaryCrossAppDomainString : IStreamable
	{
		// Token: 0x060052CA RID: 21194 RVA: 0x0012327C File Offset: 0x0012147C
		internal BinaryCrossAppDomainString()
		{
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x00123284 File Offset: 0x00121484
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(19);
			sout.WriteInt32(this.objectId);
			sout.WriteInt32(this.value);
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x001232A6 File Offset: 0x001214A6
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadInt32();
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x001232C0 File Offset: 0x001214C0
		public void Dump()
		{
		}

		// Token: 0x060052CE RID: 21198 RVA: 0x001232C2 File Offset: 0x001214C2
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002527 RID: 9511
		internal int objectId;

		// Token: 0x04002528 RID: 9512
		internal int value;
	}
}
