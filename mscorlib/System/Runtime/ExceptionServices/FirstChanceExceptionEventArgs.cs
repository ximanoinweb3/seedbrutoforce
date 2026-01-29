using System;
using System.Runtime.ConstrainedExecution;

namespace System.Runtime.ExceptionServices
{
	// Token: 0x0200077C RID: 1916
	public class FirstChanceExceptionEventArgs : EventArgs
	{
		// Token: 0x060053D9 RID: 21465 RVA: 0x00129787 File Offset: 0x00127987
		public FirstChanceExceptionEventArgs(Exception exception)
		{
			this.m_Exception = exception;
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x060053DA RID: 21466 RVA: 0x00129796 File Offset: 0x00127996
		public Exception Exception
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x04002664 RID: 9828
		private Exception m_Exception;
	}
}
