using NetHealth.WoundExpert.ExtensionMethods;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   public class PhoneNumberModel
    {
        public string Number { get; set; }

        public string Type { get; set; }

        public int? TypeCode { get; set; }

        public PhoneNumberModel()
        {
            Number = string.Empty;
            Type = string.Empty;
        }


		public string AreaCode
		{
			get
			{
				if (Number.HasValue() && Number.Length == 10)
					return Number.Substring(0, 3);
				return string.Empty;
			}
		}

		public string Prefix
		{
			get
			{
				if (Number.HasValue())
				{
					if (Number.Length == 10)
						return Number.Substring(3, 3);
					if (Number.Length == 7)
						return Number.Substring(0, 3);
				}

				return string.Empty;
			}
		}

		public string Suffix
		{
			get
			{
				if (Number.HasValue())
				{
					if (Number.Length == 10)
						return Number.Substring(6, 4);
					if (Number.Length == 7)
						return Number.Substring(3, 4);
				}
				return string.Empty;
			}
		}

		public string FormattedNumber
		{
			get
			{
				if (Number.HasValue())
				{
					if (Number.Length >= 10)
					{
						return FormatNumber("{0}-{1}-{2}");
					}
					else
					{
						return Number;
					}
				}
				else
				{
					return string.Empty;
				}
			}
		}

		public string FormatNumber(string numberFormat)
		{
			return string.Format(numberFormat, AreaCode, Prefix, Suffix);
		}
	}
}
