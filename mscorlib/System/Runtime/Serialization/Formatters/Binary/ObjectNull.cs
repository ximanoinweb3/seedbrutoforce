using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000764 RID: 1892
	internal sealed class ObjectNull : IStreamable
	{
		// Token: 0x060052F8 RID: 21240 RVA: 0x00123C0D File Offset: 0x00121E0D
		internal ObjectNull()
		{
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x00123C15 File Offset: 0x00121E15
		internal void SetNullCount(int nullCount)
		{
			this.nullCount = nullCount;
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x00123C20 File Offset: 0x00121E20
		public void Write(__BinaryWriter sout)
		{
			if (this.nullCount == 1)
			{
				sout.WriteByte(10);
				return;
			}
			if (this.nullCount < 256)
			{
				sout.WriteByte(13);
				sout.WriteByte((byte)this.nullCount);
				return;
			}
			sout.WriteByte(14);
			sout.WriteInt32(this.nullCount);
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x00123C76 File Offset: 0x00121E76
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.Read(input, BinaryHeaderEnum.ObjectNull);
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x00123C84 File Offset: 0x00121E84
		public void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum)
		{
			switch (binaryHeaderEnum)
			{
			case BinaryHeaderEnum.ObjectNull:
				this.nullCount = 1;
				return;
			case BinaryHeaderEnum.MessageEnd:
			case BinaryHeaderEnum.Assembly:
				break;
			case BinaryHeaderEnum.ObjectNullMultiple256:
				this.nullCount = (int)input.ReadByte();
				return;
			case BinaryHeaderEnum.ObjectNullMultiple:
				this.nullCount = input.ReadInt32();
				break;
			default:
				return;
			}
		}

		// Token: 0x060052FD RID: 21245 RVA: 0x00123CD0 File Offset: 0x00121ED0
		public void Dump()
		{
		}

		// Token: 0x060052FE RID: 21246 RVA: 0x00123CD2 File Offset: 0x00121ED2
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			if (BCLDebug.CheckEnabled("BINARY") && this.nullCount != 1)
			{
				int num = this.nullCount;
			}
		}

		// Token: 0x04002547 RID: 9543
		internal int nullCount;
	}
}
