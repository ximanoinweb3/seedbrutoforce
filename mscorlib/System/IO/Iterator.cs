using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace System.IO
{
	// Token: 0x0200018E RID: 398
	internal abstract class Iterator<TSource> : IEnumerable<!0>, IEnumerable, IEnumerator<!0>, IDisposable, IEnumerator
	{
		// Token: 0x0600188D RID: 6285 RVA: 0x00050342 File Offset: 0x0004E542
		public Iterator()
		{
			this.threadId = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x0005035A File Offset: 0x0004E55A
		public TSource Current
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x0600188F RID: 6287
		protected abstract Iterator<TSource> Clone();

		// Token: 0x06001890 RID: 6288 RVA: 0x00050362 File Offset: 0x0004E562
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x00050371 File Offset: 0x0004E571
		protected virtual void Dispose(bool disposing)
		{
			this.current = default(!0);
			this.state = -1;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x00050388 File Offset: 0x0004E588
		public IEnumerator<TSource> GetEnumerator()
		{
			if (this.threadId == Thread.CurrentThread.ManagedThreadId && this.state == 0)
			{
				this.state = 1;
				return this;
			}
			Iterator<TSource> iterator = this.Clone();
			iterator.state = 1;
			return iterator;
		}

		// Token: 0x06001893 RID: 6291
		public abstract bool MoveNext();

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x000503C7 File Offset: 0x0004E5C7
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x000503D4 File Offset: 0x0004E5D4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x000503DC File Offset: 0x0004E5DC
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000885 RID: 2181
		private int threadId;

		// Token: 0x04000886 RID: 2182
		internal int state;

		// Token: 0x04000887 RID: 2183
		internal TSource current;
	}
}
