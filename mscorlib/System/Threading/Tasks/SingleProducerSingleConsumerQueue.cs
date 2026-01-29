using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks
{
	// Token: 0x02000557 RID: 1367
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(SingleProducerSingleConsumerQueue<>.SingleProducerSingleConsumerQueue_DebugView))]
	internal sealed class SingleProducerSingleConsumerQueue<T> : IProducerConsumerQueue<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06004144 RID: 16708 RVA: 0x000F284C File Offset: 0x000F0A4C
		internal SingleProducerSingleConsumerQueue()
		{
			this.m_head = (this.m_tail = new SingleProducerSingleConsumerQueue<!0>.Segment(32));
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x000F287C File Offset: 0x000F0A7C
		public void Enqueue(T item)
		{
			SingleProducerSingleConsumerQueue<T>.Segment tail = this.m_tail;
			T[] array = tail.m_array;
			int last = tail.m_state.m_last;
			int num = last + 1 & array.Length - 1;
			if (num != tail.m_state.m_firstCopy)
			{
				array[last] = item;
				tail.m_state.m_last = num;
				return;
			}
			this.EnqueueSlow(item, ref tail);
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x000F28E0 File Offset: 0x000F0AE0
		private void EnqueueSlow(T item, ref SingleProducerSingleConsumerQueue<T>.Segment segment)
		{
			if (segment.m_state.m_firstCopy != segment.m_state.m_first)
			{
				segment.m_state.m_firstCopy = segment.m_state.m_first;
				this.Enqueue(item);
				return;
			}
			int num = this.m_tail.m_array.Length << 1;
			if (num > 16777216)
			{
				num = 16777216;
			}
			SingleProducerSingleConsumerQueue<T>.Segment segment2 = new SingleProducerSingleConsumerQueue<!0>.Segment(num);
			segment2.m_array[0] = item;
			segment2.m_state.m_last = 1;
			segment2.m_state.m_lastCopy = 1;
			try
			{
			}
			finally
			{
				Volatile.Write<SingleProducerSingleConsumerQueue<T>.Segment>(ref this.m_tail.m_next, segment2);
				this.m_tail = segment2;
			}
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x000F29A8 File Offset: 0x000F0BA8
		public bool TryDequeue(out T result)
		{
			SingleProducerSingleConsumerQueue<T>.Segment head = this.m_head;
			T[] array = head.m_array;
			int first = head.m_state.m_first;
			if (first != head.m_state.m_lastCopy)
			{
				result = array[first];
				array[first] = default(!0);
				head.m_state.m_first = (first + 1 & array.Length - 1);
				return true;
			}
			return this.TryDequeueSlow(ref head, ref array, out result);
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x000F2A24 File Offset: 0x000F0C24
		private bool TryDequeueSlow(ref SingleProducerSingleConsumerQueue<T>.Segment segment, ref T[] array, out T result)
		{
			if (segment.m_state.m_last != segment.m_state.m_lastCopy)
			{
				segment.m_state.m_lastCopy = segment.m_state.m_last;
				return this.TryDequeue(out result);
			}
			if (segment.m_next != null && segment.m_state.m_first == segment.m_state.m_last)
			{
				segment = segment.m_next;
				array = segment.m_array;
				this.m_head = segment;
			}
			int first = segment.m_state.m_first;
			if (first == segment.m_state.m_last)
			{
				result = default(!0);
				return false;
			}
			result = array[first];
			array[first] = default(!0);
			segment.m_state.m_first = (first + 1 & segment.m_array.Length - 1);
			segment.m_state.m_lastCopy = segment.m_state.m_last;
			return true;
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x000F2B34 File Offset: 0x000F0D34
		public bool TryPeek(out T result)
		{
			SingleProducerSingleConsumerQueue<T>.Segment head = this.m_head;
			T[] array = head.m_array;
			int first = head.m_state.m_first;
			if (first != head.m_state.m_lastCopy)
			{
				result = array[first];
				return true;
			}
			return this.TryPeekSlow(ref head, ref array, out result);
		}

		// Token: 0x0600414A RID: 16714 RVA: 0x000F2B88 File Offset: 0x000F0D88
		private bool TryPeekSlow(ref SingleProducerSingleConsumerQueue<T>.Segment segment, ref T[] array, out T result)
		{
			if (segment.m_state.m_last != segment.m_state.m_lastCopy)
			{
				segment.m_state.m_lastCopy = segment.m_state.m_last;
				return this.TryPeek(out result);
			}
			if (segment.m_next != null && segment.m_state.m_first == segment.m_state.m_last)
			{
				segment = segment.m_next;
				array = segment.m_array;
				this.m_head = segment;
			}
			int first = segment.m_state.m_first;
			if (first == segment.m_state.m_last)
			{
				result = default(!0);
				return false;
			}
			result = array[first];
			return true;
		}

		// Token: 0x0600414B RID: 16715 RVA: 0x000F2C50 File Offset: 0x000F0E50
		public bool TryDequeueIf(Predicate<T> predicate, out T result)
		{
			SingleProducerSingleConsumerQueue<T>.Segment head = this.m_head;
			T[] array = head.m_array;
			int first = head.m_state.m_first;
			if (first == head.m_state.m_lastCopy)
			{
				return this.TryDequeueIfSlow(predicate, ref head, ref array, out result);
			}
			result = array[first];
			if (predicate == null || predicate(result))
			{
				array[first] = default(!0);
				head.m_state.m_first = (first + 1 & array.Length - 1);
				return true;
			}
			result = default(!0);
			return false;
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x000F2CE4 File Offset: 0x000F0EE4
		private bool TryDequeueIfSlow(Predicate<T> predicate, ref SingleProducerSingleConsumerQueue<T>.Segment segment, ref T[] array, out T result)
		{
			if (segment.m_state.m_last != segment.m_state.m_lastCopy)
			{
				segment.m_state.m_lastCopy = segment.m_state.m_last;
				return this.TryDequeueIf(predicate, out result);
			}
			if (segment.m_next != null && segment.m_state.m_first == segment.m_state.m_last)
			{
				segment = segment.m_next;
				array = segment.m_array;
				this.m_head = segment;
			}
			int first = segment.m_state.m_first;
			if (first == segment.m_state.m_last)
			{
				result = default(!0);
				return false;
			}
			result = array[first];
			if (predicate == null || predicate(result))
			{
				array[first] = default(!0);
				segment.m_state.m_first = (first + 1 & segment.m_array.Length - 1);
				segment.m_state.m_lastCopy = segment.m_state.m_last;
				return true;
			}
			result = default(!0);
			return false;
		}

		// Token: 0x0600414D RID: 16717 RVA: 0x000F2E14 File Offset: 0x000F1014
		public void Clear()
		{
			T t;
			while (this.TryDequeue(out t))
			{
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x000F2E2C File Offset: 0x000F102C
		public bool IsEmpty
		{
			get
			{
				SingleProducerSingleConsumerQueue<T>.Segment head = this.m_head;
				return head.m_state.m_first == head.m_state.m_lastCopy && head.m_state.m_first == head.m_state.m_last && head.m_next == null;
			}
		}

		// Token: 0x0600414F RID: 16719 RVA: 0x000F2E85 File Offset: 0x000F1085
		public IEnumerator<T> GetEnumerator()
		{
			SingleProducerSingleConsumerQueue<T>.Segment segment;
			for (segment = this.m_head; segment != null; segment = segment.m_next)
			{
				for (int pt = segment.m_state.m_first; pt != segment.m_state.m_last; pt = (pt + 1 & segment.m_array.Length - 1))
				{
					yield return segment.m_array[pt];
				}
			}
			segment = null;
			yield break;
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x000F2E94 File Offset: 0x000F1094
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x000F2E9C File Offset: 0x000F109C
		public int Count
		{
			get
			{
				int num = 0;
				for (SingleProducerSingleConsumerQueue<T>.Segment segment = this.m_head; segment != null; segment = segment.m_next)
				{
					int num2 = segment.m_array.Length;
					int first;
					int last;
					do
					{
						first = segment.m_state.m_first;
						last = segment.m_state.m_last;
					}
					while (first != segment.m_state.m_first);
					num += (last - first & num2 - 1);
				}
				return num;
			}
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x000F2F04 File Offset: 0x000F1104
		int IProducerConsumerQueue<!0>.GetCountSafe(object syncObj)
		{
			int count;
			lock (syncObj)
			{
				count = this.Count;
			}
			return count;
		}

		// Token: 0x04001AE0 RID: 6880
		private const int INIT_SEGMENT_SIZE = 32;

		// Token: 0x04001AE1 RID: 6881
		private const int MAX_SEGMENT_SIZE = 16777216;

		// Token: 0x04001AE2 RID: 6882
		private volatile SingleProducerSingleConsumerQueue<T>.Segment m_head;

		// Token: 0x04001AE3 RID: 6883
		private volatile SingleProducerSingleConsumerQueue<T>.Segment m_tail;

		// Token: 0x02000BF3 RID: 3059
		[StructLayout(LayoutKind.Sequential)]
		private sealed class Segment
		{
			// Token: 0x06006EE9 RID: 28393 RVA: 0x0017DE6E File Offset: 0x0017C06E
			internal Segment(int size)
			{
				this.m_array = new !0[size];
			}

			// Token: 0x040035FF RID: 13823
			internal SingleProducerSingleConsumerQueue<T>.Segment m_next;

			// Token: 0x04003600 RID: 13824
			internal readonly T[] m_array;

			// Token: 0x04003601 RID: 13825
			internal SingleProducerSingleConsumerQueue<T>.SegmentState m_state;
		}

		// Token: 0x02000BF4 RID: 3060
		private struct SegmentState
		{
			// Token: 0x04003602 RID: 13826
			internal PaddingFor32 m_pad0;

			// Token: 0x04003603 RID: 13827
			internal volatile int m_first;

			// Token: 0x04003604 RID: 13828
			internal int m_lastCopy;

			// Token: 0x04003605 RID: 13829
			internal PaddingFor32 m_pad1;

			// Token: 0x04003606 RID: 13830
			internal int m_firstCopy;

			// Token: 0x04003607 RID: 13831
			internal volatile int m_last;

			// Token: 0x04003608 RID: 13832
			internal PaddingFor32 m_pad2;
		}

		// Token: 0x02000BF5 RID: 3061
		private sealed class SingleProducerSingleConsumerQueue_DebugView
		{
			// Token: 0x06006EEA RID: 28394 RVA: 0x0017DE82 File Offset: 0x0017C082
			public SingleProducerSingleConsumerQueue_DebugView(SingleProducerSingleConsumerQueue<T> queue)
			{
				this.m_queue = queue;
			}

			// Token: 0x1700131C RID: 4892
			// (get) Token: 0x06006EEB RID: 28395 RVA: 0x0017DE94 File Offset: 0x0017C094
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public T[] Items
			{
				get
				{
					List<T> list = new List<!0>();
					foreach (T item in this.m_queue)
					{
						list.Add(item);
					}
					return list.ToArray();
				}
			}

			// Token: 0x04003609 RID: 13833
			private readonly SingleProducerSingleConsumerQueue<T> m_queue;
		}
	}
}
