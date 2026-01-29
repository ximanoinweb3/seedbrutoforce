using System;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009F4 RID: 2548
	internal sealed class CLRIKeyValuePairImpl<K, V> : IKeyValuePair<!0, !1>
	{
		// Token: 0x060064D7 RID: 25815 RVA: 0x00155174 File Offset: 0x00153374
		public CLRIKeyValuePairImpl([In] ref KeyValuePair<K, V> pair)
		{
			this._pair = pair;
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060064D8 RID: 25816 RVA: 0x00155188 File Offset: 0x00153388
		public K Key
		{
			get
			{
				return this._pair.Key;
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060064D9 RID: 25817 RVA: 0x001551A4 File Offset: 0x001533A4
		public V Value
		{
			get
			{
				return this._pair.Value;
			}
		}

		// Token: 0x060064DA RID: 25818 RVA: 0x001551C0 File Offset: 0x001533C0
		internal static object BoxHelper(object pair)
		{
			KeyValuePair<K, V> keyValuePair = (KeyValuePair<!0, !1>)pair;
			return new CLRIKeyValuePairImpl<!0, !1>(ref keyValuePair);
		}

		// Token: 0x060064DB RID: 25819 RVA: 0x001551DC File Offset: 0x001533DC
		internal static object UnboxHelper(object wrapper)
		{
			CLRIKeyValuePairImpl<K, V> clrikeyValuePairImpl = (CLRIKeyValuePairImpl<!0, !1>)wrapper;
			return clrikeyValuePairImpl._pair;
		}

		// Token: 0x060064DC RID: 25820 RVA: 0x001551FC File Offset: 0x001533FC
		public override string ToString()
		{
			return this._pair.ToString();
		}

		// Token: 0x04002C89 RID: 11401
		private readonly KeyValuePair<K, V> _pair;
	}
}
