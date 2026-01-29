using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000809 RID: 2057
	[Serializable]
	internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver
	{
		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x060058A9 RID: 22697 RVA: 0x0013811D File Offset: 0x0013631D
		// (set) Token: 0x060058AA RID: 22698 RVA: 0x00138133 File Offset: 0x00136333
		private static CrossAppDomainChannel gAppDomainChannel
		{
			get
			{
				return Thread.GetDomain().RemotingData.ChannelServicesData.xadmessageSink;
			}
			set
			{
				Thread.GetDomain().RemotingData.ChannelServicesData.xadmessageSink = value;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x060058AB RID: 22699 RVA: 0x0013814C File Offset: 0x0013634C
		internal static CrossAppDomainChannel AppDomainChannel
		{
			get
			{
				if (CrossAppDomainChannel.gAppDomainChannel == null)
				{
					CrossAppDomainChannel gAppDomainChannel = new CrossAppDomainChannel();
					object obj = CrossAppDomainChannel.staticSyncObject;
					lock (obj)
					{
						if (CrossAppDomainChannel.gAppDomainChannel == null)
						{
							CrossAppDomainChannel.gAppDomainChannel = gAppDomainChannel;
						}
					}
				}
				return CrossAppDomainChannel.gAppDomainChannel;
			}
		}

		// Token: 0x060058AC RID: 22700 RVA: 0x001381A4 File Offset: 0x001363A4
		[SecurityCritical]
		internal static void RegisterChannel()
		{
			CrossAppDomainChannel appDomainChannel = CrossAppDomainChannel.AppDomainChannel;
			ChannelServices.RegisterChannelInternal(appDomainChannel, false);
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x060058AD RID: 22701 RVA: 0x001381BE File Offset: 0x001363BE
		public virtual string ChannelName
		{
			[SecurityCritical]
			get
			{
				return "XAPPDMN";
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x060058AE RID: 22702 RVA: 0x001381C5 File Offset: 0x001363C5
		public virtual string ChannelURI
		{
			get
			{
				return "XAPPDMN_URI";
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x060058AF RID: 22703 RVA: 0x001381CC File Offset: 0x001363CC
		public virtual int ChannelPriority
		{
			[SecurityCritical]
			get
			{
				return 100;
			}
		}

		// Token: 0x060058B0 RID: 22704 RVA: 0x001381D0 File Offset: 0x001363D0
		[SecurityCritical]
		public string Parse(string url, out string objectURI)
		{
			objectURI = url;
			return null;
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x060058B1 RID: 22705 RVA: 0x001381D6 File Offset: 0x001363D6
		public virtual object ChannelData
		{
			[SecurityCritical]
			get
			{
				return new CrossAppDomainData(Context.DefaultContext.InternalContextID, Thread.GetDomain().GetId(), Identity.ProcessGuid);
			}
		}

		// Token: 0x060058B2 RID: 22706 RVA: 0x001381F8 File Offset: 0x001363F8
		[SecurityCritical]
		public virtual IMessageSink CreateMessageSink(string url, object data, out string objectURI)
		{
			objectURI = null;
			IMessageSink result = null;
			if (url != null && data == null)
			{
				if (url.StartsWith("XAPPDMN", StringComparison.Ordinal))
				{
					throw new RemotingException(Environment.GetResourceString("Remoting_AppDomains_NYI"));
				}
			}
			else
			{
				CrossAppDomainData crossAppDomainData = data as CrossAppDomainData;
				if (crossAppDomainData != null && crossAppDomainData.ProcessGuid.Equals(Identity.ProcessGuid))
				{
					result = CrossAppDomainSink.FindOrCreateSink(crossAppDomainData);
				}
			}
			return result;
		}

		// Token: 0x060058B3 RID: 22707 RVA: 0x00138252 File Offset: 0x00136452
		[SecurityCritical]
		public virtual string[] GetUrlsForUri(string objectURI)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_Method"));
		}

		// Token: 0x060058B4 RID: 22708 RVA: 0x00138263 File Offset: 0x00136463
		[SecurityCritical]
		public virtual void StartListening(object data)
		{
		}

		// Token: 0x060058B5 RID: 22709 RVA: 0x00138265 File Offset: 0x00136465
		[SecurityCritical]
		public virtual void StopListening(object data)
		{
		}

		// Token: 0x0400282A RID: 10282
		private const string _channelName = "XAPPDMN";

		// Token: 0x0400282B RID: 10283
		private const string _channelURI = "XAPPDMN_URI";

		// Token: 0x0400282C RID: 10284
		private static object staticSyncObject = new object();

		// Token: 0x0400282D RID: 10285
		private static PermissionSet s_fullTrust = new PermissionSet(PermissionState.Unrestricted);
	}
}
