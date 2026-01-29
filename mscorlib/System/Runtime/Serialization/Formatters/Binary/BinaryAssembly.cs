using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000756 RID: 1878
	internal sealed class BinaryAssembly : IStreamable
	{
		// Token: 0x060052A4 RID: 21156 RVA: 0x0012255D File Offset: 0x0012075D
		internal BinaryAssembly()
		{
		}

		// Token: 0x060052A5 RID: 21157 RVA: 0x00122565 File Offset: 0x00120765
		internal void Set(int assemId, string assemblyString)
		{
			this.assemId = assemId;
			this.assemblyString = assemblyString;
		}

		// Token: 0x060052A6 RID: 21158 RVA: 0x00122575 File Offset: 0x00120775
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(12);
			sout.WriteInt32(this.assemId);
			sout.WriteString(this.assemblyString);
		}

		// Token: 0x060052A7 RID: 21159 RVA: 0x00122597 File Offset: 0x00120797
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.assemId = input.ReadInt32();
			this.assemblyString = input.ReadString();
		}

		// Token: 0x060052A8 RID: 21160 RVA: 0x001225B1 File Offset: 0x001207B1
		public void Dump()
		{
		}

		// Token: 0x060052A9 RID: 21161 RVA: 0x001225B3 File Offset: 0x001207B3
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002506 RID: 9478
		internal int assemId;

		// Token: 0x04002507 RID: 9479
		internal string assemblyString;
	}
}
