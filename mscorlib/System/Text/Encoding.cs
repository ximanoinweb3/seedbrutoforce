using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace System.Text
{
	// Token: 0x02000A46 RID: 2630
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class Encoding : ICloneable
	{
		// Token: 0x060066F7 RID: 26359 RVA: 0x0015AFFC File Offset: 0x001591FC
		[__DynamicallyInvokable]
		protected Encoding() : this(0)
		{
		}

		// Token: 0x060066F8 RID: 26360 RVA: 0x0015B005 File Offset: 0x00159205
		[__DynamicallyInvokable]
		protected Encoding(int codePage)
		{
			this.m_isReadOnly = true;
			base..ctor();
			if (codePage < 0)
			{
				throw new ArgumentOutOfRangeException("codePage");
			}
			this.m_codePage = codePage;
			this.SetDefaultFallbacks();
		}

		// Token: 0x060066F9 RID: 26361 RVA: 0x0015B030 File Offset: 0x00159230
		[__DynamicallyInvokable]
		protected Encoding(int codePage, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
		{
			this.m_isReadOnly = true;
			base..ctor();
			if (codePage < 0)
			{
				throw new ArgumentOutOfRangeException("codePage");
			}
			this.m_codePage = codePage;
			this.encoderFallback = (encoderFallback ?? new InternalEncoderBestFitFallback(this));
			this.decoderFallback = (decoderFallback ?? new InternalDecoderBestFitFallback(this));
		}

		// Token: 0x060066FA RID: 26362 RVA: 0x0015B082 File Offset: 0x00159282
		internal virtual void SetDefaultFallbacks()
		{
			this.encoderFallback = new InternalEncoderBestFitFallback(this);
			this.decoderFallback = new InternalDecoderBestFitFallback(this);
		}

		// Token: 0x060066FB RID: 26363 RVA: 0x0015B09C File Offset: 0x0015929C
		internal void OnDeserializing()
		{
			this.encoderFallback = null;
			this.decoderFallback = null;
			this.m_isReadOnly = true;
		}

		// Token: 0x060066FC RID: 26364 RVA: 0x0015B0B3 File Offset: 0x001592B3
		internal void OnDeserialized()
		{
			if (this.encoderFallback == null || this.decoderFallback == null)
			{
				this.m_deserializedFromEverett = true;
				this.SetDefaultFallbacks();
			}
			this.dataItem = null;
		}

		// Token: 0x060066FD RID: 26365 RVA: 0x0015B0D9 File Offset: 0x001592D9
		[OnDeserializing]
		private void OnDeserializing(StreamingContext ctx)
		{
			this.OnDeserializing();
		}

		// Token: 0x060066FE RID: 26366 RVA: 0x0015B0E1 File Offset: 0x001592E1
		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
			this.OnDeserialized();
		}

		// Token: 0x060066FF RID: 26367 RVA: 0x0015B0E9 File Offset: 0x001592E9
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
			this.dataItem = null;
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x0015B0F4 File Offset: 0x001592F4
		internal void DeserializeEncoding(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_codePage = (int)info.GetValue("m_codePage", typeof(int));
			this.dataItem = null;
			try
			{
				this.m_isReadOnly = (bool)info.GetValue("m_isReadOnly", typeof(bool));
				this.encoderFallback = (EncoderFallback)info.GetValue("encoderFallback", typeof(EncoderFallback));
				this.decoderFallback = (DecoderFallback)info.GetValue("decoderFallback", typeof(DecoderFallback));
			}
			catch (SerializationException)
			{
				this.m_deserializedFromEverett = true;
				this.m_isReadOnly = true;
				this.SetDefaultFallbacks();
			}
		}

		// Token: 0x06006701 RID: 26369 RVA: 0x0015B1C0 File Offset: 0x001593C0
		internal void SerializeEncoding(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("m_isReadOnly", this.m_isReadOnly);
			info.AddValue("encoderFallback", this.EncoderFallback);
			info.AddValue("decoderFallback", this.DecoderFallback);
			info.AddValue("m_codePage", this.m_codePage);
			info.AddValue("dataItem", null);
			info.AddValue("Encoding+m_codePage", this.m_codePage);
			info.AddValue("Encoding+dataItem", null);
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x0015B248 File Offset: 0x00159448
		[__DynamicallyInvokable]
		public static byte[] Convert(Encoding srcEncoding, Encoding dstEncoding, byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			return Encoding.Convert(srcEncoding, dstEncoding, bytes, 0, bytes.Length);
		}

		// Token: 0x06006703 RID: 26371 RVA: 0x0015B264 File Offset: 0x00159464
		[__DynamicallyInvokable]
		public static byte[] Convert(Encoding srcEncoding, Encoding dstEncoding, byte[] bytes, int index, int count)
		{
			if (srcEncoding == null || dstEncoding == null)
			{
				throw new ArgumentNullException((srcEncoding == null) ? "srcEncoding" : "dstEncoding", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return dstEncoding.GetBytes(srcEncoding.GetChars(bytes, index, count));
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06006704 RID: 26372 RVA: 0x0015B2C0 File Offset: 0x001594C0
		private static object InternalSyncObject
		{
			get
			{
				if (Encoding.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange<object>(ref Encoding.s_InternalSyncObject, value, null);
				}
				return Encoding.s_InternalSyncObject;
			}
		}

		// Token: 0x06006705 RID: 26373 RVA: 0x0015B2EC File Offset: 0x001594EC
		[SecurityCritical]
		[__DynamicallyInvokable]
		public static void RegisterProvider(EncodingProvider provider)
		{
			EncodingProvider.AddProvider(provider);
		}

		// Token: 0x06006706 RID: 26374 RVA: 0x0015B2F4 File Offset: 0x001594F4
		[SecuritySafeCritical]
		[__DynamicallyInvokable]
		public static Encoding GetEncoding(int codepage)
		{
			Encoding encoding = EncodingProvider.GetEncodingFromProvider(codepage);
			if (encoding != null)
			{
				return encoding;
			}
			if (codepage < 0 || codepage > 65535)
			{
				throw new ArgumentOutOfRangeException("codepage", Environment.GetResourceString("ArgumentOutOfRange_Range", new object[]
				{
					0,
					65535
				}));
			}
			if (Encoding.encodings != null)
			{
				encoding = (Encoding)Encoding.encodings[codepage];
			}
			if (encoding == null)
			{
				object internalSyncObject = Encoding.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (Encoding.encodings == null)
					{
						Encoding.encodings = new Hashtable();
					}
					if ((encoding = (Encoding)Encoding.encodings[codepage]) != null)
					{
						return encoding;
					}
					if (codepage <= 1200)
					{
						if (codepage <= 3)
						{
							if (codepage == 0)
							{
								encoding = Encoding.Default;
								goto IL_185;
							}
							if (codepage - 1 > 2)
							{
								goto IL_174;
							}
						}
						else if (codepage != 42)
						{
							if (codepage != 1200)
							{
								goto IL_174;
							}
							encoding = Encoding.Unicode;
							goto IL_185;
						}
						throw new ArgumentException(Environment.GetResourceString("Argument_CodepageNotSupported", new object[]
						{
							codepage
						}), "codepage");
					}
					if (codepage <= 1252)
					{
						if (codepage == 1201)
						{
							encoding = Encoding.BigEndianUnicode;
							goto IL_185;
						}
						if (codepage == 1252)
						{
							encoding = new SBCSCodePageEncoding(codepage);
							goto IL_185;
						}
					}
					else
					{
						if (codepage == 20127)
						{
							encoding = Encoding.ASCII;
							goto IL_185;
						}
						if (codepage == 28591)
						{
							encoding = Encoding.Latin1;
							goto IL_185;
						}
						if (codepage == 65001)
						{
							encoding = Encoding.UTF8;
							goto IL_185;
						}
					}
					IL_174:
					encoding = Encoding.GetEncodingCodePage(codepage);
					if (encoding == null)
					{
						encoding = Encoding.GetEncodingRare(codepage);
					}
					IL_185:
					Encoding.encodings.Add(codepage, encoding);
				}
				return encoding;
			}
			return encoding;
		}

		// Token: 0x06006707 RID: 26375 RVA: 0x0015B4C4 File Offset: 0x001596C4
		[__DynamicallyInvokable]
		public static Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
		{
			Encoding encoding = EncodingProvider.GetEncodingFromProvider(codepage, encoderFallback, decoderFallback);
			if (encoding != null)
			{
				return encoding;
			}
			encoding = Encoding.GetEncoding(codepage);
			Encoding encoding2 = (Encoding)encoding.Clone();
			encoding2.EncoderFallback = encoderFallback;
			encoding2.DecoderFallback = decoderFallback;
			return encoding2;
		}

		// Token: 0x06006708 RID: 26376 RVA: 0x0015B504 File Offset: 0x00159704
		[SecurityCritical]
		private static Encoding GetEncodingRare(int codepage)
		{
			if (codepage <= 50229)
			{
				if (codepage <= 12000)
				{
					if (codepage == 10003)
					{
						return new DBCSCodePageEncoding(10003, 20949);
					}
					if (codepage == 10008)
					{
						return new DBCSCodePageEncoding(10008, 20936);
					}
					if (codepage != 12000)
					{
						goto IL_192;
					}
					return Encoding.UTF32;
				}
				else
				{
					if (codepage == 12001)
					{
						return new UTF32Encoding(true, true);
					}
					if (codepage == 38598)
					{
						return new SBCSCodePageEncoding(codepage, 28598);
					}
					switch (codepage)
					{
					case 50220:
					case 50221:
					case 50222:
					case 50225:
						break;
					case 50223:
					case 50224:
					case 50226:
					case 50228:
						goto IL_192;
					case 50227:
						goto IL_150;
					case 50229:
						throw new NotSupportedException(Environment.GetResourceString("NotSupported_CodePage50229"));
					default:
						goto IL_192;
					}
				}
			}
			else if (codepage <= 51949)
			{
				if (codepage == 51932)
				{
					return new EUCJPEncoding();
				}
				if (codepage == 51936)
				{
					goto IL_150;
				}
				if (codepage != 51949)
				{
					goto IL_192;
				}
				return new DBCSCodePageEncoding(codepage, 20949);
			}
			else if (codepage <= 54936)
			{
				if (codepage != 52936)
				{
					if (codepage != 54936)
					{
						goto IL_192;
					}
					return new GB18030Encoding();
				}
			}
			else
			{
				if (codepage - 57002 <= 9)
				{
					return new ISCIIEncoding(codepage);
				}
				if (codepage == 65000)
				{
					return Encoding.UTF7;
				}
				goto IL_192;
			}
			return new ISO2022Encoding(codepage);
			IL_150:
			return new DBCSCodePageEncoding(codepage, 936);
			IL_192:
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_NoCodepageData", new object[]
			{
				codepage
			}));
		}

		// Token: 0x06006709 RID: 26377 RVA: 0x0015B6C4 File Offset: 0x001598C4
		[SecurityCritical]
		private static Encoding GetEncodingCodePage(int CodePage)
		{
			int codePageByteSize = BaseCodePageEncoding.GetCodePageByteSize(CodePage);
			if (codePageByteSize == 1)
			{
				return new SBCSCodePageEncoding(CodePage);
			}
			if (codePageByteSize == 2)
			{
				return new DBCSCodePageEncoding(CodePage);
			}
			return null;
		}

		// Token: 0x0600670A RID: 26378 RVA: 0x0015B6F0 File Offset: 0x001598F0
		[__DynamicallyInvokable]
		public static Encoding GetEncoding(string name)
		{
			Encoding encodingFromProvider = EncodingProvider.GetEncodingFromProvider(name);
			if (encodingFromProvider != null)
			{
				return encodingFromProvider;
			}
			return Encoding.GetEncoding(EncodingTable.GetCodePageFromName(name));
		}

		// Token: 0x0600670B RID: 26379 RVA: 0x0015B714 File Offset: 0x00159914
		[__DynamicallyInvokable]
		public static Encoding GetEncoding(string name, EncoderFallback encoderFallback, DecoderFallback decoderFallback)
		{
			Encoding encodingFromProvider = EncodingProvider.GetEncodingFromProvider(name, encoderFallback, decoderFallback);
			if (encodingFromProvider != null)
			{
				return encodingFromProvider;
			}
			return Encoding.GetEncoding(EncodingTable.GetCodePageFromName(name), encoderFallback, decoderFallback);
		}

		// Token: 0x0600670C RID: 26380 RVA: 0x0015B73C File Offset: 0x0015993C
		public static EncodingInfo[] GetEncodings()
		{
			return EncodingTable.GetEncodings();
		}

		// Token: 0x0600670D RID: 26381 RVA: 0x0015B743 File Offset: 0x00159943
		[__DynamicallyInvokable]
		public virtual byte[] GetPreamble()
		{
			return EmptyArray<byte>.Value;
		}

		// Token: 0x0600670E RID: 26382 RVA: 0x0015B74C File Offset: 0x0015994C
		private void GetDataItem()
		{
			if (this.dataItem == null)
			{
				this.dataItem = EncodingTable.GetCodePageDataItem(this.m_codePage);
				if (this.dataItem == null)
				{
					throw new NotSupportedException(Environment.GetResourceString("NotSupported_NoCodepageData", new object[]
					{
						this.m_codePage
					}));
				}
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x0600670F RID: 26383 RVA: 0x0015B79E File Offset: 0x0015999E
		public virtual string BodyName
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return this.dataItem.BodyName;
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06006710 RID: 26384 RVA: 0x0015B7B9 File Offset: 0x001599B9
		[__DynamicallyInvokable]
		public virtual string EncodingName
		{
			[__DynamicallyInvokable]
			get
			{
				return Environment.GetResourceString("Globalization.cp_" + this.m_codePage.ToString());
			}
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06006711 RID: 26385 RVA: 0x0015B7D5 File Offset: 0x001599D5
		public virtual string HeaderName
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return this.dataItem.HeaderName;
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06006712 RID: 26386 RVA: 0x0015B7F0 File Offset: 0x001599F0
		[__DynamicallyInvokable]
		public virtual string WebName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return this.dataItem.WebName;
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06006713 RID: 26387 RVA: 0x0015B80B File Offset: 0x00159A0B
		public virtual int WindowsCodePage
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return this.dataItem.UIFamilyCodePage;
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06006714 RID: 26388 RVA: 0x0015B826 File Offset: 0x00159A26
		public virtual bool IsBrowserDisplay
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return (this.dataItem.Flags & 2U) > 0U;
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06006715 RID: 26389 RVA: 0x0015B846 File Offset: 0x00159A46
		public virtual bool IsBrowserSave
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return (this.dataItem.Flags & 512U) > 0U;
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06006716 RID: 26390 RVA: 0x0015B86A File Offset: 0x00159A6A
		public virtual bool IsMailNewsDisplay
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return (this.dataItem.Flags & 1U) > 0U;
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06006717 RID: 26391 RVA: 0x0015B88A File Offset: 0x00159A8A
		public virtual bool IsMailNewsSave
		{
			get
			{
				if (this.dataItem == null)
				{
					this.GetDataItem();
				}
				return (this.dataItem.Flags & 256U) > 0U;
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06006718 RID: 26392 RVA: 0x0015B8AE File Offset: 0x00159AAE
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public virtual bool IsSingleByte
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06006719 RID: 26393 RVA: 0x0015B8B1 File Offset: 0x00159AB1
		// (set) Token: 0x0600671A RID: 26394 RVA: 0x0015B8B9 File Offset: 0x00159AB9
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public EncoderFallback EncoderFallback
		{
			[__DynamicallyInvokable]
			get
			{
				return this.encoderFallback;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ReadOnly"));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.encoderFallback = value;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x0600671B RID: 26395 RVA: 0x0015B8E8 File Offset: 0x00159AE8
		// (set) Token: 0x0600671C RID: 26396 RVA: 0x0015B8F0 File Offset: 0x00159AF0
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public DecoderFallback DecoderFallback
		{
			[__DynamicallyInvokable]
			get
			{
				return this.decoderFallback;
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_ReadOnly"));
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.decoderFallback = value;
			}
		}

		// Token: 0x0600671D RID: 26397 RVA: 0x0015B920 File Offset: 0x00159B20
		[ComVisible(false)]
		[__DynamicallyInvokable]
		public virtual object Clone()
		{
			Encoding encoding = (Encoding)base.MemberwiseClone();
			encoding.m_isReadOnly = false;
			return encoding;
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x0600671E RID: 26398 RVA: 0x0015B941 File Offset: 0x00159B41
		[ComVisible(false)]
		public bool IsReadOnly
		{
			get
			{
				return this.m_isReadOnly;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x0600671F RID: 26399 RVA: 0x0015B949 File Offset: 0x00159B49
		[__DynamicallyInvokable]
		public static Encoding ASCII
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.asciiEncoding == null)
				{
					Encoding.asciiEncoding = new ASCIIEncoding();
				}
				return Encoding.asciiEncoding;
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06006720 RID: 26400 RVA: 0x0015B967 File Offset: 0x00159B67
		private static Encoding Latin1
		{
			get
			{
				if (Encoding.latin1Encoding == null)
				{
					Encoding.latin1Encoding = new Latin1Encoding();
				}
				return Encoding.latin1Encoding;
			}
		}

		// Token: 0x06006721 RID: 26401 RVA: 0x0015B985 File Offset: 0x00159B85
		[__DynamicallyInvokable]
		public virtual int GetByteCount(char[] chars)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return this.GetByteCount(chars, 0, chars.Length);
		}

		// Token: 0x06006722 RID: 26402 RVA: 0x0015B9AC File Offset: 0x00159BAC
		[__DynamicallyInvokable]
		public virtual int GetByteCount(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			char[] array = s.ToCharArray();
			return this.GetByteCount(array, 0, array.Length);
		}

		// Token: 0x06006723 RID: 26403
		[__DynamicallyInvokable]
		public abstract int GetByteCount(char[] chars, int index, int count);

		// Token: 0x06006724 RID: 26404 RVA: 0x0015B9DC File Offset: 0x00159BDC
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe virtual int GetByteCount(char* chars, int count)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			char[] array = new char[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = chars[i];
			}
			return this.GetByteCount(array, 0, count);
		}

		// Token: 0x06006725 RID: 26405 RVA: 0x0015BA42 File Offset: 0x00159C42
		[SecurityCritical]
		internal unsafe virtual int GetByteCount(char* chars, int count, EncoderNLS encoder)
		{
			return this.GetByteCount(chars, count);
		}

		// Token: 0x06006726 RID: 26406 RVA: 0x0015BA4C File Offset: 0x00159C4C
		[__DynamicallyInvokable]
		public virtual byte[] GetBytes(char[] chars)
		{
			if (chars == null)
			{
				throw new ArgumentNullException("chars", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return this.GetBytes(chars, 0, chars.Length);
		}

		// Token: 0x06006727 RID: 26407 RVA: 0x0015BA74 File Offset: 0x00159C74
		[__DynamicallyInvokable]
		public virtual byte[] GetBytes(char[] chars, int index, int count)
		{
			byte[] array = new byte[this.GetByteCount(chars, index, count)];
			this.GetBytes(chars, index, count, array, 0);
			return array;
		}

		// Token: 0x06006728 RID: 26408
		[__DynamicallyInvokable]
		public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex);

		// Token: 0x06006729 RID: 26409 RVA: 0x0015BAA0 File Offset: 0x00159CA0
		[__DynamicallyInvokable]
		public virtual byte[] GetBytes(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s", Environment.GetResourceString("ArgumentNull_String"));
			}
			int byteCount = this.GetByteCount(s);
			byte[] array = new byte[byteCount];
			int bytes = this.GetBytes(s, 0, s.Length, array, 0);
			return array;
		}

		// Token: 0x0600672A RID: 26410 RVA: 0x0015BAE6 File Offset: 0x00159CE6
		[__DynamicallyInvokable]
		public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return this.GetBytes(s.ToCharArray(), charIndex, charCount, bytes, byteIndex);
		}

		// Token: 0x0600672B RID: 26411 RVA: 0x0015BB08 File Offset: 0x00159D08
		[SecurityCritical]
		internal unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder)
		{
			return this.GetBytes(chars, charCount, bytes, byteCount);
		}

		// Token: 0x0600672C RID: 26412 RVA: 0x0015BB18 File Offset: 0x00159D18
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
		{
			if (bytes == null || chars == null)
			{
				throw new ArgumentNullException((bytes == null) ? "bytes" : "chars", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (charCount < 0 || byteCount < 0)
			{
				throw new ArgumentOutOfRangeException((charCount < 0) ? "charCount" : "byteCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			char[] array = new char[charCount];
			for (int i = 0; i < charCount; i++)
			{
				array[i] = chars[i];
			}
			byte[] array2 = new byte[byteCount];
			int bytes2 = this.GetBytes(array, 0, charCount, array2, 0);
			if (bytes2 < byteCount)
			{
				byteCount = bytes2;
			}
			for (int i = 0; i < byteCount; i++)
			{
				bytes[i] = array2[i];
			}
			return byteCount;
		}

		// Token: 0x0600672D RID: 26413 RVA: 0x0015BBC8 File Offset: 0x00159DC8
		[__DynamicallyInvokable]
		public virtual int GetCharCount(byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return this.GetCharCount(bytes, 0, bytes.Length);
		}

		// Token: 0x0600672E RID: 26414
		[__DynamicallyInvokable]
		public abstract int GetCharCount(byte[] bytes, int index, int count);

		// Token: 0x0600672F RID: 26415 RVA: 0x0015BBF0 File Offset: 0x00159DF0
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe virtual int GetCharCount(byte* bytes, int count)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = bytes[i];
			}
			return this.GetCharCount(array, 0, count);
		}

		// Token: 0x06006730 RID: 26416 RVA: 0x0015BC53 File Offset: 0x00159E53
		[SecurityCritical]
		internal unsafe virtual int GetCharCount(byte* bytes, int count, DecoderNLS decoder)
		{
			return this.GetCharCount(bytes, count);
		}

		// Token: 0x06006731 RID: 26417 RVA: 0x0015BC5D File Offset: 0x00159E5D
		[__DynamicallyInvokable]
		public virtual char[] GetChars(byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return this.GetChars(bytes, 0, bytes.Length);
		}

		// Token: 0x06006732 RID: 26418 RVA: 0x0015BC84 File Offset: 0x00159E84
		[__DynamicallyInvokable]
		public virtual char[] GetChars(byte[] bytes, int index, int count)
		{
			char[] array = new char[this.GetCharCount(bytes, index, count)];
			this.GetChars(bytes, index, count, array, 0);
			return array;
		}

		// Token: 0x06006733 RID: 26419
		[__DynamicallyInvokable]
		public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

		// Token: 0x06006734 RID: 26420 RVA: 0x0015BCB0 File Offset: 0x00159EB0
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount)
		{
			if (chars == null || bytes == null)
			{
				throw new ArgumentNullException((chars == null) ? "chars" : "bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (byteCount < 0 || charCount < 0)
			{
				throw new ArgumentOutOfRangeException((byteCount < 0) ? "byteCount" : "charCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			byte[] array = new byte[byteCount];
			for (int i = 0; i < byteCount; i++)
			{
				array[i] = bytes[i];
			}
			char[] array2 = new char[charCount];
			int chars2 = this.GetChars(array, 0, byteCount, array2, 0);
			if (chars2 < charCount)
			{
				charCount = chars2;
			}
			for (int i = 0; i < charCount; i++)
			{
				chars[i] = array2[i];
			}
			return charCount;
		}

		// Token: 0x06006735 RID: 26421 RVA: 0x0015BD60 File Offset: 0x00159F60
		[SecurityCritical]
		internal unsafe virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder)
		{
			return this.GetChars(bytes, byteCount, chars, charCount);
		}

		// Token: 0x06006736 RID: 26422 RVA: 0x0015BD6D File Offset: 0x00159F6D
		[SecurityCritical]
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe string GetString(byte* bytes, int byteCount)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			if (byteCount < 0)
			{
				throw new ArgumentOutOfRangeException("byteCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			return string.CreateStringFromEncoding(bytes, byteCount, this);
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06006737 RID: 26423 RVA: 0x0015BDAA File Offset: 0x00159FAA
		[__DynamicallyInvokable]
		public virtual int CodePage
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_codePage;
			}
		}

		// Token: 0x06006738 RID: 26424 RVA: 0x0015BDB2 File Offset: 0x00159FB2
		[ComVisible(false)]
		public bool IsAlwaysNormalized()
		{
			return this.IsAlwaysNormalized(NormalizationForm.FormC);
		}

		// Token: 0x06006739 RID: 26425 RVA: 0x0015BDBB File Offset: 0x00159FBB
		[ComVisible(false)]
		public virtual bool IsAlwaysNormalized(NormalizationForm form)
		{
			return false;
		}

		// Token: 0x0600673A RID: 26426 RVA: 0x0015BDBE File Offset: 0x00159FBE
		[__DynamicallyInvokable]
		public virtual Decoder GetDecoder()
		{
			return new Encoding.DefaultDecoder(this);
		}

		// Token: 0x0600673B RID: 26427 RVA: 0x0015BDC8 File Offset: 0x00159FC8
		[SecurityCritical]
		private static Encoding CreateDefaultEncoding()
		{
			int acp = Win32Native.GetACP();
			Encoding result;
			if (acp == 1252)
			{
				result = new SBCSCodePageEncoding(acp);
			}
			else if (acp == 65001)
			{
				result = Encoding.s_defaultUtf8EncodingNoBom;
			}
			else
			{
				result = Encoding.GetEncoding(acp);
			}
			return result;
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x0600673C RID: 26428 RVA: 0x0015BE04 File Offset: 0x0015A004
		public static Encoding Default
		{
			[SecuritySafeCritical]
			get
			{
				if (Encoding.defaultEncoding == null)
				{
					Encoding.defaultEncoding = Encoding.CreateDefaultEncoding();
				}
				return Encoding.defaultEncoding;
			}
		}

		// Token: 0x0600673D RID: 26429 RVA: 0x0015BE22 File Offset: 0x0015A022
		[__DynamicallyInvokable]
		public virtual Encoder GetEncoder()
		{
			return new Encoding.DefaultEncoder(this);
		}

		// Token: 0x0600673E RID: 26430
		[__DynamicallyInvokable]
		public abstract int GetMaxByteCount(int charCount);

		// Token: 0x0600673F RID: 26431
		[__DynamicallyInvokable]
		public abstract int GetMaxCharCount(int byteCount);

		// Token: 0x06006740 RID: 26432 RVA: 0x0015BE2A File Offset: 0x0015A02A
		[__DynamicallyInvokable]
		public virtual string GetString(byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes", Environment.GetResourceString("ArgumentNull_Array"));
			}
			return this.GetString(bytes, 0, bytes.Length);
		}

		// Token: 0x06006741 RID: 26433 RVA: 0x0015BE4F File Offset: 0x0015A04F
		[__DynamicallyInvokable]
		public virtual string GetString(byte[] bytes, int index, int count)
		{
			return new string(this.GetChars(bytes, index, count));
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06006742 RID: 26434 RVA: 0x0015BE5F File Offset: 0x0015A05F
		[__DynamicallyInvokable]
		public static Encoding Unicode
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.unicodeEncoding == null)
				{
					Encoding.unicodeEncoding = new UnicodeEncoding(false, true);
				}
				return Encoding.unicodeEncoding;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x06006743 RID: 26435 RVA: 0x0015BE7F File Offset: 0x0015A07F
		[__DynamicallyInvokable]
		public static Encoding BigEndianUnicode
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.bigEndianUnicode == null)
				{
					Encoding.bigEndianUnicode = new UnicodeEncoding(true, true);
				}
				return Encoding.bigEndianUnicode;
			}
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06006744 RID: 26436 RVA: 0x0015BE9F File Offset: 0x0015A09F
		[__DynamicallyInvokable]
		public static Encoding UTF7
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.utf7Encoding == null)
				{
					Encoding.utf7Encoding = new UTF7Encoding();
				}
				return Encoding.utf7Encoding;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06006745 RID: 26437 RVA: 0x0015BEBD File Offset: 0x0015A0BD
		[__DynamicallyInvokable]
		public static Encoding UTF8
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.utf8Encoding == null)
				{
					Encoding.utf8Encoding = new UTF8Encoding(true);
				}
				return Encoding.utf8Encoding;
			}
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06006746 RID: 26438 RVA: 0x0015BEDC File Offset: 0x0015A0DC
		[__DynamicallyInvokable]
		public static Encoding UTF32
		{
			[__DynamicallyInvokable]
			get
			{
				if (Encoding.utf32Encoding == null)
				{
					Encoding.utf32Encoding = new UTF32Encoding(false, true);
				}
				return Encoding.utf32Encoding;
			}
		}

		// Token: 0x06006747 RID: 26439 RVA: 0x0015BEFC File Offset: 0x0015A0FC
		[__DynamicallyInvokable]
		public override bool Equals(object value)
		{
			Encoding encoding = value as Encoding;
			return encoding != null && (this.m_codePage == encoding.m_codePage && this.EncoderFallback.Equals(encoding.EncoderFallback)) && this.DecoderFallback.Equals(encoding.DecoderFallback);
		}

		// Token: 0x06006748 RID: 26440 RVA: 0x0015BF49 File Offset: 0x0015A149
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.m_codePage + this.EncoderFallback.GetHashCode() + this.DecoderFallback.GetHashCode();
		}

		// Token: 0x06006749 RID: 26441 RVA: 0x0015BF69 File Offset: 0x0015A169
		internal virtual char[] GetBestFitUnicodeToBytesData()
		{
			return EmptyArray<char>.Value;
		}

		// Token: 0x0600674A RID: 26442 RVA: 0x0015BF70 File Offset: 0x0015A170
		internal virtual char[] GetBestFitBytesToUnicodeData()
		{
			return EmptyArray<char>.Value;
		}

		// Token: 0x0600674B RID: 26443 RVA: 0x0015BF77 File Offset: 0x0015A177
		internal void ThrowBytesOverflow()
		{
			throw new ArgumentException(Environment.GetResourceString("Argument_EncodingConversionOverflowBytes", new object[]
			{
				this.EncodingName,
				this.EncoderFallback.GetType()
			}), "bytes");
		}

		// Token: 0x0600674C RID: 26444 RVA: 0x0015BFAA File Offset: 0x0015A1AA
		[SecurityCritical]
		internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded)
		{
			if (encoder == null || encoder.m_throwOnOverflow || nothingEncoded)
			{
				if (encoder != null && encoder.InternalHasFallbackBuffer)
				{
					encoder.FallbackBuffer.InternalReset();
				}
				this.ThrowBytesOverflow();
			}
			encoder.ClearMustFlush();
		}

		// Token: 0x0600674D RID: 26445 RVA: 0x0015BFDE File Offset: 0x0015A1DE
		internal void ThrowCharsOverflow()
		{
			throw new ArgumentException(Environment.GetResourceString("Argument_EncodingConversionOverflowChars", new object[]
			{
				this.EncodingName,
				this.DecoderFallback.GetType()
			}), "chars");
		}

		// Token: 0x0600674E RID: 26446 RVA: 0x0015C011 File Offset: 0x0015A211
		[SecurityCritical]
		internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded)
		{
			if (decoder == null || decoder.m_throwOnOverflow || nothingDecoded)
			{
				if (decoder != null && decoder.InternalHasFallbackBuffer)
				{
					decoder.FallbackBuffer.InternalReset();
				}
				this.ThrowCharsOverflow();
			}
			decoder.ClearMustFlush();
		}

		// Token: 0x04002DBB RID: 11707
		private static readonly UTF8Encoding.UTF8EncodingSealed s_defaultUtf8EncodingNoBom = new UTF8Encoding.UTF8EncodingSealed(false);

		// Token: 0x04002DBC RID: 11708
		private static volatile Encoding defaultEncoding;

		// Token: 0x04002DBD RID: 11709
		private static volatile Encoding unicodeEncoding;

		// Token: 0x04002DBE RID: 11710
		private static volatile Encoding bigEndianUnicode;

		// Token: 0x04002DBF RID: 11711
		private static volatile Encoding utf7Encoding;

		// Token: 0x04002DC0 RID: 11712
		private static volatile Encoding utf8Encoding;

		// Token: 0x04002DC1 RID: 11713
		private static volatile Encoding utf32Encoding;

		// Token: 0x04002DC2 RID: 11714
		private static volatile Encoding asciiEncoding;

		// Token: 0x04002DC3 RID: 11715
		private static volatile Encoding latin1Encoding;

		// Token: 0x04002DC4 RID: 11716
		private static volatile Hashtable encodings;

		// Token: 0x04002DC5 RID: 11717
		private const int MIMECONTF_MAILNEWS = 1;

		// Token: 0x04002DC6 RID: 11718
		private const int MIMECONTF_BROWSER = 2;

		// Token: 0x04002DC7 RID: 11719
		private const int MIMECONTF_SAVABLE_MAILNEWS = 256;

		// Token: 0x04002DC8 RID: 11720
		private const int MIMECONTF_SAVABLE_BROWSER = 512;

		// Token: 0x04002DC9 RID: 11721
		private const int CodePageDefault = 0;

		// Token: 0x04002DCA RID: 11722
		private const int CodePageNoOEM = 1;

		// Token: 0x04002DCB RID: 11723
		private const int CodePageNoMac = 2;

		// Token: 0x04002DCC RID: 11724
		private const int CodePageNoThread = 3;

		// Token: 0x04002DCD RID: 11725
		private const int CodePageNoSymbol = 42;

		// Token: 0x04002DCE RID: 11726
		private const int CodePageUnicode = 1200;

		// Token: 0x04002DCF RID: 11727
		private const int CodePageBigEndian = 1201;

		// Token: 0x04002DD0 RID: 11728
		private const int CodePageWindows1252 = 1252;

		// Token: 0x04002DD1 RID: 11729
		private const int CodePageMacGB2312 = 10008;

		// Token: 0x04002DD2 RID: 11730
		private const int CodePageGB2312 = 20936;

		// Token: 0x04002DD3 RID: 11731
		private const int CodePageMacKorean = 10003;

		// Token: 0x04002DD4 RID: 11732
		private const int CodePageDLLKorean = 20949;

		// Token: 0x04002DD5 RID: 11733
		private const int ISO2022JP = 50220;

		// Token: 0x04002DD6 RID: 11734
		private const int ISO2022JPESC = 50221;

		// Token: 0x04002DD7 RID: 11735
		private const int ISO2022JPSISO = 50222;

		// Token: 0x04002DD8 RID: 11736
		private const int ISOKorean = 50225;

		// Token: 0x04002DD9 RID: 11737
		private const int ISOSimplifiedCN = 50227;

		// Token: 0x04002DDA RID: 11738
		private const int EUCJP = 51932;

		// Token: 0x04002DDB RID: 11739
		private const int ChineseHZ = 52936;

		// Token: 0x04002DDC RID: 11740
		private const int DuplicateEUCCN = 51936;

		// Token: 0x04002DDD RID: 11741
		private const int EUCCN = 936;

		// Token: 0x04002DDE RID: 11742
		private const int EUCKR = 51949;

		// Token: 0x04002DDF RID: 11743
		internal const int CodePageASCII = 20127;

		// Token: 0x04002DE0 RID: 11744
		internal const int ISO_8859_1 = 28591;

		// Token: 0x04002DE1 RID: 11745
		private const int ISCIIAssemese = 57006;

		// Token: 0x04002DE2 RID: 11746
		private const int ISCIIBengali = 57003;

		// Token: 0x04002DE3 RID: 11747
		private const int ISCIIDevanagari = 57002;

		// Token: 0x04002DE4 RID: 11748
		private const int ISCIIGujarathi = 57010;

		// Token: 0x04002DE5 RID: 11749
		private const int ISCIIKannada = 57008;

		// Token: 0x04002DE6 RID: 11750
		private const int ISCIIMalayalam = 57009;

		// Token: 0x04002DE7 RID: 11751
		private const int ISCIIOriya = 57007;

		// Token: 0x04002DE8 RID: 11752
		private const int ISCIIPanjabi = 57011;

		// Token: 0x04002DE9 RID: 11753
		private const int ISCIITamil = 57004;

		// Token: 0x04002DEA RID: 11754
		private const int ISCIITelugu = 57005;

		// Token: 0x04002DEB RID: 11755
		private const int GB18030 = 54936;

		// Token: 0x04002DEC RID: 11756
		private const int ISO_8859_8I = 38598;

		// Token: 0x04002DED RID: 11757
		private const int ISO_8859_8_Visual = 28598;

		// Token: 0x04002DEE RID: 11758
		private const int ENC50229 = 50229;

		// Token: 0x04002DEF RID: 11759
		private const int CodePageUTF7 = 65000;

		// Token: 0x04002DF0 RID: 11760
		private const int CodePageUTF8 = 65001;

		// Token: 0x04002DF1 RID: 11761
		private const int CodePageUTF32 = 12000;

		// Token: 0x04002DF2 RID: 11762
		private const int CodePageUTF32BE = 12001;

		// Token: 0x04002DF3 RID: 11763
		internal int m_codePage;

		// Token: 0x04002DF4 RID: 11764
		internal CodePageDataItem dataItem;

		// Token: 0x04002DF5 RID: 11765
		[NonSerialized]
		internal bool m_deserializedFromEverett;

		// Token: 0x04002DF6 RID: 11766
		[OptionalField(VersionAdded = 2)]
		private bool m_isReadOnly;

		// Token: 0x04002DF7 RID: 11767
		[OptionalField(VersionAdded = 2)]
		internal EncoderFallback encoderFallback;

		// Token: 0x04002DF8 RID: 11768
		[OptionalField(VersionAdded = 2)]
		internal DecoderFallback decoderFallback;

		// Token: 0x04002DF9 RID: 11769
		private static object s_InternalSyncObject;

		// Token: 0x02000C78 RID: 3192
		[Serializable]
		internal class DefaultEncoder : Encoder, ISerializable, IObjectReference
		{
			// Token: 0x0600701E RID: 28702 RVA: 0x00181387 File Offset: 0x0017F587
			public DefaultEncoder(Encoding encoding)
			{
				this.m_encoding = encoding;
				this.m_hasInitializedEncoding = true;
			}

			// Token: 0x0600701F RID: 28703 RVA: 0x001813A0 File Offset: 0x0017F5A0
			internal DefaultEncoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.m_encoding = (Encoding)info.GetValue("encoding", typeof(Encoding));
				try
				{
					this.m_fallback = (EncoderFallback)info.GetValue("m_fallback", typeof(EncoderFallback));
					this.charLeftOver = (char)info.GetValue("charLeftOver", typeof(char));
				}
				catch (SerializationException)
				{
				}
			}

			// Token: 0x06007020 RID: 28704 RVA: 0x00181438 File Offset: 0x0017F638
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				if (this.m_hasInitializedEncoding)
				{
					return this;
				}
				Encoder encoder = this.m_encoding.GetEncoder();
				if (this.m_fallback != null)
				{
					encoder.m_fallback = this.m_fallback;
				}
				if (this.charLeftOver != '\0')
				{
					EncoderNLS encoderNLS = encoder as EncoderNLS;
					if (encoderNLS != null)
					{
						encoderNLS.charLeftOver = this.charLeftOver;
					}
				}
				return encoder;
			}

			// Token: 0x06007021 RID: 28705 RVA: 0x0018148E File Offset: 0x0017F68E
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				info.AddValue("encoding", this.m_encoding);
			}

			// Token: 0x06007022 RID: 28706 RVA: 0x001814AF File Offset: 0x0017F6AF
			public override int GetByteCount(char[] chars, int index, int count, bool flush)
			{
				return this.m_encoding.GetByteCount(chars, index, count);
			}

			// Token: 0x06007023 RID: 28707 RVA: 0x001814BF File Offset: 0x0017F6BF
			[SecurityCritical]
			public unsafe override int GetByteCount(char* chars, int count, bool flush)
			{
				return this.m_encoding.GetByteCount(chars, count);
			}

			// Token: 0x06007024 RID: 28708 RVA: 0x001814CE File Offset: 0x0017F6CE
			public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
			{
				return this.m_encoding.GetBytes(chars, charIndex, charCount, bytes, byteIndex);
			}

			// Token: 0x06007025 RID: 28709 RVA: 0x001814E2 File Offset: 0x0017F6E2
			[SecurityCritical]
			public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush)
			{
				return this.m_encoding.GetBytes(chars, charCount, bytes, byteCount);
			}

			// Token: 0x040037AE RID: 14254
			private Encoding m_encoding;

			// Token: 0x040037AF RID: 14255
			[NonSerialized]
			private bool m_hasInitializedEncoding;

			// Token: 0x040037B0 RID: 14256
			[NonSerialized]
			internal char charLeftOver;
		}

		// Token: 0x02000C79 RID: 3193
		[Serializable]
		internal class DefaultDecoder : Decoder, ISerializable, IObjectReference
		{
			// Token: 0x06007026 RID: 28710 RVA: 0x001814F4 File Offset: 0x0017F6F4
			public DefaultDecoder(Encoding encoding)
			{
				this.m_encoding = encoding;
				this.m_hasInitializedEncoding = true;
			}

			// Token: 0x06007027 RID: 28711 RVA: 0x0018150C File Offset: 0x0017F70C
			internal DefaultDecoder(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				this.m_encoding = (Encoding)info.GetValue("encoding", typeof(Encoding));
				try
				{
					this.m_fallback = (DecoderFallback)info.GetValue("m_fallback", typeof(DecoderFallback));
				}
				catch (SerializationException)
				{
					this.m_fallback = null;
				}
			}

			// Token: 0x06007028 RID: 28712 RVA: 0x0018158C File Offset: 0x0017F78C
			[SecurityCritical]
			public object GetRealObject(StreamingContext context)
			{
				if (this.m_hasInitializedEncoding)
				{
					return this;
				}
				Decoder decoder = this.m_encoding.GetDecoder();
				if (this.m_fallback != null)
				{
					decoder.m_fallback = this.m_fallback;
				}
				return decoder;
			}

			// Token: 0x06007029 RID: 28713 RVA: 0x001815C4 File Offset: 0x0017F7C4
			[SecurityCritical]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
				if (info == null)
				{
					throw new ArgumentNullException("info");
				}
				info.AddValue("encoding", this.m_encoding);
			}

			// Token: 0x0600702A RID: 28714 RVA: 0x001815E5 File Offset: 0x0017F7E5
			public override int GetCharCount(byte[] bytes, int index, int count)
			{
				return this.GetCharCount(bytes, index, count, false);
			}

			// Token: 0x0600702B RID: 28715 RVA: 0x001815F1 File Offset: 0x0017F7F1
			public override int GetCharCount(byte[] bytes, int index, int count, bool flush)
			{
				return this.m_encoding.GetCharCount(bytes, index, count);
			}

			// Token: 0x0600702C RID: 28716 RVA: 0x00181601 File Offset: 0x0017F801
			[SecurityCritical]
			public unsafe override int GetCharCount(byte* bytes, int count, bool flush)
			{
				return this.m_encoding.GetCharCount(bytes, count);
			}

			// Token: 0x0600702D RID: 28717 RVA: 0x00181610 File Offset: 0x0017F810
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
			{
				return this.GetChars(bytes, byteIndex, byteCount, chars, charIndex, false);
			}

			// Token: 0x0600702E RID: 28718 RVA: 0x00181620 File Offset: 0x0017F820
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush)
			{
				return this.m_encoding.GetChars(bytes, byteIndex, byteCount, chars, charIndex);
			}

			// Token: 0x0600702F RID: 28719 RVA: 0x00181634 File Offset: 0x0017F834
			[SecurityCritical]
			public unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush)
			{
				return this.m_encoding.GetChars(bytes, byteCount, chars, charCount);
			}

			// Token: 0x040037B1 RID: 14257
			private Encoding m_encoding;

			// Token: 0x040037B2 RID: 14258
			[NonSerialized]
			private bool m_hasInitializedEncoding;
		}

		// Token: 0x02000C7A RID: 3194
		internal class EncodingCharBuffer
		{
			// Token: 0x06007030 RID: 28720 RVA: 0x00181648 File Offset: 0x0017F848
			[SecurityCritical]
			internal unsafe EncodingCharBuffer(Encoding enc, DecoderNLS decoder, char* charStart, int charCount, byte* byteStart, int byteCount)
			{
				this.enc = enc;
				this.decoder = decoder;
				this.chars = charStart;
				this.charStart = charStart;
				this.charEnd = charStart + charCount;
				this.byteStart = byteStart;
				this.bytes = byteStart;
				this.byteEnd = byteStart + byteCount;
				if (this.decoder == null)
				{
					this.fallbackBuffer = enc.DecoderFallback.CreateFallbackBuffer();
				}
				else
				{
					this.fallbackBuffer = this.decoder.FallbackBuffer;
				}
				this.fallbackBuffer.InternalInitialize(this.bytes, this.charEnd);
			}

			// Token: 0x06007031 RID: 28721 RVA: 0x001816E4 File Offset: 0x0017F8E4
			[SecurityCritical]
			internal unsafe bool AddChar(char ch, int numBytes)
			{
				if (this.chars != null)
				{
					if (this.chars >= this.charEnd)
					{
						this.bytes -= numBytes;
						this.enc.ThrowCharsOverflow(this.decoder, this.bytes == this.byteStart);
						return false;
					}
					char* ptr = this.chars;
					this.chars = ptr + 1;
					*ptr = ch;
				}
				this.charCountResult++;
				return true;
			}

			// Token: 0x06007032 RID: 28722 RVA: 0x0018175D File Offset: 0x0017F95D
			[SecurityCritical]
			internal bool AddChar(char ch)
			{
				return this.AddChar(ch, 1);
			}

			// Token: 0x06007033 RID: 28723 RVA: 0x00181768 File Offset: 0x0017F968
			[SecurityCritical]
			internal bool AddChar(char ch1, char ch2, int numBytes)
			{
				if (this.chars >= this.charEnd - 1)
				{
					this.bytes -= numBytes;
					this.enc.ThrowCharsOverflow(this.decoder, this.bytes == this.byteStart);
					return false;
				}
				return this.AddChar(ch1, numBytes) && this.AddChar(ch2, numBytes);
			}

			// Token: 0x06007034 RID: 28724 RVA: 0x001817CB File Offset: 0x0017F9CB
			[SecurityCritical]
			internal void AdjustBytes(int count)
			{
				this.bytes += count;
			}

			// Token: 0x17001354 RID: 4948
			// (get) Token: 0x06007035 RID: 28725 RVA: 0x001817DB File Offset: 0x0017F9DB
			internal bool MoreData
			{
				[SecurityCritical]
				get
				{
					return this.bytes < this.byteEnd;
				}
			}

			// Token: 0x06007036 RID: 28726 RVA: 0x001817EB File Offset: 0x0017F9EB
			[SecurityCritical]
			internal bool EvenMoreData(int count)
			{
				return this.bytes == this.byteEnd - count;
			}

			// Token: 0x06007037 RID: 28727 RVA: 0x00181800 File Offset: 0x0017FA00
			[SecurityCritical]
			internal unsafe byte GetNextByte()
			{
				if (this.bytes >= this.byteEnd)
				{
					return 0;
				}
				byte* ptr = this.bytes;
				this.bytes = ptr + 1;
				return *ptr;
			}

			// Token: 0x17001355 RID: 4949
			// (get) Token: 0x06007038 RID: 28728 RVA: 0x0018182F File Offset: 0x0017FA2F
			internal int BytesUsed
			{
				[SecurityCritical]
				get
				{
					return (int)((long)(this.bytes - this.byteStart));
				}
			}

			// Token: 0x06007039 RID: 28729 RVA: 0x00181844 File Offset: 0x0017FA44
			[SecurityCritical]
			internal bool Fallback(byte fallbackByte)
			{
				byte[] byteBuffer = new byte[]
				{
					fallbackByte
				};
				return this.Fallback(byteBuffer);
			}

			// Token: 0x0600703A RID: 28730 RVA: 0x00181864 File Offset: 0x0017FA64
			[SecurityCritical]
			internal bool Fallback(byte byte1, byte byte2)
			{
				byte[] byteBuffer = new byte[]
				{
					byte1,
					byte2
				};
				return this.Fallback(byteBuffer);
			}

			// Token: 0x0600703B RID: 28731 RVA: 0x00181888 File Offset: 0x0017FA88
			[SecurityCritical]
			internal bool Fallback(byte byte1, byte byte2, byte byte3, byte byte4)
			{
				byte[] byteBuffer = new byte[]
				{
					byte1,
					byte2,
					byte3,
					byte4
				};
				return this.Fallback(byteBuffer);
			}

			// Token: 0x0600703C RID: 28732 RVA: 0x001818B4 File Offset: 0x0017FAB4
			[SecurityCritical]
			internal unsafe bool Fallback(byte[] byteBuffer)
			{
				if (this.chars != null)
				{
					char* ptr = this.chars;
					if (!this.fallbackBuffer.InternalFallback(byteBuffer, this.bytes, ref this.chars))
					{
						this.bytes -= byteBuffer.Length;
						this.fallbackBuffer.InternalReset();
						this.enc.ThrowCharsOverflow(this.decoder, this.chars == this.charStart);
						return false;
					}
					this.charCountResult += (int)((long)(this.chars - ptr));
				}
				else
				{
					this.charCountResult += this.fallbackBuffer.InternalFallback(byteBuffer, this.bytes);
				}
				return true;
			}

			// Token: 0x17001356 RID: 4950
			// (get) Token: 0x0600703D RID: 28733 RVA: 0x00181963 File Offset: 0x0017FB63
			internal int Count
			{
				get
				{
					return this.charCountResult;
				}
			}

			// Token: 0x040037B3 RID: 14259
			[SecurityCritical]
			private unsafe char* chars;

			// Token: 0x040037B4 RID: 14260
			[SecurityCritical]
			private unsafe char* charStart;

			// Token: 0x040037B5 RID: 14261
			[SecurityCritical]
			private unsafe char* charEnd;

			// Token: 0x040037B6 RID: 14262
			private int charCountResult;

			// Token: 0x040037B7 RID: 14263
			private Encoding enc;

			// Token: 0x040037B8 RID: 14264
			private DecoderNLS decoder;

			// Token: 0x040037B9 RID: 14265
			[SecurityCritical]
			private unsafe byte* byteStart;

			// Token: 0x040037BA RID: 14266
			[SecurityCritical]
			private unsafe byte* byteEnd;

			// Token: 0x040037BB RID: 14267
			[SecurityCritical]
			private unsafe byte* bytes;

			// Token: 0x040037BC RID: 14268
			private DecoderFallbackBuffer fallbackBuffer;
		}

		// Token: 0x02000C7B RID: 3195
		internal class EncodingByteBuffer
		{
			// Token: 0x0600703E RID: 28734 RVA: 0x0018196C File Offset: 0x0017FB6C
			[SecurityCritical]
			internal unsafe EncodingByteBuffer(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount)
			{
				this.enc = inEncoding;
				this.encoder = inEncoder;
				this.charStart = inCharStart;
				this.chars = inCharStart;
				this.charEnd = inCharStart + inCharCount;
				this.bytes = inByteStart;
				this.byteStart = inByteStart;
				this.byteEnd = inByteStart + inByteCount;
				if (this.encoder == null)
				{
					this.fallbackBuffer = this.enc.EncoderFallback.CreateFallbackBuffer();
				}
				else
				{
					this.fallbackBuffer = this.encoder.FallbackBuffer;
					if (this.encoder.m_throwOnOverflow && this.encoder.InternalHasFallbackBuffer && this.fallbackBuffer.Remaining > 0)
					{
						throw new ArgumentException(Environment.GetResourceString("Argument_EncoderFallbackNotEmpty", new object[]
						{
							this.encoder.Encoding.EncodingName,
							this.encoder.Fallback.GetType()
						}));
					}
				}
				this.fallbackBuffer.InternalInitialize(this.chars, this.charEnd, this.encoder, this.bytes != null);
			}

			// Token: 0x0600703F RID: 28735 RVA: 0x00181A84 File Offset: 0x0017FC84
			[SecurityCritical]
			internal unsafe bool AddByte(byte b, int moreBytesExpected)
			{
				if (this.bytes != null)
				{
					if (this.bytes >= this.byteEnd - moreBytesExpected)
					{
						this.MovePrevious(true);
						return false;
					}
					byte* ptr = this.bytes;
					this.bytes = ptr + 1;
					*ptr = b;
				}
				this.byteCountResult++;
				return true;
			}

			// Token: 0x06007040 RID: 28736 RVA: 0x00181AD6 File Offset: 0x0017FCD6
			[SecurityCritical]
			internal bool AddByte(byte b1)
			{
				return this.AddByte(b1, 0);
			}

			// Token: 0x06007041 RID: 28737 RVA: 0x00181AE0 File Offset: 0x0017FCE0
			[SecurityCritical]
			internal bool AddByte(byte b1, byte b2)
			{
				return this.AddByte(b1, b2, 0);
			}

			// Token: 0x06007042 RID: 28738 RVA: 0x00181AEB File Offset: 0x0017FCEB
			[SecurityCritical]
			internal bool AddByte(byte b1, byte b2, int moreBytesExpected)
			{
				return this.AddByte(b1, 1 + moreBytesExpected) && this.AddByte(b2, moreBytesExpected);
			}

			// Token: 0x06007043 RID: 28739 RVA: 0x00181B03 File Offset: 0x0017FD03
			[SecurityCritical]
			internal bool AddByte(byte b1, byte b2, byte b3)
			{
				return this.AddByte(b1, b2, b3, 0);
			}

			// Token: 0x06007044 RID: 28740 RVA: 0x00181B0F File Offset: 0x0017FD0F
			[SecurityCritical]
			internal bool AddByte(byte b1, byte b2, byte b3, int moreBytesExpected)
			{
				return this.AddByte(b1, 2 + moreBytesExpected) && this.AddByte(b2, 1 + moreBytesExpected) && this.AddByte(b3, moreBytesExpected);
			}

			// Token: 0x06007045 RID: 28741 RVA: 0x00181B36 File Offset: 0x0017FD36
			[SecurityCritical]
			internal bool AddByte(byte b1, byte b2, byte b3, byte b4)
			{
				return this.AddByte(b1, 3) && this.AddByte(b2, 2) && this.AddByte(b3, 1) && this.AddByte(b4, 0);
			}

			// Token: 0x06007046 RID: 28742 RVA: 0x00181B64 File Offset: 0x0017FD64
			[SecurityCritical]
			internal void MovePrevious(bool bThrow)
			{
				if (this.fallbackBuffer.bFallingBack)
				{
					this.fallbackBuffer.MovePrevious();
				}
				else if (this.chars != this.charStart)
				{
					this.chars--;
				}
				if (bThrow)
				{
					this.enc.ThrowBytesOverflow(this.encoder, this.bytes == this.byteStart);
				}
			}

			// Token: 0x06007047 RID: 28743 RVA: 0x00181BCA File Offset: 0x0017FDCA
			[SecurityCritical]
			internal bool Fallback(char charFallback)
			{
				return this.fallbackBuffer.InternalFallback(charFallback, ref this.chars);
			}

			// Token: 0x17001357 RID: 4951
			// (get) Token: 0x06007048 RID: 28744 RVA: 0x00181BDE File Offset: 0x0017FDDE
			internal bool MoreData
			{
				[SecurityCritical]
				get
				{
					return this.fallbackBuffer.Remaining > 0 || this.chars < this.charEnd;
				}
			}

			// Token: 0x06007049 RID: 28745 RVA: 0x00181C00 File Offset: 0x0017FE00
			[SecurityCritical]
			internal unsafe char GetNextChar()
			{
				char c = this.fallbackBuffer.InternalGetNextChar();
				if (c == '\0' && this.chars < this.charEnd)
				{
					char* ptr = this.chars;
					this.chars = ptr + 1;
					c = *ptr;
				}
				return c;
			}

			// Token: 0x17001358 RID: 4952
			// (get) Token: 0x0600704A RID: 28746 RVA: 0x00181C3E File Offset: 0x0017FE3E
			internal int CharsUsed
			{
				[SecurityCritical]
				get
				{
					return (int)((long)(this.chars - this.charStart));
				}
			}

			// Token: 0x17001359 RID: 4953
			// (get) Token: 0x0600704B RID: 28747 RVA: 0x00181C51 File Offset: 0x0017FE51
			internal int Count
			{
				get
				{
					return this.byteCountResult;
				}
			}

			// Token: 0x040037BD RID: 14269
			[SecurityCritical]
			private unsafe byte* bytes;

			// Token: 0x040037BE RID: 14270
			[SecurityCritical]
			private unsafe byte* byteStart;

			// Token: 0x040037BF RID: 14271
			[SecurityCritical]
			private unsafe byte* byteEnd;

			// Token: 0x040037C0 RID: 14272
			[SecurityCritical]
			private unsafe char* chars;

			// Token: 0x040037C1 RID: 14273
			[SecurityCritical]
			private unsafe char* charStart;

			// Token: 0x040037C2 RID: 14274
			[SecurityCritical]
			private unsafe char* charEnd;

			// Token: 0x040037C3 RID: 14275
			private int byteCountResult;

			// Token: 0x040037C4 RID: 14276
			private Encoding enc;

			// Token: 0x040037C5 RID: 14277
			private EncoderNLS encoder;

			// Token: 0x040037C6 RID: 14278
			internal EncoderFallbackBuffer fallbackBuffer;
		}
	}
}
