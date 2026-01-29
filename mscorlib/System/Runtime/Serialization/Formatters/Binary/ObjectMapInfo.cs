using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200074F RID: 1871
	internal sealed class ObjectMapInfo
	{
		// Token: 0x0600528A RID: 21130 RVA: 0x00121E89 File Offset: 0x00120089
		internal ObjectMapInfo(int objectId, int numMembers, string[] memberNames, Type[] memberTypes)
		{
			this.objectId = objectId;
			this.numMembers = numMembers;
			this.memberNames = memberNames;
			this.memberTypes = memberTypes;
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x00121EB0 File Offset: 0x001200B0
		internal bool isCompatible(int numMembers, string[] memberNames, Type[] memberTypes)
		{
			bool result = true;
			if (this.numMembers == numMembers)
			{
				for (int i = 0; i < numMembers; i++)
				{
					if (!this.memberNames[i].Equals(memberNames[i]))
					{
						result = false;
						break;
					}
					if (memberTypes != null && this.memberTypes[i] != memberTypes[i])
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040024F9 RID: 9465
		internal int objectId;

		// Token: 0x040024FA RID: 9466
		private int numMembers;

		// Token: 0x040024FB RID: 9467
		private string[] memberNames;

		// Token: 0x040024FC RID: 9468
		private Type[] memberTypes;
	}
}
