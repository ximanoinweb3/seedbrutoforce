using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000757 RID: 1879
	internal sealed class BinaryCrossAppDomainAssembly : IStreamable
	{
		// Token: 0x060052AA RID: 21162 RVA: 0x001225C0 File Offset: 0x001207C0
		internal BinaryCrossAppDomainAssembly()
		{
		}

		// Token: 0x060052AB RID: 21163 RVA: 0x001225C8 File Offset: 0x001207C8
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(20);
			sout.WriteInt32(this.assemId);
			sout.WriteInt32(this.assemblyIndex);
		}

		// Token: 0x060052AC RID: 21164 RVA: 0x001225EA File Offset: 0x001207EA
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyIndex = input.ReadInt32();
		}

		// Token: 0x060052AD RID: 21165 RVA: 0x00122604 File Offset: 0x00120804
		public void Dump()
		{
		}

		// Token: 0x060052AE RID: 21166 RVA: 0x00122606 File Offset: 0x00120806
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002508 RID: 9480
		internal int assemId;

		// Token: 0x04002509 RID: 9481
		internal int assemblyIndex;
	}
}
