using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200053B RID: 1339
	internal interface ITaskCompletionAction
	{
		// Token: 0x06004035 RID: 16437
		void Invoke(Task completingTask);
	}
}
