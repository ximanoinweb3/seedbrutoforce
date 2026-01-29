using System;
using System.Diagnostics;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000758 RID: 1880
	internal sealed class BinaryObject : IStreamable
	{
		// Token: 0x060052AF RID: 21167 RVA: 0x00122613 File Offset: 0x00120813
		internal BinaryObject()
		{
		}

		// Token: 0x060052B0 RID: 21168 RVA: 0x0012261B File Offset: 0x0012081B
		internal void Set(int objectId, int mapId)
		{
			this.objectId = objectId;
			this.mapId = mapId;
		}

		// Token: 0x060052B1 RID: 21169 RVA: 0x0012262B File Offset: 0x0012082B
		public void Write(__BinaryWriter sout)
		{
			sout.WriteByte(1);
			sout.WriteInt32(this.objectId);
			sout.WriteInt32(this.mapId);
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x0012264C File Offset: 0x0012084C
		[SecurityCritical]
		public void Read(__BinaryParser input)
		{
			this.objectId = input.ReadInt32();
			this.mapId = input.ReadInt32();
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x00122666 File Offset: 0x00120866
		public void Dump()
		{
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x00122668 File Offset: 0x00120868
		[Conditional("_LOGGING")]
		private void DumpInternal()
		{
			BCLDebug.CheckEnabled("BINARY");
		}

		// Token: 0x0400250A RID: 9482
		internal int objectId;

		// Token: 0x0400250B RID: 9483
		internal int mapId;
	}
}
