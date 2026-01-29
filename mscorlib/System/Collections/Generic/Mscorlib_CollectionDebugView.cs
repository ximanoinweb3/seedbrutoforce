using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x0200049E RID: 1182
	internal sealed class Mscorlib_CollectionDebugView<T>
	{
		// Token: 0x06003991 RID: 14737 RVA: 0x000DAE5E File Offset: 0x000D905E
		public Mscorlib_CollectionDebugView(ICollection<T> collection)
		{
			if (collection == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collection);
			}
			this.collection = collection;
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000DAE78 File Offset: 0x000D9078
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				T[] array = new !0[this.collection.Count];
				this.collection.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x04001898 RID: 6296
		private ICollection<T> collection;
	}
}
