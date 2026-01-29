using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004E1 RID: 1249
	internal sealed class Gen2GcCallback : CriticalFinalizerObject
	{
		// Token: 0x06003BAD RID: 15277 RVA: 0x000E10D8 File Offset: 0x000DF2D8
		[SecuritySafeCritical]
		public Gen2GcCallback()
		{
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x000E10E0 File Offset: 0x000DF2E0
		public static void Register(Func<object, bool> callback, object targetObj)
		{
			Gen2GcCallback gen2GcCallback = new Gen2GcCallback();
			gen2GcCallback.Setup(callback, targetObj);
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x000E10FB File Offset: 0x000DF2FB
		[SecuritySafeCritical]
		private void Setup(Func<object, bool> callback, object targetObj)
		{
			this.m_callback = callback;
			this.m_weakTargetObj = GCHandle.Alloc(targetObj, GCHandleType.Weak);
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x000E1114 File Offset: 0x000DF314
		[SecuritySafeCritical]
		protected override void Finalize()
		{
			try
			{
				if (this.m_weakTargetObj.IsAllocated)
				{
					object target = this.m_weakTargetObj.Target;
					if (target == null)
					{
						this.m_weakTargetObj.Free();
					}
					else
					{
						try
						{
							if (!this.m_callback(target))
							{
								return;
							}
						}
						catch
						{
						}
						if (!Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload())
						{
							GC.ReRegisterForFinalize(this);
						}
					}
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x0400191C RID: 6428
		private Func<object, bool> m_callback;

		// Token: 0x0400191D RID: 6429
		private GCHandle m_weakTargetObj;
	}
}
