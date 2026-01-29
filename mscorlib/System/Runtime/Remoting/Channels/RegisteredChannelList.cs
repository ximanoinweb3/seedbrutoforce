using System;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007FD RID: 2045
	internal class RegisteredChannelList
	{
		// Token: 0x06005868 RID: 22632 RVA: 0x0013746D File Offset: 0x0013566D
		internal RegisteredChannelList()
		{
			this._channels = new RegisteredChannel[0];
		}

		// Token: 0x06005869 RID: 22633 RVA: 0x00137481 File Offset: 0x00135681
		internal RegisteredChannelList(RegisteredChannel[] channels)
		{
			this._channels = channels;
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x0600586A RID: 22634 RVA: 0x00137490 File Offset: 0x00135690
		internal RegisteredChannel[] RegisteredChannels
		{
			get
			{
				return this._channels;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x0600586B RID: 22635 RVA: 0x00137498 File Offset: 0x00135698
		internal int Count
		{
			get
			{
				if (this._channels == null)
				{
					return 0;
				}
				return this._channels.Length;
			}
		}

		// Token: 0x0600586C RID: 22636 RVA: 0x001374AC File Offset: 0x001356AC
		internal IChannel GetChannel(int index)
		{
			return this._channels[index].Channel;
		}

		// Token: 0x0600586D RID: 22637 RVA: 0x001374BB File Offset: 0x001356BB
		internal bool IsSender(int index)
		{
			return this._channels[index].IsSender();
		}

		// Token: 0x0600586E RID: 22638 RVA: 0x001374CA File Offset: 0x001356CA
		internal bool IsReceiver(int index)
		{
			return this._channels[index].IsReceiver();
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x0600586F RID: 22639 RVA: 0x001374DC File Offset: 0x001356DC
		internal int ReceiverCount
		{
			get
			{
				if (this._channels == null)
				{
					return 0;
				}
				int num = 0;
				for (int i = 0; i < this._channels.Length; i++)
				{
					if (this.IsReceiver(i))
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x06005870 RID: 22640 RVA: 0x00137518 File Offset: 0x00135718
		internal int FindChannelIndex(IChannel channel)
		{
			for (int i = 0; i < this._channels.Length; i++)
			{
				if (channel == this.GetChannel(i))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06005871 RID: 22641 RVA: 0x00137548 File Offset: 0x00135748
		[SecurityCritical]
		internal int FindChannelIndex(string name)
		{
			for (int i = 0; i < this._channels.Length; i++)
			{
				if (string.Compare(name, this.GetChannel(i).ChannelName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04002812 RID: 10258
		private RegisteredChannel[] _channels;
	}
}
