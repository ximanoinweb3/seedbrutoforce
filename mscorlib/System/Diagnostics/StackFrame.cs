using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace System.Diagnostics
{
	// Token: 0x020003CC RID: 972
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, UnmanagedCode = true)]
	[Serializable]
	public class StackFrame
	{
		// Token: 0x06003256 RID: 12886 RVA: 0x000C15AB File Offset: 0x000BF7AB
		internal void InitMembers()
		{
			this.method = null;
			this.offset = -1;
			this.ILOffset = -1;
			this.strFileName = null;
			this.iLineNumber = 0;
			this.iColumnNumber = 0;
			this.fIsLastFrameFromForeignExceptionStackTrace = false;
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000C15DE File Offset: 0x000BF7DE
		public StackFrame()
		{
			this.InitMembers();
			this.BuildStackFrame(0, false);
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000C15F4 File Offset: 0x000BF7F4
		public StackFrame(bool fNeedFileInfo)
		{
			this.InitMembers();
			this.BuildStackFrame(0, fNeedFileInfo);
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000C160A File Offset: 0x000BF80A
		public StackFrame(int skipFrames)
		{
			this.InitMembers();
			this.BuildStackFrame(skipFrames, false);
		}

		// Token: 0x0600325A RID: 12890 RVA: 0x000C1620 File Offset: 0x000BF820
		public StackFrame(int skipFrames, bool fNeedFileInfo)
		{
			this.InitMembers();
			this.BuildStackFrame(skipFrames, fNeedFileInfo);
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x000C1636 File Offset: 0x000BF836
		internal StackFrame(bool DummyFlag1, bool DummyFlag2)
		{
			this.InitMembers();
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000C1644 File Offset: 0x000BF844
		public StackFrame(string fileName, int lineNumber)
		{
			this.InitMembers();
			this.BuildStackFrame(0, false);
			this.strFileName = fileName;
			this.iLineNumber = lineNumber;
			this.iColumnNumber = 0;
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x000C166F File Offset: 0x000BF86F
		public StackFrame(string fileName, int lineNumber, int colNumber)
		{
			this.InitMembers();
			this.BuildStackFrame(0, false);
			this.strFileName = fileName;
			this.iLineNumber = lineNumber;
			this.iColumnNumber = colNumber;
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x000C169A File Offset: 0x000BF89A
		internal virtual void SetMethodBase(MethodBase mb)
		{
			this.method = mb;
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x000C16A3 File Offset: 0x000BF8A3
		internal virtual void SetOffset(int iOffset)
		{
			this.offset = iOffset;
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x000C16AC File Offset: 0x000BF8AC
		internal virtual void SetILOffset(int iOffset)
		{
			this.ILOffset = iOffset;
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x000C16B5 File Offset: 0x000BF8B5
		internal virtual void SetFileName(string strFName)
		{
			this.strFileName = strFName;
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x000C16BE File Offset: 0x000BF8BE
		internal virtual void SetLineNumber(int iLine)
		{
			this.iLineNumber = iLine;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x000C16C7 File Offset: 0x000BF8C7
		internal virtual void SetColumnNumber(int iCol)
		{
			this.iColumnNumber = iCol;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x000C16D0 File Offset: 0x000BF8D0
		internal virtual void SetIsLastFrameFromForeignExceptionStackTrace(bool fIsLastFrame)
		{
			this.fIsLastFrameFromForeignExceptionStackTrace = fIsLastFrame;
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000C16D9 File Offset: 0x000BF8D9
		internal virtual bool GetIsLastFrameFromForeignExceptionStackTrace()
		{
			return this.fIsLastFrameFromForeignExceptionStackTrace;
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x000C16E1 File Offset: 0x000BF8E1
		public virtual MethodBase GetMethod()
		{
			return this.method;
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x000C16E9 File Offset: 0x000BF8E9
		public virtual int GetNativeOffset()
		{
			return this.offset;
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x000C16F1 File Offset: 0x000BF8F1
		public virtual int GetILOffset()
		{
			return this.ILOffset;
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x000C16FC File Offset: 0x000BF8FC
		[SecuritySafeCritical]
		public virtual string GetFileName()
		{
			if (this.strFileName != null)
			{
				new FileIOPermission(PermissionState.None)
				{
					AllFiles = FileIOPermissionAccess.PathDiscovery
				}.Demand();
			}
			return this.strFileName;
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x000C172B File Offset: 0x000BF92B
		public virtual int GetFileLineNumber()
		{
			return this.iLineNumber;
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x000C1733 File Offset: 0x000BF933
		public virtual int GetFileColumnNumber()
		{
			return this.iColumnNumber;
		}

		// Token: 0x0600326C RID: 12908 RVA: 0x000C173C File Offset: 0x000BF93C
		[SecuritySafeCritical]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			if (this.method != null)
			{
				stringBuilder.Append(this.method.Name);
				if (this.method is MethodInfo && ((MethodInfo)this.method).IsGenericMethod)
				{
					Type[] genericArguments = ((MethodInfo)this.method).GetGenericArguments();
					stringBuilder.Append("<");
					int i = 0;
					bool flag = true;
					while (i < genericArguments.Length)
					{
						if (!flag)
						{
							stringBuilder.Append(",");
						}
						else
						{
							flag = false;
						}
						stringBuilder.Append(genericArguments[i].Name);
						i++;
					}
					stringBuilder.Append(">");
				}
				stringBuilder.Append(" at offset ");
				if (this.offset == -1)
				{
					stringBuilder.Append("<offset unknown>");
				}
				else
				{
					stringBuilder.Append(this.offset);
				}
				stringBuilder.Append(" in file:line:column ");
				bool flag2 = this.strFileName != null;
				if (flag2)
				{
					try
					{
						new FileIOPermission(PermissionState.None)
						{
							AllFiles = FileIOPermissionAccess.PathDiscovery
						}.Demand();
					}
					catch (SecurityException)
					{
						flag2 = false;
					}
				}
				if (!flag2)
				{
					stringBuilder.Append("<filename unknown>");
				}
				else
				{
					stringBuilder.Append(this.strFileName);
				}
				stringBuilder.Append(":");
				stringBuilder.Append(this.iLineNumber);
				stringBuilder.Append(":");
				stringBuilder.Append(this.iColumnNumber);
			}
			else
			{
				stringBuilder.Append("<null>");
			}
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0600326D RID: 12909 RVA: 0x000C18DC File Offset: 0x000BFADC
		private void BuildStackFrame(int skipFrames, bool fNeedFileInfo)
		{
			using (StackFrameHelper stackFrameHelper = new StackFrameHelper(null))
			{
				stackFrameHelper.InitializeSourceInfo(0, fNeedFileInfo, null);
				int numberOfFrames = stackFrameHelper.GetNumberOfFrames();
				skipFrames += StackTrace.CalculateFramesToSkip(stackFrameHelper, numberOfFrames);
				if (numberOfFrames - skipFrames > 0)
				{
					this.method = stackFrameHelper.GetMethodBase(skipFrames);
					this.offset = stackFrameHelper.GetOffset(skipFrames);
					this.ILOffset = stackFrameHelper.GetILOffset(skipFrames);
					if (fNeedFileInfo)
					{
						this.strFileName = stackFrameHelper.GetFilename(skipFrames);
						this.iLineNumber = stackFrameHelper.GetLineNumber(skipFrames);
						this.iColumnNumber = stackFrameHelper.GetColumnNumber(skipFrames);
					}
				}
			}
		}

		// Token: 0x0400162A RID: 5674
		private MethodBase method;

		// Token: 0x0400162B RID: 5675
		private int offset;

		// Token: 0x0400162C RID: 5676
		private int ILOffset;

		// Token: 0x0400162D RID: 5677
		private string strFileName;

		// Token: 0x0400162E RID: 5678
		private int iLineNumber;

		// Token: 0x0400162F RID: 5679
		private int iColumnNumber;

		// Token: 0x04001630 RID: 5680
		[OptionalField]
		private bool fIsLastFrameFromForeignExceptionStackTrace;

		// Token: 0x04001631 RID: 5681
		public const int OFFSET_UNKNOWN = -1;
	}
}
