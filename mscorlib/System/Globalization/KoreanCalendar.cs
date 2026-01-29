using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x020003A1 RID: 929
	[ComVisible(true)]
	[Serializable]
	public class KoreanCalendar : Calendar
	{
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x000B89AF File Offset: 0x000B6BAF
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return DateTime.MinValue;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x000B89B6 File Offset: 0x000B6BB6
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x000B89BD File Offset: 0x000B6BBD
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000B89C0 File Offset: 0x000B6BC0
		public KoreanCalendar()
		{
			try
			{
				new CultureInfo("ko-KR");
			}
			catch (ArgumentException innerException)
			{
				throw new TypeInitializationException(base.GetType().FullName, innerException);
			}
			this.helper = new GregorianCalendarHelper(this, KoreanCalendar.koreanEraInfo);
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x000B8A14 File Offset: 0x000B6C14
		internal override int ID
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x000B8A17 File Offset: 0x000B6C17
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000B8A26 File Offset: 0x000B6C26
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000B8A35 File Offset: 0x000B6C35
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000B8A45 File Offset: 0x000B6C45
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x000B8A54 File Offset: 0x000B6C54
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000B8A62 File Offset: 0x000B6C62
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000B8A70 File Offset: 0x000B6C70
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000B8A7E File Offset: 0x000B6C7E
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000B8A8D File Offset: 0x000B6C8D
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000B8A9D File Offset: 0x000B6C9D
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000B8AAB File Offset: 0x000B6CAB
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000B8AB9 File Offset: 0x000B6CB9
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000B8AC7 File Offset: 0x000B6CC7
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000B8AD9 File Offset: 0x000B6CD9
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000B8AE8 File Offset: 0x000B6CE8
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000B8AF7 File Offset: 0x000B6CF7
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000B8B08 File Offset: 0x000B6D08
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x000B8B2D File Offset: 0x000B6D2D
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x000B8B3A File Offset: 0x000B6D3A
		// (set) Token: 0x0600301D RID: 12317 RVA: 0x000B8B64 File Offset: 0x000B6D64
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 4362);
				}
				return this.twoDigitYearMax;
			}
			set
			{
				base.VerifyWritable();
				if (value < 99 || value > this.helper.MaxYear)
				{
					throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("ArgumentOutOfRange_Range"), 99, this.helper.MaxYear));
				}
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000B8BC7 File Offset: 0x000B6DC7
		public override int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			return this.helper.ToFourDigitYear(year, this.TwoDigitYearMax);
		}

		// Token: 0x04001454 RID: 5204
		public const int KoreanEra = 1;

		// Token: 0x04001455 RID: 5205
		internal static EraInfo[] koreanEraInfo = new EraInfo[]
		{
			new EraInfo(1, 1, 1, 1, -2333, 2334, 12332)
		};

		// Token: 0x04001456 RID: 5206
		internal GregorianCalendarHelper helper;

		// Token: 0x04001457 RID: 5207
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 4362;
	}
}
