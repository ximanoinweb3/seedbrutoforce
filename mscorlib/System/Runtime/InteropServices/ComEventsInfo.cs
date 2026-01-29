using System;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000980 RID: 2432
	[SecurityCritical]
	internal class ComEventsInfo
	{
		// Token: 0x060061EA RID: 25066 RVA: 0x0014D170 File Offset: 0x0014B370
		private ComEventsInfo(object rcw)
		{
			this._rcw = rcw;
		}

		// Token: 0x060061EB RID: 25067 RVA: 0x0014D180 File Offset: 0x0014B380
		[SecuritySafeCritical]
		~ComEventsInfo()
		{
			this._sinks = ComEventsSink.RemoveAll(this._sinks);
		}

		// Token: 0x060061EC RID: 25068 RVA: 0x0014D1B8 File Offset: 0x0014B3B8
		[SecurityCritical]
		internal static ComEventsInfo Find(object rcw)
		{
			return (ComEventsInfo)Marshal.GetComObjectData(rcw, typeof(ComEventsInfo));
		}

		// Token: 0x060061ED RID: 25069 RVA: 0x0014D1D0 File Offset: 0x0014B3D0
		[SecurityCritical]
		internal static ComEventsInfo FromObject(object rcw)
		{
			ComEventsInfo comEventsInfo = ComEventsInfo.Find(rcw);
			if (comEventsInfo == null)
			{
				comEventsInfo = new ComEventsInfo(rcw);
				Marshal.SetComObjectData(rcw, typeof(ComEventsInfo), comEventsInfo);
			}
			return comEventsInfo;
		}

		// Token: 0x060061EE RID: 25070 RVA: 0x0014D201 File Offset: 0x0014B401
		internal ComEventsSink FindSink(ref Guid iid)
		{
			return ComEventsSink.Find(this._sinks, ref iid);
		}

		// Token: 0x060061EF RID: 25071 RVA: 0x0014D210 File Offset: 0x0014B410
		internal ComEventsSink AddSink(ref Guid iid)
		{
			ComEventsSink sink = new ComEventsSink(this._rcw, iid);
			this._sinks = ComEventsSink.Add(this._sinks, sink);
			return this._sinks;
		}

		// Token: 0x060061F0 RID: 25072 RVA: 0x0014D247 File Offset: 0x0014B447
		[SecurityCritical]
		internal ComEventsSink RemoveSink(ComEventsSink sink)
		{
			this._sinks = ComEventsSink.Remove(this._sinks, sink);
			return this._sinks;
		}

		// Token: 0x04002BFA RID: 11258
		private ComEventsSink _sinks;

		// Token: 0x04002BFB RID: 11259
		private object _rcw;
	}
}
