using System;
using System.Runtime.Remoting.Channels;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x0200078D RID: 1933
	[Serializable]
	internal sealed class ChannelInfo : IChannelInfo
	{
		// Token: 0x06005473 RID: 21619 RVA: 0x0012B5CA File Offset: 0x001297CA
		[SecurityCritical]
		internal ChannelInfo()
		{
			this.ChannelData = ChannelServices.CurrentChannelData;
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x0012B5DD File Offset: 0x001297DD
		// (set) Token: 0x06005475 RID: 21621 RVA: 0x0012B5E5 File Offset: 0x001297E5
		public object[] ChannelData
		{
			[SecurityCritical]
			get
			{
				return this.channelData;
			}
			[SecurityCritical]
			set
			{
				this.channelData = value;
			}
		}

		// Token: 0x040026AD RID: 9901
		private object[] channelData;
	}
}
