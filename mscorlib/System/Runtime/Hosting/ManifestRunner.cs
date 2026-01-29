using System;
using System.Deployment.Internal.Isolation.Manifest;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Runtime.Hosting
{
	// Token: 0x02000A28 RID: 2600
	internal sealed class ManifestRunner
	{
		// Token: 0x06006595 RID: 26005 RVA: 0x00155220 File Offset: 0x00153420
		[SecurityCritical]
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		internal ManifestRunner(AppDomain domain, ActivationContext activationContext)
		{
			this.m_domain = domain;
			string text;
			string text2;
			CmsUtils.GetEntryPoint(activationContext, out text, out text2);
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_NoMain"));
			}
			if (string.IsNullOrEmpty(text2))
			{
				this.m_args = new string[0];
			}
			else
			{
				this.m_args = text2.Split(new char[]
				{
					' '
				});
			}
			this.m_apt = ApartmentState.Unknown;
			string applicationDirectory = activationContext.ApplicationDirectory;
			this.m_path = Path.Combine(applicationDirectory, text);
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06006596 RID: 26006 RVA: 0x001552A4 File Offset: 0x001534A4
		internal RuntimeAssembly EntryAssembly
		{
			[SecurityCritical]
			[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
			[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				if (this.m_assembly == null)
				{
					this.m_assembly = (RuntimeAssembly)Assembly.LoadFrom(this.m_path);
				}
				return this.m_assembly;
			}
		}

		// Token: 0x06006597 RID: 26007 RVA: 0x001552D0 File Offset: 0x001534D0
		[SecurityCritical]
		private void NewThreadRunner()
		{
			this.m_runResult = this.Run(false);
		}

		// Token: 0x06006598 RID: 26008 RVA: 0x001552E0 File Offset: 0x001534E0
		[SecurityCritical]
		private int RunInNewThread()
		{
			Thread thread = new Thread(new ThreadStart(this.NewThreadRunner));
			thread.SetApartmentState(this.m_apt);
			thread.Start();
			thread.Join();
			return this.m_runResult;
		}

		// Token: 0x06006599 RID: 26009 RVA: 0x00155320 File Offset: 0x00153520
		[SecurityCritical]
		private int Run(bool checkAptModel)
		{
			if (checkAptModel && this.m_apt != ApartmentState.Unknown)
			{
				if (Thread.CurrentThread.GetApartmentState() != ApartmentState.Unknown && Thread.CurrentThread.GetApartmentState() != this.m_apt)
				{
					return this.RunInNewThread();
				}
				Thread.CurrentThread.SetApartmentState(this.m_apt);
			}
			return this.m_domain.nExecuteAssembly(this.EntryAssembly, this.m_args);
		}

		// Token: 0x0600659A RID: 26010 RVA: 0x00155388 File Offset: 0x00153588
		[SecurityCritical]
		internal int ExecuteAsAssembly()
		{
			object[] customAttributes = this.EntryAssembly.EntryPoint.GetCustomAttributes(typeof(STAThreadAttribute), false);
			if (customAttributes.Length != 0)
			{
				this.m_apt = ApartmentState.STA;
			}
			customAttributes = this.EntryAssembly.EntryPoint.GetCustomAttributes(typeof(MTAThreadAttribute), false);
			if (customAttributes.Length != 0)
			{
				if (this.m_apt == ApartmentState.Unknown)
				{
					this.m_apt = ApartmentState.MTA;
				}
				else
				{
					this.m_apt = ApartmentState.Unknown;
				}
			}
			return this.Run(true);
		}

		// Token: 0x04002D56 RID: 11606
		private AppDomain m_domain;

		// Token: 0x04002D57 RID: 11607
		private string m_path;

		// Token: 0x04002D58 RID: 11608
		private string[] m_args;

		// Token: 0x04002D59 RID: 11609
		private ApartmentState m_apt;

		// Token: 0x04002D5A RID: 11610
		private RuntimeAssembly m_assembly;

		// Token: 0x04002D5B RID: 11611
		private int m_runResult;
	}
}
