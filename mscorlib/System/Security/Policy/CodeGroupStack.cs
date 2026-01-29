using System;
using System.Collections;

namespace System.Security.Policy
{
	// Token: 0x0200033A RID: 826
	internal sealed class CodeGroupStack
	{
		// Token: 0x060029EC RID: 10732 RVA: 0x0009BF53 File Offset: 0x0009A153
		internal CodeGroupStack()
		{
			this.m_array = new ArrayList();
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x0009BF66 File Offset: 0x0009A166
		internal void Push(CodeGroupStackFrame element)
		{
			this.m_array.Add(element);
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x0009BF78 File Offset: 0x0009A178
		internal CodeGroupStackFrame Pop()
		{
			if (this.IsEmpty())
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_EmptyStack"));
			}
			int count = this.m_array.Count;
			CodeGroupStackFrame result = (CodeGroupStackFrame)this.m_array[count - 1];
			this.m_array.RemoveAt(count - 1);
			return result;
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x0009BFCC File Offset: 0x0009A1CC
		internal bool IsEmpty()
		{
			return this.m_array.Count == 0;
		}

		// Token: 0x040010D4 RID: 4308
		private ArrayList m_array;
	}
}
