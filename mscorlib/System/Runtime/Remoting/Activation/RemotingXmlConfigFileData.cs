using System;
using System.Collections;
using System.Reflection;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x02000870 RID: 2160
	internal class RemotingXmlConfigFileData
	{
		// Token: 0x06005C0A RID: 23562 RVA: 0x0014207C File Offset: 0x0014027C
		internal void AddInteropXmlElementEntry(string xmlElementName, string xmlElementNamespace, string urtTypeName, string urtAssemblyName)
		{
			this.TryToLoadTypeIfApplicable(urtTypeName, urtAssemblyName);
			RemotingXmlConfigFileData.InteropXmlElementEntry value = new RemotingXmlConfigFileData.InteropXmlElementEntry(xmlElementName, xmlElementNamespace, urtTypeName, urtAssemblyName);
			this.InteropXmlElementEntries.Add(value);
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x001420AC File Offset: 0x001402AC
		internal void AddInteropXmlTypeEntry(string xmlTypeName, string xmlTypeNamespace, string urtTypeName, string urtAssemblyName)
		{
			this.TryToLoadTypeIfApplicable(urtTypeName, urtAssemblyName);
			RemotingXmlConfigFileData.InteropXmlTypeEntry value = new RemotingXmlConfigFileData.InteropXmlTypeEntry(xmlTypeName, xmlTypeNamespace, urtTypeName, urtAssemblyName);
			this.InteropXmlTypeEntries.Add(value);
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x001420DC File Offset: 0x001402DC
		internal void AddPreLoadEntry(string typeName, string assemblyName)
		{
			this.TryToLoadTypeIfApplicable(typeName, assemblyName);
			RemotingXmlConfigFileData.PreLoadEntry value = new RemotingXmlConfigFileData.PreLoadEntry(typeName, assemblyName);
			this.PreLoadEntries.Add(value);
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x00142108 File Offset: 0x00140308
		internal RemotingXmlConfigFileData.RemoteAppEntry AddRemoteAppEntry(string appUri)
		{
			RemotingXmlConfigFileData.RemoteAppEntry remoteAppEntry = new RemotingXmlConfigFileData.RemoteAppEntry(appUri);
			this.RemoteAppEntries.Add(remoteAppEntry);
			return remoteAppEntry;
		}

		// Token: 0x06005C0E RID: 23566 RVA: 0x0014212C File Offset: 0x0014032C
		internal void AddServerActivatedEntry(string typeName, string assemName, ArrayList contextAttributes)
		{
			this.TryToLoadTypeIfApplicable(typeName, assemName);
			RemotingXmlConfigFileData.TypeEntry value = new RemotingXmlConfigFileData.TypeEntry(typeName, assemName, contextAttributes);
			this.ServerActivatedEntries.Add(value);
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x00142158 File Offset: 0x00140358
		internal RemotingXmlConfigFileData.ServerWellKnownEntry AddServerWellKnownEntry(string typeName, string assemName, ArrayList contextAttributes, string objURI, WellKnownObjectMode objMode)
		{
			this.TryToLoadTypeIfApplicable(typeName, assemName);
			RemotingXmlConfigFileData.ServerWellKnownEntry serverWellKnownEntry = new RemotingXmlConfigFileData.ServerWellKnownEntry(typeName, assemName, contextAttributes, objURI, objMode);
			this.ServerWellKnownEntries.Add(serverWellKnownEntry);
			return serverWellKnownEntry;
		}

		// Token: 0x06005C10 RID: 23568 RVA: 0x00142188 File Offset: 0x00140388
		private void TryToLoadTypeIfApplicable(string typeName, string assemblyName)
		{
			if (!RemotingXmlConfigFileData.LoadTypes)
			{
				return;
			}
			Assembly assembly = Assembly.Load(assemblyName);
			if (assembly == null)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_AssemblyLoadFailed", new object[]
				{
					assemblyName
				}));
			}
			Type type = assembly.GetType(typeName, false, false);
			if (type == null)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_BadType", new object[]
				{
					typeName
				}));
			}
		}

		// Token: 0x04002940 RID: 10560
		internal static volatile bool LoadTypes;

		// Token: 0x04002941 RID: 10561
		internal string ApplicationName;

		// Token: 0x04002942 RID: 10562
		internal RemotingXmlConfigFileData.LifetimeEntry Lifetime;

		// Token: 0x04002943 RID: 10563
		internal bool UrlObjRefMode = RemotingConfigHandler.UrlObjRefMode;

		// Token: 0x04002944 RID: 10564
		internal RemotingXmlConfigFileData.CustomErrorsEntry CustomErrors;

		// Token: 0x04002945 RID: 10565
		internal ArrayList ChannelEntries = new ArrayList();

		// Token: 0x04002946 RID: 10566
		internal ArrayList InteropXmlElementEntries = new ArrayList();

		// Token: 0x04002947 RID: 10567
		internal ArrayList InteropXmlTypeEntries = new ArrayList();

		// Token: 0x04002948 RID: 10568
		internal ArrayList PreLoadEntries = new ArrayList();

		// Token: 0x04002949 RID: 10569
		internal ArrayList RemoteAppEntries = new ArrayList();

		// Token: 0x0400294A RID: 10570
		internal ArrayList ServerActivatedEntries = new ArrayList();

		// Token: 0x0400294B RID: 10571
		internal ArrayList ServerWellKnownEntries = new ArrayList();

		// Token: 0x02000C46 RID: 3142
		internal class ChannelEntry
		{
			// Token: 0x06006F91 RID: 28561 RVA: 0x0018005E File Offset: 0x0017E25E
			internal ChannelEntry(string typeName, string assemblyName, Hashtable properties)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemblyName;
				this.Properties = properties;
			}

			// Token: 0x04003719 RID: 14105
			internal string TypeName;

			// Token: 0x0400371A RID: 14106
			internal string AssemblyName;

			// Token: 0x0400371B RID: 14107
			internal Hashtable Properties;

			// Token: 0x0400371C RID: 14108
			internal bool DelayLoad;

			// Token: 0x0400371D RID: 14109
			internal ArrayList ClientSinkProviders = new ArrayList();

			// Token: 0x0400371E RID: 14110
			internal ArrayList ServerSinkProviders = new ArrayList();
		}

		// Token: 0x02000C47 RID: 3143
		internal class ClientWellKnownEntry
		{
			// Token: 0x06006F92 RID: 28562 RVA: 0x00180091 File Offset: 0x0017E291
			internal ClientWellKnownEntry(string typeName, string assemName, string url)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemName;
				this.Url = url;
			}

			// Token: 0x0400371F RID: 14111
			internal string TypeName;

			// Token: 0x04003720 RID: 14112
			internal string AssemblyName;

			// Token: 0x04003721 RID: 14113
			internal string Url;
		}

		// Token: 0x02000C48 RID: 3144
		internal class ContextAttributeEntry
		{
			// Token: 0x06006F93 RID: 28563 RVA: 0x001800AE File Offset: 0x0017E2AE
			internal ContextAttributeEntry(string typeName, string assemName, Hashtable properties)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemName;
				this.Properties = properties;
			}

			// Token: 0x04003722 RID: 14114
			internal string TypeName;

			// Token: 0x04003723 RID: 14115
			internal string AssemblyName;

			// Token: 0x04003724 RID: 14116
			internal Hashtable Properties;
		}

		// Token: 0x02000C49 RID: 3145
		internal class InteropXmlElementEntry
		{
			// Token: 0x06006F94 RID: 28564 RVA: 0x001800CB File Offset: 0x0017E2CB
			internal InteropXmlElementEntry(string xmlElementName, string xmlElementNamespace, string urtTypeName, string urtAssemblyName)
			{
				this.XmlElementName = xmlElementName;
				this.XmlElementNamespace = xmlElementNamespace;
				this.UrtTypeName = urtTypeName;
				this.UrtAssemblyName = urtAssemblyName;
			}

			// Token: 0x04003725 RID: 14117
			internal string XmlElementName;

			// Token: 0x04003726 RID: 14118
			internal string XmlElementNamespace;

			// Token: 0x04003727 RID: 14119
			internal string UrtTypeName;

			// Token: 0x04003728 RID: 14120
			internal string UrtAssemblyName;
		}

		// Token: 0x02000C4A RID: 3146
		internal class CustomErrorsEntry
		{
			// Token: 0x06006F95 RID: 28565 RVA: 0x001800F0 File Offset: 0x0017E2F0
			internal CustomErrorsEntry(CustomErrorsModes mode)
			{
				this.Mode = mode;
			}

			// Token: 0x04003729 RID: 14121
			internal CustomErrorsModes Mode;
		}

		// Token: 0x02000C4B RID: 3147
		internal class InteropXmlTypeEntry
		{
			// Token: 0x06006F96 RID: 28566 RVA: 0x001800FF File Offset: 0x0017E2FF
			internal InteropXmlTypeEntry(string xmlTypeName, string xmlTypeNamespace, string urtTypeName, string urtAssemblyName)
			{
				this.XmlTypeName = xmlTypeName;
				this.XmlTypeNamespace = xmlTypeNamespace;
				this.UrtTypeName = urtTypeName;
				this.UrtAssemblyName = urtAssemblyName;
			}

			// Token: 0x0400372A RID: 14122
			internal string XmlTypeName;

			// Token: 0x0400372B RID: 14123
			internal string XmlTypeNamespace;

			// Token: 0x0400372C RID: 14124
			internal string UrtTypeName;

			// Token: 0x0400372D RID: 14125
			internal string UrtAssemblyName;
		}

		// Token: 0x02000C4C RID: 3148
		internal class LifetimeEntry
		{
			// Token: 0x17001341 RID: 4929
			// (get) Token: 0x06006F97 RID: 28567 RVA: 0x00180124 File Offset: 0x0017E324
			// (set) Token: 0x06006F98 RID: 28568 RVA: 0x0018012C File Offset: 0x0017E32C
			internal TimeSpan LeaseTime
			{
				get
				{
					return this._leaseTime;
				}
				set
				{
					this._leaseTime = value;
					this.IsLeaseTimeSet = true;
				}
			}

			// Token: 0x17001342 RID: 4930
			// (get) Token: 0x06006F99 RID: 28569 RVA: 0x0018013C File Offset: 0x0017E33C
			// (set) Token: 0x06006F9A RID: 28570 RVA: 0x00180144 File Offset: 0x0017E344
			internal TimeSpan RenewOnCallTime
			{
				get
				{
					return this._renewOnCallTime;
				}
				set
				{
					this._renewOnCallTime = value;
					this.IsRenewOnCallTimeSet = true;
				}
			}

			// Token: 0x17001343 RID: 4931
			// (get) Token: 0x06006F9B RID: 28571 RVA: 0x00180154 File Offset: 0x0017E354
			// (set) Token: 0x06006F9C RID: 28572 RVA: 0x0018015C File Offset: 0x0017E35C
			internal TimeSpan SponsorshipTimeout
			{
				get
				{
					return this._sponsorshipTimeout;
				}
				set
				{
					this._sponsorshipTimeout = value;
					this.IsSponsorshipTimeoutSet = true;
				}
			}

			// Token: 0x17001344 RID: 4932
			// (get) Token: 0x06006F9D RID: 28573 RVA: 0x0018016C File Offset: 0x0017E36C
			// (set) Token: 0x06006F9E RID: 28574 RVA: 0x00180174 File Offset: 0x0017E374
			internal TimeSpan LeaseManagerPollTime
			{
				get
				{
					return this._leaseManagerPollTime;
				}
				set
				{
					this._leaseManagerPollTime = value;
					this.IsLeaseManagerPollTimeSet = true;
				}
			}

			// Token: 0x0400372E RID: 14126
			internal bool IsLeaseTimeSet;

			// Token: 0x0400372F RID: 14127
			internal bool IsRenewOnCallTimeSet;

			// Token: 0x04003730 RID: 14128
			internal bool IsSponsorshipTimeoutSet;

			// Token: 0x04003731 RID: 14129
			internal bool IsLeaseManagerPollTimeSet;

			// Token: 0x04003732 RID: 14130
			private TimeSpan _leaseTime;

			// Token: 0x04003733 RID: 14131
			private TimeSpan _renewOnCallTime;

			// Token: 0x04003734 RID: 14132
			private TimeSpan _sponsorshipTimeout;

			// Token: 0x04003735 RID: 14133
			private TimeSpan _leaseManagerPollTime;
		}

		// Token: 0x02000C4D RID: 3149
		internal class PreLoadEntry
		{
			// Token: 0x06006FA0 RID: 28576 RVA: 0x0018018C File Offset: 0x0017E38C
			public PreLoadEntry(string typeName, string assemblyName)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemblyName;
			}

			// Token: 0x04003736 RID: 14134
			internal string TypeName;

			// Token: 0x04003737 RID: 14135
			internal string AssemblyName;
		}

		// Token: 0x02000C4E RID: 3150
		internal class RemoteAppEntry
		{
			// Token: 0x06006FA1 RID: 28577 RVA: 0x001801A2 File Offset: 0x0017E3A2
			internal RemoteAppEntry(string appUri)
			{
				this.AppUri = appUri;
			}

			// Token: 0x06006FA2 RID: 28578 RVA: 0x001801C8 File Offset: 0x0017E3C8
			internal void AddWellKnownEntry(string typeName, string assemName, string url)
			{
				RemotingXmlConfigFileData.ClientWellKnownEntry value = new RemotingXmlConfigFileData.ClientWellKnownEntry(typeName, assemName, url);
				this.WellKnownObjects.Add(value);
			}

			// Token: 0x06006FA3 RID: 28579 RVA: 0x001801EC File Offset: 0x0017E3EC
			internal void AddActivatedEntry(string typeName, string assemName, ArrayList contextAttributes)
			{
				RemotingXmlConfigFileData.TypeEntry value = new RemotingXmlConfigFileData.TypeEntry(typeName, assemName, contextAttributes);
				this.ActivatedObjects.Add(value);
			}

			// Token: 0x04003738 RID: 14136
			internal string AppUri;

			// Token: 0x04003739 RID: 14137
			internal ArrayList WellKnownObjects = new ArrayList();

			// Token: 0x0400373A RID: 14138
			internal ArrayList ActivatedObjects = new ArrayList();
		}

		// Token: 0x02000C4F RID: 3151
		internal class ServerWellKnownEntry : RemotingXmlConfigFileData.TypeEntry
		{
			// Token: 0x06006FA4 RID: 28580 RVA: 0x0018020F File Offset: 0x0017E40F
			internal ServerWellKnownEntry(string typeName, string assemName, ArrayList contextAttributes, string objURI, WellKnownObjectMode objMode) : base(typeName, assemName, contextAttributes)
			{
				this.ObjectURI = objURI;
				this.ObjectMode = objMode;
			}

			// Token: 0x0400373B RID: 14139
			internal string ObjectURI;

			// Token: 0x0400373C RID: 14140
			internal WellKnownObjectMode ObjectMode;
		}

		// Token: 0x02000C50 RID: 3152
		internal class SinkProviderEntry
		{
			// Token: 0x06006FA5 RID: 28581 RVA: 0x0018022A File Offset: 0x0017E42A
			internal SinkProviderEntry(string typeName, string assemName, Hashtable properties, bool isFormatter)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemName;
				this.Properties = properties;
				this.IsFormatter = isFormatter;
			}

			// Token: 0x0400373D RID: 14141
			internal string TypeName;

			// Token: 0x0400373E RID: 14142
			internal string AssemblyName;

			// Token: 0x0400373F RID: 14143
			internal Hashtable Properties;

			// Token: 0x04003740 RID: 14144
			internal ArrayList ProviderData = new ArrayList();

			// Token: 0x04003741 RID: 14145
			internal bool IsFormatter;
		}

		// Token: 0x02000C51 RID: 3153
		internal class TypeEntry
		{
			// Token: 0x06006FA6 RID: 28582 RVA: 0x0018025A File Offset: 0x0017E45A
			internal TypeEntry(string typeName, string assemName, ArrayList contextAttributes)
			{
				this.TypeName = typeName;
				this.AssemblyName = assemName;
				this.ContextAttributes = contextAttributes;
			}

			// Token: 0x04003742 RID: 14146
			internal string TypeName;

			// Token: 0x04003743 RID: 14147
			internal string AssemblyName;

			// Token: 0x04003744 RID: 14148
			internal ArrayList ContextAttributes;
		}
	}
}
