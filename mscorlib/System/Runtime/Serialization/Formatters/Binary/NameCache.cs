using System;
using System.Collections.Concurrent;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200076C RID: 1900
	internal sealed class NameCache
	{
		// Token: 0x0600532A RID: 21290 RVA: 0x001247E8 File Offset: 0x001229E8
		internal object GetCachedValue(string name)
		{
			this.name = name;
			object result;
			if (!NameCache.ht.TryGetValue(name, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x0600532B RID: 21291 RVA: 0x0012480E File Offset: 0x00122A0E
		internal void SetCachedValue(object value)
		{
			NameCache.ht[this.name] = value;
		}

		// Token: 0x0400259B RID: 9627
		private static ConcurrentDictionary<string, object> ht = new ConcurrentDictionary<string, object>();

		// Token: 0x0400259C RID: 9628
		private string name;
	}
}
