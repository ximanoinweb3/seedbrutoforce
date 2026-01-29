using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200075B RID: 1883
	internal sealed class BinaryObjectString : IStreamable
	{
		// Token: 0x060052C4 RID: 21188 RVA: 0x0012321A File Offset: 0x0012141A
		internal BinaryObjectString()
		{
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x00123222 File Offset: 0x00121422
		internal void Set(int objectId, string value)
		{
			this.objectId = objectId;
			this.value = value;
		}

		// Token: 0x060052C6 RID: 21190 RVA: 0x00123232 File Offset: 0x00121432
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(6);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.value);
		}

		// Token: 0x060052C7 RID: 21191 RVA: 0x00123253 File Offset: 0x00121453
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.value = input.ReadString();
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x0012326D File Offset: 0x0012146D
		public void Dump()
		{
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x0012326F File Offset: 0x0012146F
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x04002525 RID: 9509
		internal int objectId;

		// Token: 0x04002526 RID: 9510
		internal string value;
	}
}
