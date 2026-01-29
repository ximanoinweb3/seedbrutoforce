using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.Text
{
	// Token: 0x02000A2E RID: 2606
	[Serializable]
	internal abstract class BaseCodePageEncoding : EncodingNLS, ISerializable
	{
		// Token: 0x06006627 RID: 26151 RVA: 0x0015849D File Offset: 0x0015669D
		[SecurityCritical]
		internal BaseCodePageEncoding(int codepage) : this(codepage, codepage)
		{
		}

		// Token: 0x06006628 RID: 26152 RVA: 0x001584A7 File Offset: 0x001566A7
		[SecurityCritical]
		internal BaseCodePageEncoding(int codepage, int dataCodePage)
		{
			this.bFlagDataTable = true;
			this.pCodePage = null;
			base..ctor((codepage == 0) ? Win32Native.GetACP() : codepage);
			this.dataTableCodePage = dataCodePage;
			this.LoadCodePageTables();
		}

		// Token: 0x06006629 RID: 26153 RVA: 0x001584D6 File Offset: 0x001566D6
		[SecurityCritical]
		internal BaseCodePageEncoding(SerializationInfo info, StreamingContext context)
		{
			this.bFlagDataTable = true;
			this.pCodePage = null;
			base..ctor(0);
			throw new ArgumentNullException("this");
		}

		// Token: 0x0600662A RID: 26154 RVA: 0x001584F8 File Offset: 0x001566F8
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.SerializeEncoding(info, context);
			info.AddValue(this.m_bUseMlangTypeForSerialization ? "m_maxByteSize" : "maxCharSize", this.IsSingleByte ? 1 : 2);
			info.SetType(this.m_bUseMlangTypeForSerialization ? typeof(MLangCodePageEncoding) : typeof(CodePageEncoding));
		}

		// Token: 0x0600662B RID: 26155 RVA: 0x00158558 File Offset: 0x00156758
		[SecurityCritical]
		private unsafe void LoadCodePageTables()
		{
			BaseCodePageEncoding.CodePageHeader* ptr = BaseCodePageEncoding.FindCodePage(this.dataTableCodePage);
			if (ptr == null)
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_NoCodepageData", new object[]
				{
					this.CodePage
				}));
			}
			this.pCodePage = ptr;
			this.LoadManagedCodePage();
		}

		// Token: 0x0600662C RID: 26156 RVA: 0x001585A8 File Offset: 0x001567A8
		[SecurityCritical]
		private unsafe static BaseCodePageEncoding.CodePageHeader* FindCodePage(int codePage)
		{
			for (int i = 0; i < (int)BaseCodePageEncoding.m_pCodePageFileHeader->CodePageCount; i++)
			{
				BaseCodePageEncoding.CodePageIndex* ptr = &BaseCodePageEncoding.m_pCodePageFileHeader->CodePages + i;
				if ((int)ptr->CodePage == codePage)
				{
					return (BaseCodePageEncoding.CodePageHeader*)(BaseCodePageEncoding.m_pCodePageFileHeader + ptr->Offset / sizeof(BaseCodePageEncoding.CodePageDataFileHeader));
				}
			}
			return null;
		}

		// Token: 0x0600662D RID: 26157 RVA: 0x001585FC File Offset: 0x001567FC
		[SecurityCritical]
		internal unsafe static int GetCodePageByteSize(int codePage)
		{
			BaseCodePageEncoding.CodePageHeader* ptr = BaseCodePageEncoding.FindCodePage(codePage);
			if (ptr == null)
			{
				return 0;
			}
			return (int)ptr->ByteCount;
		}

		// Token: 0x0600662E RID: 26158
		[SecurityCritical]
		protected abstract void LoadManagedCodePage();

		// Token: 0x0600662F RID: 26159 RVA: 0x00158620 File Offset: 0x00156820
		[SecurityCritical]
		protected unsafe byte* GetSharedMemory(int iSize)
		{
			string memorySectionName = this.GetMemorySectionName();
			IntPtr intPtr;
			byte* ptr = EncodingTable.nativeCreateOpenFileMapping(memorySectionName, iSize, out intPtr);
			if (ptr == null)
			{
				throw new OutOfMemoryException(Environment.GetResourceString("Arg_OutOfMemoryException"));
			}
			if (intPtr != IntPtr.Zero)
			{
				this.safeMemorySectionHandle = new SafeViewOfFileHandle((IntPtr)((void*)ptr), true);
				this.safeFileMappingHandle = new SafeFileMappingHandle(intPtr, true);
			}
			return ptr;
		}

		// Token: 0x06006630 RID: 26160 RVA: 0x00158680 File Offset: 0x00156880
		[SecurityCritical]
		protected unsafe virtual string GetMemorySectionName()
		{
			int num = this.bFlagDataTable ? this.dataTableCodePage : this.CodePage;
			return string.Format(CultureInfo.InvariantCulture, "NLS_CodePage_{0}_{1}_{2}_{3}_{4}", new object[]
			{
				num,
				this.pCodePage->VersionMajor,
				this.pCodePage->VersionMinor,
				this.pCodePage->VersionRevision,
				this.pCodePage->VersionBuild
			});
		}

		// Token: 0x06006631 RID: 26161
		[SecurityCritical]
		protected abstract void ReadBestFitTable();

		// Token: 0x06006632 RID: 26162 RVA: 0x00158710 File Offset: 0x00156910
		[SecuritySafeCritical]
		internal override char[] GetBestFitUnicodeToBytesData()
		{
			if (this.arrayUnicodeBestFit == null)
			{
				this.ReadBestFitTable();
			}
			return this.arrayUnicodeBestFit;
		}

		// Token: 0x06006633 RID: 26163 RVA: 0x00158726 File Offset: 0x00156926
		[SecuritySafeCritical]
		internal override char[] GetBestFitBytesToUnicodeData()
		{
			if (this.arrayBytesBestFit == null)
			{
				this.ReadBestFitTable();
			}
			return this.arrayBytesBestFit;
		}

		// Token: 0x06006634 RID: 26164 RVA: 0x0015873C File Offset: 0x0015693C
		[SecurityCritical]
		internal void CheckMemorySection()
		{
			if (this.safeMemorySectionHandle != null && this.safeMemorySectionHandle.DangerousGetHandle() == IntPtr.Zero)
			{
				this.LoadManagedCodePage();
			}
		}

		// Token: 0x04002D6E RID: 11630
		internal const string CODE_PAGE_DATA_FILE_NAME = "codepages.nlp";

		// Token: 0x04002D6F RID: 11631
		[NonSerialized]
		protected int dataTableCodePage;

		// Token: 0x04002D70 RID: 11632
		[NonSerialized]
		protected bool bFlagDataTable;

		// Token: 0x04002D71 RID: 11633
		[NonSerialized]
		protected int iExtraBytes;

		// Token: 0x04002D72 RID: 11634
		[NonSerialized]
		protected char[] arrayUnicodeBestFit;

		// Token: 0x04002D73 RID: 11635
		[NonSerialized]
		protected char[] arrayBytesBestFit;

		// Token: 0x04002D74 RID: 11636
		[NonSerialized]
		protected bool m_bUseMlangTypeForSerialization;

		// Token: 0x04002D75 RID: 11637
		[SecurityCritical]
		private unsafe static BaseCodePageEncoding.CodePageDataFileHeader* m_pCodePageFileHeader = (BaseCodePageEncoding.CodePageDataFileHeader*)GlobalizationAssembly.GetGlobalizationResourceBytePtr(typeof(CharUnicodeInfo).Assembly, "codepages.nlp");

		// Token: 0x04002D76 RID: 11638
		[SecurityCritical]
		[NonSerialized]
		protected unsafe BaseCodePageEncoding.CodePageHeader* pCodePage;

		// Token: 0x04002D77 RID: 11639
		[SecurityCritical]
		[NonSerialized]
		protected SafeViewOfFileHandle safeMemorySectionHandle;

		// Token: 0x04002D78 RID: 11640
		[SecurityCritical]
		[NonSerialized]
		protected SafeFileMappingHandle safeFileMappingHandle;

		// Token: 0x02000C74 RID: 3188
		[StructLayout(LayoutKind.Explicit)]
		internal struct CodePageDataFileHeader
		{
			// Token: 0x0400379A RID: 14234
			[FieldOffset(0)]
			internal char TableName;

			// Token: 0x0400379B RID: 14235
			[FieldOffset(32)]
			internal ushort Version;

			// Token: 0x0400379C RID: 14236
			[FieldOffset(40)]
			internal short CodePageCount;

			// Token: 0x0400379D RID: 14237
			[FieldOffset(42)]
			internal short unused1;

			// Token: 0x0400379E RID: 14238
			[FieldOffset(44)]
			internal BaseCodePageEncoding.CodePageIndex CodePages;
		}

		// Token: 0x02000C75 RID: 3189
		[StructLayout(LayoutKind.Explicit, Pack = 2)]
		internal struct CodePageIndex
		{
			// Token: 0x0400379F RID: 14239
			[FieldOffset(0)]
			internal char CodePageName;

			// Token: 0x040037A0 RID: 14240
			[FieldOffset(32)]
			internal short CodePage;

			// Token: 0x040037A1 RID: 14241
			[FieldOffset(34)]
			internal short ByteCount;

			// Token: 0x040037A2 RID: 14242
			[FieldOffset(36)]
			internal int Offset;
		}

		// Token: 0x02000C76 RID: 3190
		[StructLayout(LayoutKind.Explicit)]
		internal struct CodePageHeader
		{
			// Token: 0x040037A3 RID: 14243
			[FieldOffset(0)]
			internal char CodePageName;

			// Token: 0x040037A4 RID: 14244
			[FieldOffset(32)]
			internal ushort VersionMajor;

			// Token: 0x040037A5 RID: 14245
			[FieldOffset(34)]
			internal ushort VersionMinor;

			// Token: 0x040037A6 RID: 14246
			[FieldOffset(36)]
			internal ushort VersionRevision;

			// Token: 0x040037A7 RID: 14247
			[FieldOffset(38)]
			internal ushort VersionBuild;

			// Token: 0x040037A8 RID: 14248
			[FieldOffset(40)]
			internal short CodePage;

			// Token: 0x040037A9 RID: 14249
			[FieldOffset(42)]
			internal short ByteCount;

			// Token: 0x040037AA RID: 14250
			[FieldOffset(44)]
			internal char UnicodeReplace;

			// Token: 0x040037AB RID: 14251
			[FieldOffset(46)]
			internal ushort ByteReplace;

			// Token: 0x040037AC RID: 14252
			[FieldOffset(48)]
			internal short FirstDataWord;
		}
	}
}
