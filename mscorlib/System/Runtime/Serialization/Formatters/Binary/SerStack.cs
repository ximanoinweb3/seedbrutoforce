using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000769 RID: 1897
	internal sealed class SerStack
	{
		// Token: 0x06005313 RID: 21267 RVA: 0x001242BA File Offset: 0x001224BA
		internal SerStack()
		{
			this.stackId = "System";
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x001242E0 File Offset: 0x001224E0
		internal SerStack(string stackId)
		{
			this.stackId = stackId;
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00124304 File Offset: 0x00122504
		internal void Push(object obj)
		{
			if (this.top == this.objects.Length - 1)
			{
				this.IncreaseCapacity();
			}
			object[] array = this.objects;
			int num = this.top + 1;
			this.top = num;
			array[num] = obj;
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x00124344 File Offset: 0x00122544
		internal object Pop()
		{
			if (this.top < 0)
			{
				return null;
			}
			object result = this.objects[this.top];
			object[] array = this.objects;
			int num = this.top;
			this.top = num - 1;
			array[num] = null;
			return result;
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x00124384 File Offset: 0x00122584
		internal void IncreaseCapacity()
		{
			int num = this.objects.Length * 2;
			object[] destinationArray = new object[num];
			Array.Copy(this.objects, 0, destinationArray, 0, this.objects.Length);
			this.objects = destinationArray;
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x001243C0 File Offset: 0x001225C0
		internal object Peek()
		{
			if (this.top < 0)
			{
				return null;
			}
			return this.objects[this.top];
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x001243DA File Offset: 0x001225DA
		internal object PeekPeek()
		{
			if (this.top < 1)
			{
				return null;
			}
			return this.objects[this.top - 1];
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x001243F6 File Offset: 0x001225F6
		internal int Count()
		{
			return this.top + 1;
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x00124400 File Offset: 0x00122600
		internal bool IsEmpty()
		{
			return this.top <= 0;
		}

		// Token: 0x0600531C RID: 21276 RVA: 0x00124410 File Offset: 0x00122610
		[Conditional("SER_LOGGING")]
		internal void Dump()
		{
			for (int i = 0; i < this.Count(); i++)
			{
				object obj = this.objects[i];
			}
		}

		// Token: 0x04002593 RID: 9619
		internal object[] objects = new object[5];

		// Token: 0x04002594 RID: 9620
		internal string stackId;

		// Token: 0x04002595 RID: 9621
		internal int top = -1;

		// Token: 0x04002596 RID: 9622
		internal int next;
	}
}
