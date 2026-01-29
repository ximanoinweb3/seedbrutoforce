using System;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007E4 RID: 2020
	internal class ArrayWithSize
	{
		// Token: 0x060057B1 RID: 22449 RVA: 0x001347FE File Offset: 0x001329FE
		internal ArrayWithSize(IDynamicMessageSink[] sinks, int count)
		{
			this.Sinks = sinks;
			this.Count = count;
		}

		// Token: 0x040027BE RID: 10174
		internal IDynamicMessageSink[] Sinks;

		// Token: 0x040027BF RID: 10175
		internal int Count;
	}
}
