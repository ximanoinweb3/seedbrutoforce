using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200075F RID: 1887
	internal sealed class BinaryObjectWithMap : IStreamable
	{
		// Token: 0x060052DA RID: 21210 RVA: 0x00123379 File Offset: 0x00121579
		internal BinaryObjectWithMap()
		{
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x00123381 File Offset: 0x00121581
		internal BinaryObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
			this.binaryHeaderEnum = binaryHeaderEnum;
		}

		// Token: 0x060052DC RID: 21212 RVA: 0x00123390 File Offset: 0x00121590
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId)
		{
			this.objectId = objectId;
			this.name = name;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.assemId = assemId;
			if (assemId > 0)
			{
				this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMapAssemId;
				return;
			}
			this.binaryHeaderEnum = BinaryHeaderEnum.ObjectWithMap;
		}

		// Token: 0x060052DD RID: 21213 RVA: 0x001233CC File Offset: 0x001215CC
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte((byte)this.binaryHeaderEnum);
			sout.WriteInt32(this.objectId);
			sout.WriteString(this.name);
			sout.WriteInt32(this.numMembers);
			for (int i = 0; i < this.numMembers; i++)
			{
				sout.WriteString(this.memberNames[i]);
			}
			if (this.assemId > 0)
			{
				sout.WriteInt32(this.assemId);
			}
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x00123440 File Offset: 0x00121640
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.name = input.ReadString();
			this.numMembers = input.ReadInt32();
			this.memberNames = new string[this.numMembers];
			for (int i = 0; i < this.numMembers; i++)
			{
				this.memberNames[i] = input.ReadString();
			}
			if (this.binaryHeaderEnum == BinaryHeaderEnum.ObjectWithMapAssemId)
			{
				this.assemId = input.ReadInt32();
			}
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x001234B6 File Offset: 0x001216B6
		public void Dump()
		{
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x001234B8 File Offset: 0x001216B8
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY"))
			{
				for (int i = 0; i < this.numMembers; i++)
				{
				}
				BinaryHeaderEnum binaryHeaderEnum = this.binaryHeaderEnum;
			}
		}

		// Token: 0x0400252C RID: 9516
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x0400252D RID: 9517
		internal int objectId;

		// Token: 0x0400252E RID: 9518
		internal string name;

		// Token: 0x0400252F RID: 9519
		internal int numMembers;

		// Token: 0x04002530 RID: 9520
		internal string[] memberNames;

		// Token: 0x04002531 RID: 9521
		internal int assemId;
	}
}
