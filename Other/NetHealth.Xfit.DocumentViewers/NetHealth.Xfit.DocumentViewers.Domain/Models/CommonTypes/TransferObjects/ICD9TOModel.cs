using System;

namespace NetHealth.Xfit.DocumentViewers.Domain
{
   public class ICD9TOModel
	{
		private int? _ICD9ID;
		private string _ICD9Code;
		private string _description;
		private DateTime? _activeDate;
		private DateTime? _inactiveDate;
		private bool _activeNow;

		public ICD9TOModel()
		{
			_ICD9ID = null;
			_ICD9Code = "";
			_description = "";
			_activeDate = null;
			_inactiveDate = null;
			_activeNow = false;

		}
		
		public int? ICD9ID
		{
			get { return _ICD9ID; }
			set { _ICD9ID = value; }
		}
		public string ICD9Code
		{
			get { return _ICD9Code; }
			set { _ICD9Code = value; }
		}
		public string Description
		{
			get { return _description; }
			set { _description = value; }
		}
		public DateTime? ActiveDate
		{
			get { return _activeDate; }
			set { _activeDate = value; }
		}
		public DateTime? InactiveDate
		{
			get { return _inactiveDate; }
			set { _inactiveDate = value; }
		}
		public bool ActiveNow
		{
			get { return _activeNow; }
			set { _activeNow = value; }
		}
	}
}
