using System;

namespace System.Security.Policy
{
	// Token: 0x0200031F RID: 799
	internal class CodeGroupPositionMarker
	{
		// Token: 0x060028D2 RID: 10450 RVA: 0x00096AD0 File Offset: 0x00094CD0
		internal CodeGroupPositionMarker(int elementIndex, int groupIndex, SecurityElement element)
		{
			this.elementIndex = elementIndex;
			this.groupIndex = groupIndex;
			this.element = element;
		}

		// Token: 0x04001073 RID: 4211
		internal int elementIndex;

		// Token: 0x04001074 RID: 4212
		internal int groupIndex;

		// Token: 0x04001075 RID: 4213
		internal SecurityElement element;
	}
}
