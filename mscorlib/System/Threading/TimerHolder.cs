using System;
using System.Runtime.CompilerServices;
using System.Threading.NetCore;

namespace System.Threading
{
	// Token: 0x02000503 RID: 1283
	internal sealed class TimerHolder
	{
		// Token: 0x06003D24 RID: 15652 RVA: 0x000E3AB9 File Offset: 0x000E1CB9
		public TimerHolder(object timer)
		{
			this.m_timer = timer;
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x000E3AC8 File Offset: 0x000E1CC8
		~TimerHolder()
		{
			if (!Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				if (Timer.UseNetCoreTimer)
				{
					this.NetCoreTimer.Close();
				}
				else
				{
					this.NetFxTimer.Close();
				}
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06003D26 RID: 15654 RVA: 0x000E3B24 File Offset: 0x000E1D24
		private TimerQueueTimer NetFxTimer
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (TimerQueueTimer)this.m_timer;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x000E3B31 File Offset: 0x000E1D31
		private TimerQueueTimer NetCoreTimer
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (TimerQueueTimer)this.m_timer;
			}
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x000E3B3E File Offset: 0x000E1D3E
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Change(uint dueTime, uint period)
		{
			if (!Timer.UseNetCoreTimer)
			{
				return this.NetFxTimer.Change(dueTime, period);
			}
			return this.NetCoreTimer.Change(dueTime, period);
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x000E3B62 File Offset: 0x000E1D62
		public void Close()
		{
			if (Timer.UseNetCoreTimer)
			{
				this.NetCoreTimer.Close();
			}
			else
			{
				this.NetFxTimer.Close();
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000E3B8C File Offset: 0x000E1D8C
		public bool Close(WaitHandle notifyObject)
		{
			bool result = Timer.UseNetCoreTimer ? this.NetCoreTimer.Close(notifyObject) : this.NetFxTimer.Close(notifyObject);
			GC.SuppressFinalize(this);
			return result;
		}

		// Token: 0x0400198A RID: 6538
		private object m_timer;
	}
}
