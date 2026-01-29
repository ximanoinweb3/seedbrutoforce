using System;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Channels;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x02000783 RID: 1923
	internal class DelayLoadClientChannelEntry
	{
		// Token: 0x0600541A RID: 21530 RVA: 0x0012A53E File Offset: 0x0012873E
		internal DelayLoadClientChannelEntry(RemotingXmlConfigFileData.ChannelEntry entry, bool ensureSecurity)
		{
			this._entry = entry;
			this._channel = null;
			this._bRegistered = false;
			this._ensureSecurity = ensureSecurity;
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x0012A562 File Offset: 0x00128762
		internal IChannelSender Channel
		{
			[SecurityCritical]
			get
			{
				if (this._channel == null && !this._bRegistered)
				{
					this._channel = (IChannelSender)RemotingConfigHandler.CreateChannelFromConfigEntry(this._entry);
					this._entry = null;
				}
				return this._channel;
			}
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x0012A597 File Offset: 0x00128797
		internal void RegisterChannel()
		{
			ChannelServices.RegisterChannel(this._channel, this._ensureSecurity);
			this._bRegistered = true;
			this._channel = null;
		}

		// Token: 0x04002683 RID: 9859
		private RemotingXmlConfigFileData.ChannelEntry _entry;

		// Token: 0x04002684 RID: 9860
		private IChannelSender _channel;

		// Token: 0x04002685 RID: 9861
		private bool _bRegistered;

		// Token: 0x04002686 RID: 9862
		private bool _ensureSecurity;
	}
}
