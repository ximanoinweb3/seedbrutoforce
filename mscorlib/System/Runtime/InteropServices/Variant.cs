using System;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000984 RID: 2436
	[SecurityCritical]
	[StructLayout(LayoutKind.Explicit)]
	internal struct Variant
	{
		// Token: 0x0600620C RID: 25100 RVA: 0x0014D88C File Offset: 0x0014BA8C
		internal static bool IsPrimitiveType(VarEnum varEnum)
		{
			switch (varEnum)
			{
			case VarEnum.VT_I2:
			case VarEnum.VT_I4:
			case VarEnum.VT_R4:
			case VarEnum.VT_R8:
			case VarEnum.VT_DATE:
			case VarEnum.VT_BSTR:
			case VarEnum.VT_BOOL:
			case VarEnum.VT_DECIMAL:
			case VarEnum.VT_I1:
			case VarEnum.VT_UI1:
			case VarEnum.VT_UI2:
			case VarEnum.VT_UI4:
			case VarEnum.VT_I8:
			case VarEnum.VT_UI8:
			case VarEnum.VT_INT:
			case VarEnum.VT_UINT:
				return true;
			}
			return false;
		}

		// Token: 0x0600620D RID: 25101 RVA: 0x0014D900 File Offset: 0x0014BB00
		public unsafe void CopyFromIndirect(object value)
		{
			VarEnum varEnum = this.VariantType & (VarEnum)(-16385);
			if (value == null)
			{
				if (varEnum == VarEnum.VT_DISPATCH || varEnum == VarEnum.VT_UNKNOWN || varEnum == VarEnum.VT_BSTR)
				{
					*(IntPtr*)((void*)this._typeUnion._unionTypes._byref) = IntPtr.Zero;
				}
				return;
			}
			if (!AppContextSwitches.DoNotMarshalOutByrefSafeArrayOnInvoke && (varEnum & VarEnum.VT_ARRAY) != VarEnum.VT_EMPTY)
			{
				Variant variant;
				Marshal.GetNativeVariantForObject(value, (IntPtr)((void*)(&variant)));
				*(IntPtr*)((void*)this._typeUnion._unionTypes._byref) = variant._typeUnion._unionTypes._byref;
				return;
			}
			switch (varEnum)
			{
			case VarEnum.VT_I2:
				*(short*)((void*)this._typeUnion._unionTypes._byref) = (short)value;
				return;
			case VarEnum.VT_I4:
			case VarEnum.VT_INT:
				*(int*)((void*)this._typeUnion._unionTypes._byref) = (int)value;
				return;
			case VarEnum.VT_R4:
				*(float*)((void*)this._typeUnion._unionTypes._byref) = (float)value;
				return;
			case VarEnum.VT_R8:
				*(double*)((void*)this._typeUnion._unionTypes._byref) = (double)value;
				return;
			case VarEnum.VT_CY:
				*(long*)((void*)this._typeUnion._unionTypes._byref) = decimal.ToOACurrency((decimal)value);
				return;
			case VarEnum.VT_DATE:
				*(double*)((void*)this._typeUnion._unionTypes._byref) = ((DateTime)value).ToOADate();
				return;
			case VarEnum.VT_BSTR:
				*(IntPtr*)((void*)this._typeUnion._unionTypes._byref) = Marshal.StringToBSTR((string)value);
				return;
			case VarEnum.VT_DISPATCH:
				*(IntPtr*)((void*)this._typeUnion._unionTypes._byref) = Marshal.GetIDispatchForObject(value);
				return;
			case VarEnum.VT_ERROR:
				*(int*)((void*)this._typeUnion._unionTypes._byref) = ((ErrorWrapper)value).ErrorCode;
				return;
			case VarEnum.VT_BOOL:
				*(short*)((void*)this._typeUnion._unionTypes._byref) = (((bool)value) ? -1 : 0);
				return;
			case VarEnum.VT_VARIANT:
				Marshal.GetNativeVariantForObject(value, this._typeUnion._unionTypes._byref);
				return;
			case VarEnum.VT_UNKNOWN:
				*(IntPtr*)((void*)this._typeUnion._unionTypes._byref) = Marshal.GetIUnknownForObject(value);
				return;
			case VarEnum.VT_DECIMAL:
				*(decimal*)((void*)this._typeUnion._unionTypes._byref) = (decimal)value;
				return;
			case VarEnum.VT_I1:
				*(byte*)((void*)this._typeUnion._unionTypes._byref) = (byte)((sbyte)value);
				return;
			case VarEnum.VT_UI1:
				*(byte*)((void*)this._typeUnion._unionTypes._byref) = (byte)value;
				return;
			case VarEnum.VT_UI2:
				*(short*)((void*)this._typeUnion._unionTypes._byref) = (short)((ushort)value);
				return;
			case VarEnum.VT_UI4:
			case VarEnum.VT_UINT:
				*(int*)((void*)this._typeUnion._unionTypes._byref) = (int)((uint)value);
				return;
			case VarEnum.VT_I8:
				*(long*)((void*)this._typeUnion._unionTypes._byref) = (long)value;
				return;
			case VarEnum.VT_UI8:
				*(long*)((void*)this._typeUnion._unionTypes._byref) = (long)((ulong)value);
				return;
			}
			throw new ArgumentException("invalid argument type");
		}

		// Token: 0x0600620E RID: 25102 RVA: 0x0014DC40 File Offset: 0x0014BE40
		public unsafe object ToObject()
		{
			if (this.IsEmpty)
			{
				return null;
			}
			switch (this.VariantType)
			{
			case VarEnum.VT_NULL:
				return DBNull.Value;
			case VarEnum.VT_I2:
				return this.AsI2;
			case VarEnum.VT_I4:
				return this.AsI4;
			case VarEnum.VT_R4:
				return this.AsR4;
			case VarEnum.VT_R8:
				return this.AsR8;
			case VarEnum.VT_CY:
				return this.AsCy;
			case VarEnum.VT_DATE:
				return this.AsDate;
			case VarEnum.VT_BSTR:
				return this.AsBstr;
			case VarEnum.VT_DISPATCH:
				return this.AsDispatch;
			case VarEnum.VT_ERROR:
				return this.AsError;
			case VarEnum.VT_BOOL:
				return this.AsBool;
			case VarEnum.VT_UNKNOWN:
				return this.AsUnknown;
			case VarEnum.VT_DECIMAL:
				return this.AsDecimal;
			case VarEnum.VT_I1:
				return this.AsI1;
			case VarEnum.VT_UI1:
				return this.AsUi1;
			case VarEnum.VT_UI2:
				return this.AsUi2;
			case VarEnum.VT_UI4:
				return this.AsUi4;
			case VarEnum.VT_I8:
				return this.AsI8;
			case VarEnum.VT_UI8:
				return this.AsUi8;
			case VarEnum.VT_INT:
				return this.AsInt;
			case VarEnum.VT_UINT:
				return this.AsUint;
			}
			object objectForNativeVariant;
			try
			{
				try
				{
					fixed (Variant* ptr = &this)
					{
						void* value = (void*)ptr;
						objectForNativeVariant = Marshal.GetObjectForNativeVariant((IntPtr)value);
					}
				}
				finally
				{
					Variant* ptr = null;
				}
			}
			catch (Exception inner)
			{
				throw new NotImplementedException("Variant.ToObject cannot handle" + this.VariantType.ToString(), inner);
			}
			return objectForNativeVariant;
		}

		// Token: 0x0600620F RID: 25103 RVA: 0x0014DE0C File Offset: 0x0014C00C
		public unsafe void Clear()
		{
			VarEnum variantType = this.VariantType;
			if ((variantType & VarEnum.VT_BYREF) != VarEnum.VT_EMPTY)
			{
				this.VariantType = VarEnum.VT_EMPTY;
				return;
			}
			if ((variantType & VarEnum.VT_ARRAY) != VarEnum.VT_EMPTY || variantType == VarEnum.VT_BSTR || variantType == VarEnum.VT_UNKNOWN || variantType == VarEnum.VT_DISPATCH || variantType == VarEnum.VT_VARIANT || variantType == VarEnum.VT_RECORD || variantType == VarEnum.VT_VARIANT)
			{
				fixed (Variant* ptr = &this)
				{
					void* value = (void*)ptr;
					NativeMethods.VariantClear((IntPtr)value);
				}
				return;
			}
			this.VariantType = VarEnum.VT_EMPTY;
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06006210 RID: 25104 RVA: 0x0014DE72 File Offset: 0x0014C072
		// (set) Token: 0x06006211 RID: 25105 RVA: 0x0014DE7F File Offset: 0x0014C07F
		public VarEnum VariantType
		{
			get
			{
				return (VarEnum)this._typeUnion._vt;
			}
			set
			{
				this._typeUnion._vt = (ushort)value;
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06006212 RID: 25106 RVA: 0x0014DE8E File Offset: 0x0014C08E
		internal bool IsEmpty
		{
			get
			{
				return this._typeUnion._vt == 0;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06006213 RID: 25107 RVA: 0x0014DE9E File Offset: 0x0014C09E
		internal bool IsByRef
		{
			get
			{
				return (this._typeUnion._vt & 16384) > 0;
			}
		}

		// Token: 0x06006214 RID: 25108 RVA: 0x0014DEB4 File Offset: 0x0014C0B4
		public void SetAsNULL()
		{
			this.VariantType = VarEnum.VT_NULL;
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06006215 RID: 25109 RVA: 0x0014DEBD File Offset: 0x0014C0BD
		// (set) Token: 0x06006216 RID: 25110 RVA: 0x0014DECF File Offset: 0x0014C0CF
		public sbyte AsI1
		{
			get
			{
				return this._typeUnion._unionTypes._i1;
			}
			set
			{
				this.VariantType = VarEnum.VT_I1;
				this._typeUnion._unionTypes._i1 = value;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06006217 RID: 25111 RVA: 0x0014DEEA File Offset: 0x0014C0EA
		// (set) Token: 0x06006218 RID: 25112 RVA: 0x0014DEFC File Offset: 0x0014C0FC
		public short AsI2
		{
			get
			{
				return this._typeUnion._unionTypes._i2;
			}
			set
			{
				this.VariantType = VarEnum.VT_I2;
				this._typeUnion._unionTypes._i2 = value;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06006219 RID: 25113 RVA: 0x0014DF16 File Offset: 0x0014C116
		// (set) Token: 0x0600621A RID: 25114 RVA: 0x0014DF28 File Offset: 0x0014C128
		public int AsI4
		{
			get
			{
				return this._typeUnion._unionTypes._i4;
			}
			set
			{
				this.VariantType = VarEnum.VT_I4;
				this._typeUnion._unionTypes._i4 = value;
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x0600621B RID: 25115 RVA: 0x0014DF42 File Offset: 0x0014C142
		// (set) Token: 0x0600621C RID: 25116 RVA: 0x0014DF54 File Offset: 0x0014C154
		public long AsI8
		{
			get
			{
				return this._typeUnion._unionTypes._i8;
			}
			set
			{
				this.VariantType = VarEnum.VT_I8;
				this._typeUnion._unionTypes._i8 = value;
			}
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x0600621D RID: 25117 RVA: 0x0014DF6F File Offset: 0x0014C16F
		// (set) Token: 0x0600621E RID: 25118 RVA: 0x0014DF81 File Offset: 0x0014C181
		public byte AsUi1
		{
			get
			{
				return this._typeUnion._unionTypes._ui1;
			}
			set
			{
				this.VariantType = VarEnum.VT_UI1;
				this._typeUnion._unionTypes._ui1 = value;
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x0600621F RID: 25119 RVA: 0x0014DF9C File Offset: 0x0014C19C
		// (set) Token: 0x06006220 RID: 25120 RVA: 0x0014DFAE File Offset: 0x0014C1AE
		public ushort AsUi2
		{
			get
			{
				return this._typeUnion._unionTypes._ui2;
			}
			set
			{
				this.VariantType = VarEnum.VT_UI2;
				this._typeUnion._unionTypes._ui2 = value;
			}
		}

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06006221 RID: 25121 RVA: 0x0014DFC9 File Offset: 0x0014C1C9
		// (set) Token: 0x06006222 RID: 25122 RVA: 0x0014DFDB File Offset: 0x0014C1DB
		public uint AsUi4
		{
			get
			{
				return this._typeUnion._unionTypes._ui4;
			}
			set
			{
				this.VariantType = VarEnum.VT_UI4;
				this._typeUnion._unionTypes._ui4 = value;
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06006223 RID: 25123 RVA: 0x0014DFF6 File Offset: 0x0014C1F6
		// (set) Token: 0x06006224 RID: 25124 RVA: 0x0014E008 File Offset: 0x0014C208
		public ulong AsUi8
		{
			get
			{
				return this._typeUnion._unionTypes._ui8;
			}
			set
			{
				this.VariantType = VarEnum.VT_UI8;
				this._typeUnion._unionTypes._ui8 = value;
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06006225 RID: 25125 RVA: 0x0014E023 File Offset: 0x0014C223
		// (set) Token: 0x06006226 RID: 25126 RVA: 0x0014E035 File Offset: 0x0014C235
		public int AsInt
		{
			get
			{
				return this._typeUnion._unionTypes._int;
			}
			set
			{
				this.VariantType = VarEnum.VT_INT;
				this._typeUnion._unionTypes._int = value;
			}
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06006227 RID: 25127 RVA: 0x0014E050 File Offset: 0x0014C250
		// (set) Token: 0x06006228 RID: 25128 RVA: 0x0014E062 File Offset: 0x0014C262
		public uint AsUint
		{
			get
			{
				return this._typeUnion._unionTypes._uint;
			}
			set
			{
				this.VariantType = VarEnum.VT_UINT;
				this._typeUnion._unionTypes._uint = value;
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06006229 RID: 25129 RVA: 0x0014E07D File Offset: 0x0014C27D
		// (set) Token: 0x0600622A RID: 25130 RVA: 0x0014E092 File Offset: 0x0014C292
		public bool AsBool
		{
			get
			{
				return this._typeUnion._unionTypes._bool != 0;
			}
			set
			{
				this.VariantType = VarEnum.VT_BOOL;
				this._typeUnion._unionTypes._bool = (value ? -1 : 0);
			}
		}

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x0600622B RID: 25131 RVA: 0x0014E0B3 File Offset: 0x0014C2B3
		// (set) Token: 0x0600622C RID: 25132 RVA: 0x0014E0C5 File Offset: 0x0014C2C5
		public int AsError
		{
			get
			{
				return this._typeUnion._unionTypes._error;
			}
			set
			{
				this.VariantType = VarEnum.VT_ERROR;
				this._typeUnion._unionTypes._error = value;
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x0600622D RID: 25133 RVA: 0x0014E0E0 File Offset: 0x0014C2E0
		// (set) Token: 0x0600622E RID: 25134 RVA: 0x0014E0F2 File Offset: 0x0014C2F2
		public float AsR4
		{
			get
			{
				return this._typeUnion._unionTypes._r4;
			}
			set
			{
				this.VariantType = VarEnum.VT_R4;
				this._typeUnion._unionTypes._r4 = value;
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x0600622F RID: 25135 RVA: 0x0014E10C File Offset: 0x0014C30C
		// (set) Token: 0x06006230 RID: 25136 RVA: 0x0014E11E File Offset: 0x0014C31E
		public double AsR8
		{
			get
			{
				return this._typeUnion._unionTypes._r8;
			}
			set
			{
				this.VariantType = VarEnum.VT_R8;
				this._typeUnion._unionTypes._r8 = value;
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06006231 RID: 25137 RVA: 0x0014E138 File Offset: 0x0014C338
		// (set) Token: 0x06006232 RID: 25138 RVA: 0x0014E15F File Offset: 0x0014C35F
		public decimal AsDecimal
		{
			get
			{
				Variant variant = this;
				variant._typeUnion._vt = 0;
				return variant._decimal;
			}
			set
			{
				this.VariantType = VarEnum.VT_DECIMAL;
				this._decimal = value;
				this._typeUnion._vt = 14;
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06006233 RID: 25139 RVA: 0x0014E17D File Offset: 0x0014C37D
		// (set) Token: 0x06006234 RID: 25140 RVA: 0x0014E194 File Offset: 0x0014C394
		public decimal AsCy
		{
			get
			{
				return decimal.FromOACurrency(this._typeUnion._unionTypes._cy);
			}
			set
			{
				this.VariantType = VarEnum.VT_CY;
				this._typeUnion._unionTypes._cy = decimal.ToOACurrency(value);
			}
		}

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06006235 RID: 25141 RVA: 0x0014E1B3 File Offset: 0x0014C3B3
		// (set) Token: 0x06006236 RID: 25142 RVA: 0x0014E1CA File Offset: 0x0014C3CA
		public DateTime AsDate
		{
			get
			{
				return DateTime.FromOADate(this._typeUnion._unionTypes._date);
			}
			set
			{
				this.VariantType = VarEnum.VT_DATE;
				this._typeUnion._unionTypes._date = value.ToOADate();
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06006237 RID: 25143 RVA: 0x0014E1EA File Offset: 0x0014C3EA
		// (set) Token: 0x06006238 RID: 25144 RVA: 0x0014E201 File Offset: 0x0014C401
		public string AsBstr
		{
			get
			{
				return Marshal.PtrToStringBSTR(this._typeUnion._unionTypes._bstr);
			}
			set
			{
				this.VariantType = VarEnum.VT_BSTR;
				this._typeUnion._unionTypes._bstr = Marshal.StringToBSTR(value);
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06006239 RID: 25145 RVA: 0x0014E220 File Offset: 0x0014C420
		// (set) Token: 0x0600623A RID: 25146 RVA: 0x0014E255 File Offset: 0x0014C455
		public object AsUnknown
		{
			get
			{
				if (this._typeUnion._unionTypes._unknown == IntPtr.Zero)
				{
					return null;
				}
				return Marshal.GetObjectForIUnknown(this._typeUnion._unionTypes._unknown);
			}
			set
			{
				this.VariantType = VarEnum.VT_UNKNOWN;
				if (value == null)
				{
					this._typeUnion._unionTypes._unknown = IntPtr.Zero;
					return;
				}
				this._typeUnion._unionTypes._unknown = Marshal.GetIUnknownForObject(value);
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x0600623B RID: 25147 RVA: 0x0014E28E File Offset: 0x0014C48E
		// (set) Token: 0x0600623C RID: 25148 RVA: 0x0014E2C3 File Offset: 0x0014C4C3
		public object AsDispatch
		{
			get
			{
				if (this._typeUnion._unionTypes._dispatch == IntPtr.Zero)
				{
					return null;
				}
				return Marshal.GetObjectForIUnknown(this._typeUnion._unionTypes._dispatch);
			}
			set
			{
				this.VariantType = VarEnum.VT_DISPATCH;
				if (value == null)
				{
					this._typeUnion._unionTypes._dispatch = IntPtr.Zero;
					return;
				}
				this._typeUnion._unionTypes._dispatch = Marshal.GetIDispatchForObject(value);
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x0600623D RID: 25149 RVA: 0x0014E2FC File Offset: 0x0014C4FC
		internal IntPtr AsByRefVariant
		{
			get
			{
				return this._typeUnion._unionTypes._pvarVal;
			}
		}

		// Token: 0x04002C08 RID: 11272
		[FieldOffset(0)]
		private Variant.TypeUnion _typeUnion;

		// Token: 0x04002C09 RID: 11273
		[FieldOffset(0)]
		private decimal _decimal;

		// Token: 0x02000C66 RID: 3174
		private struct TypeUnion
		{
			// Token: 0x0400376B RID: 14187
			internal ushort _vt;

			// Token: 0x0400376C RID: 14188
			internal ushort _wReserved1;

			// Token: 0x0400376D RID: 14189
			internal ushort _wReserved2;

			// Token: 0x0400376E RID: 14190
			internal ushort _wReserved3;

			// Token: 0x0400376F RID: 14191
			internal Variant.UnionTypes _unionTypes;
		}

		// Token: 0x02000C67 RID: 3175
		private struct Record
		{
			// Token: 0x04003770 RID: 14192
			private IntPtr _record;

			// Token: 0x04003771 RID: 14193
			private IntPtr _recordInfo;
		}

		// Token: 0x02000C68 RID: 3176
		[StructLayout(LayoutKind.Explicit)]
		private struct UnionTypes
		{
			// Token: 0x04003772 RID: 14194
			[FieldOffset(0)]
			internal sbyte _i1;

			// Token: 0x04003773 RID: 14195
			[FieldOffset(0)]
			internal short _i2;

			// Token: 0x04003774 RID: 14196
			[FieldOffset(0)]
			internal int _i4;

			// Token: 0x04003775 RID: 14197
			[FieldOffset(0)]
			internal long _i8;

			// Token: 0x04003776 RID: 14198
			[FieldOffset(0)]
			internal byte _ui1;

			// Token: 0x04003777 RID: 14199
			[FieldOffset(0)]
			internal ushort _ui2;

			// Token: 0x04003778 RID: 14200
			[FieldOffset(0)]
			internal uint _ui4;

			// Token: 0x04003779 RID: 14201
			[FieldOffset(0)]
			internal ulong _ui8;

			// Token: 0x0400377A RID: 14202
			[FieldOffset(0)]
			internal int _int;

			// Token: 0x0400377B RID: 14203
			[FieldOffset(0)]
			internal uint _uint;

			// Token: 0x0400377C RID: 14204
			[FieldOffset(0)]
			internal short _bool;

			// Token: 0x0400377D RID: 14205
			[FieldOffset(0)]
			internal int _error;

			// Token: 0x0400377E RID: 14206
			[FieldOffset(0)]
			internal float _r4;

			// Token: 0x0400377F RID: 14207
			[FieldOffset(0)]
			internal double _r8;

			// Token: 0x04003780 RID: 14208
			[FieldOffset(0)]
			internal long _cy;

			// Token: 0x04003781 RID: 14209
			[FieldOffset(0)]
			internal double _date;

			// Token: 0x04003782 RID: 14210
			[FieldOffset(0)]
			internal IntPtr _bstr;

			// Token: 0x04003783 RID: 14211
			[FieldOffset(0)]
			internal IntPtr _unknown;

			// Token: 0x04003784 RID: 14212
			[FieldOffset(0)]
			internal IntPtr _dispatch;

			// Token: 0x04003785 RID: 14213
			[FieldOffset(0)]
			internal IntPtr _pvarVal;

			// Token: 0x04003786 RID: 14214
			[FieldOffset(0)]
			internal IntPtr _byref;

			// Token: 0x04003787 RID: 14215
			[FieldOffset(0)]
			internal Variant.Record _record;
		}
	}
}
