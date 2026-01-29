using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000765 RID: 1893
	internal sealed class MessageEnd : IStreamable
	{
		// Token: 0x060052FF RID: 21247 RVA: 0x00123CF6 File Offset: 0x00121EF6
		internal MessageEnd()
		{
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x00123CFE File Offset: 0x00121EFE
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(11);
		}

		// Token: 0x06005301 RID: 21249 RVA: 0x00123D08 File Offset: 0x00121F08
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x06005302 RID: 21250 RVA: 0x00123D0A File Offset: 0x00121F0A
		public void Dump()
		{
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x00123D0C File Offset: 0x00121F0C
		public void Dump(Stream sout)
		{
		}

		// Token: 0x06005304 RID: 21252 RVA: 0x00123D10 File Offset: 0x00121F10
		[Conditional("_LOGGING")]
		private void DumpInternal(Stream sout)
		{
			if (BCLDebug.CheckEnabled("BINARY") && sout != null && sout.CanSeek)
			{
				long length = sout.Length;
			}
		}
	}
}
