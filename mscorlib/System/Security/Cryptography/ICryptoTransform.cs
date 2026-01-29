using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000245 RID: 581
	[ComVisible(true)]
	public interface ICryptoTransform : IDisposable
	{
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060020B5 RID: 8373
		int InputBlockSize { get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060020B6 RID: 8374
		int OutputBlockSize { get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060020B7 RID: 8375
		bool CanTransformMultipleBlocks { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060020B8 RID: 8376
		bool CanReuseTransform { get; }

		// Token: 0x060020B9 RID: 8377
		int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

		// Token: 0x060020BA RID: 8378
		byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
	}
}
