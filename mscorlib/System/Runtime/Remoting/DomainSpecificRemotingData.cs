using System;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting
{
	// Token: 0x02000781 RID: 1921
	internal class DomainSpecificRemotingData
	{
		// Token: 0x060053E6 RID: 21478 RVA: 0x00129868 File Offset: 0x00127A68
		internal DomainSpecificRemotingData()
		{
			this._flags = 0;
			this._ConfigLock = new object();
			this._ChannelServicesData = new ChannelServicesData();
			this._IDTableLock = new ReaderWriterLock();
			this._appDomainProperties = new IContextProperty[1];
			this._appDomainProperties[0] = new LeaseLifeTimeServiceProperty();
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060053E7 RID: 21479 RVA: 0x001298BC File Offset: 0x00127ABC
		// (set) Token: 0x060053E8 RID: 21480 RVA: 0x001298C4 File Offset: 0x00127AC4
		internal LeaseManager LeaseManager
		{
			get
			{
				return this._LeaseManager;
			}
			set
			{
				this._LeaseManager = value;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060053E9 RID: 21481 RVA: 0x001298CD File Offset: 0x00127ACD
		internal object ConfigLock
		{
			get
			{
				return this._ConfigLock;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060053EA RID: 21482 RVA: 0x001298D5 File Offset: 0x00127AD5
		internal ReaderWriterLock IDTableLock
		{
			get
			{
				return this._IDTableLock;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060053EB RID: 21483 RVA: 0x001298DD File Offset: 0x00127ADD
		// (set) Token: 0x060053EC RID: 21484 RVA: 0x001298E5 File Offset: 0x00127AE5
		internal LocalActivator LocalActivator
		{
			[SecurityCritical]
			get
			{
				return this._LocalActivator;
			}
			[SecurityCritical]
			set
			{
				this._LocalActivator = value;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060053ED RID: 21485 RVA: 0x001298EE File Offset: 0x00127AEE
		// (set) Token: 0x060053EE RID: 21486 RVA: 0x001298F6 File Offset: 0x00127AF6
		internal ActivationListener ActivationListener
		{
			get
			{
				return this._ActivationListener;
			}
			set
			{
				this._ActivationListener = value;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060053EF RID: 21487 RVA: 0x001298FF File Offset: 0x00127AFF
		// (set) Token: 0x060053F0 RID: 21488 RVA: 0x0012990C File Offset: 0x00127B0C
		internal bool InitializingActivation
		{
			get
			{
				return (this._flags & 1) == 1;
			}
			set
			{
				if (value)
				{
					this._flags |= 1;
					return;
				}
				this._flags &= -2;
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060053F1 RID: 21489 RVA: 0x0012992F File Offset: 0x00127B2F
		// (set) Token: 0x060053F2 RID: 21490 RVA: 0x0012993C File Offset: 0x00127B3C
		internal bool ActivationInitialized
		{
			get
			{
				return (this._flags & 2) == 2;
			}
			set
			{
				if (value)
				{
					this._flags |= 2;
					return;
				}
				this._flags &= -3;
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060053F3 RID: 21491 RVA: 0x0012995F File Offset: 0x00127B5F
		// (set) Token: 0x060053F4 RID: 21492 RVA: 0x0012996C File Offset: 0x00127B6C
		internal bool ActivatorListening
		{
			get
			{
				return (this._flags & 4) == 4;
			}
			set
			{
				if (value)
				{
					this._flags |= 4;
					return;
				}
				this._flags &= -5;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060053F5 RID: 21493 RVA: 0x0012998F File Offset: 0x00127B8F
		internal IContextProperty[] AppDomainContextProperties
		{
			get
			{
				return this._appDomainProperties;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060053F6 RID: 21494 RVA: 0x00129997 File Offset: 0x00127B97
		internal ChannelServicesData ChannelServicesData
		{
			get
			{
				return this._ChannelServicesData;
			}
		}

		// Token: 0x04002670 RID: 9840
		private const int ACTIVATION_INITIALIZING = 1;

		// Token: 0x04002671 RID: 9841
		private const int ACTIVATION_INITIALIZED = 2;

		// Token: 0x04002672 RID: 9842
		private const int ACTIVATOR_LISTENING = 4;

		// Token: 0x04002673 RID: 9843
		[SecurityCritical]
		private LocalActivator _LocalActivator;

		// Token: 0x04002674 RID: 9844
		private ActivationListener _ActivationListener;

		// Token: 0x04002675 RID: 9845
		private IContextProperty[] _appDomainProperties;

		// Token: 0x04002676 RID: 9846
		private int _flags;

		// Token: 0x04002677 RID: 9847
		private object _ConfigLock;

		// Token: 0x04002678 RID: 9848
		private ChannelServicesData _ChannelServicesData;

		// Token: 0x04002679 RID: 9849
		private LeaseManager _LeaseManager;

		// Token: 0x0400267A RID: 9850
		private ReaderWriterLock _IDTableLock;
	}
}
